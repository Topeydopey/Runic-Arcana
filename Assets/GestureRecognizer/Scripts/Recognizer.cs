
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;

namespace GestureRecognizer
{


    /// <summary>
    /// Classe to hold the result score of a comparison between two gestures.
    /// The score gives preference to the position of each line.
    /// </summary>
    public struct Score
    {
        public float positionDistance;
        public float curvatureDistance;
        public float angleDistance;

        public float score
        {
            get
            {
                float posScore = Mathf.Clamp01(1f - positionDistance / 50);
                float curvScore = Mathf.Clamp01(1f - curvatureDistance / 50);
                float angleScore = Mathf.Clamp01(1f - angleDistance / 50);
                return Mathf.Clamp01((4 * posScore + 1 * curvScore + 1 * angleScore) / 6);
            }
        }

        public void InitMax()
        {
            positionDistance = curvatureDistance = angleDistance = float.MaxValue;
        }

        public static Score MaxDistance
        {
            get
            {
                var result = new Score();
                result.InitMax();
                return result;
            }
        }

        public static bool operator >(Score s1, Score s2)
        {
            return s1.score > s2.score;
        }
        public static bool operator <(Score s1, Score s2)
        {
            return s1.score < s2.score;
        }
        public static bool operator >=(Score s1, Score s2)
        {
            return s1.score >= s2.score;
        }
        public static bool operator <=(Score s1, Score s2)
        {
            return s1.score <= s2.score;
        }
    }

    /// <summary>
    /// Class to hold the recognition result, with the found gesture and score.
    /// </summary>
    public class RecognitionResult
    {
        public GesturePattern gesture;
        public Score score;
        public float recognitionTime;
        private static RecognitionResult empty = new RecognitionResult();
        public static RecognitionResult Empty { get { return empty; } }
    }

    /// <summary>
    /// Class responsible for recognize a drawing in a list of gestures patterns.
    /// </summary>
    public class Recognizer : MonoBehaviour
    {

        private const int Detail = 100;

        [HideInInspector, Tooltip("No longer used: a recognition now takes a few milliseconds on the main thread.")]
        public int numberOfThreads = 1;

        public List<GesturePattern> patterns;

        public RecognitionResult Recognize(GestureData data, bool normalizeScale = true)
        {

            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();

            var normData = NormalizeData(data, normalizeScale);

            var found = findPattern(normData, normalizeScale);

            timer.Stop();

			found.recognitionTime = (float)(timer.ElapsedMilliseconds / 1000.0);

            return found;
        }

        public void RecognizeAsync(GestureData data, System.Action<RecognitionResult> callback, bool normalizeScale = true)
        {
            StartCoroutine(RecognizeCoroutine(data, callback, normalizeScale));
        }

        IEnumerator RecognizeCoroutine(GestureData data, System.Action<RecognitionResult> callback, bool normalizeScale)
        {
			var timer = new System.Diagnostics.Stopwatch();
            timer.Start();

			RecognitionResult result = null;

            //runs recognition in another thread to avoid framerate drop

            var thread = new System.Threading.Thread(() =>
            {
                var normData = NormalizeData(data, normalizeScale);
                var found = findPattern(normData, normalizeScale);
                result = found;
            });

            thread.Start();

            while (thread.IsAlive)
            {
                yield return null;
            }

			timer.Stop();
			result.recognitionTime = (float)(timer.ElapsedMilliseconds / 1000);

            callback.Invoke(result);
        }


        private GestureData NormalizeData(GestureData data, bool normalizeScale)
        {
            if (normalizeScale)
            {
                return NormalizeDistribution(NormalizeScale(NormalizeClosedLines(data)), Detail);
            }
            else
            {
                return NormalizeDistribution(NormalizeClosedLines(data), Detail);
            }
        }

        // Stroke features and per-pair distances are worked out once. Trying every stroke order is then only additions,
        // instead of repeating the full comparison for each of the n! orders.
        private class Features
        {
            public List<Vector2> points;
            public float[] angles;
            public float[] curvature;
        }

        private class PreparedPattern
        {
            public GesturePattern pattern;
            /// <summary>For each stroke, every version of it that counts as a match: reversed, or started elsewhere if closed.</summary>
            public List<List<Features>> strokes;
        }

        private readonly Dictionary<GesturePattern, PreparedPattern> prepared = new Dictionary<GesturePattern, PreparedPattern>();
        private readonly Dictionary<GesturePattern, PreparedPattern> preparedUnscaled = new Dictionary<GesturePattern, PreparedPattern>();

        private RecognitionResult findPattern(GestureData queryData, bool normalizeScale)
        {
            var bestGesture = default(GesturePattern);
            var bestScore = Score.MaxDistance;
            var query = queryData.lines.Select(line => CalcFeatures(line.points)).ToList();

            foreach (var pattern in patterns)
            {
                if (pattern.gesture.lines.Count != query.Count) continue;

                var score = CalcScore(query, Prepare(pattern, normalizeScale));
                if (score > bestScore)
                {
                    bestScore = score;
                    bestGesture = pattern;
                }
            }

            return new RecognitionResult() { gesture = bestGesture, score = bestScore };
        }

        private PreparedPattern Prepare(GesturePattern pattern, bool normalizeScale)
        {
            var cache = normalizeScale ? prepared : preparedUnscaled;
            if (cache.TryGetValue(pattern, out var result)) return result;

            result = new PreparedPattern { pattern = pattern, strokes = new List<List<Features>>() };
            foreach (var line in NormalizeData(pattern.gesture, normalizeScale).lines)
            {
                var variants = new List<Features>();
                AddVariants(variants, line.points, line.closedLine);
                if (!pattern.useLinesDirections)
                    AddVariants(variants, line.points.AsEnumerable().Reverse().ToList(), line.closedLine);
                result.strokes.Add(variants);
            }
            cache[pattern] = result;
            return result;
        }

        private static void AddVariants(List<Features> variants, List<Vector2> points, bool isClosed)
        {
            if (!isClosed)
            {
                variants.Add(CalcFeatures(points));
                return;
            }
            for (int offset = 0; offset < points.Count; offset++)
            {
                var shifted = new List<Vector2>(points.Count + 1);
                for (int i = 0; i <= points.Count; i++) shifted.Add(points[(i + offset) % points.Count]);
                variants.Add(CalcFeatures(shifted));
            }
        }

        private static Score CalcScore(List<Features> query, PreparedPattern pattern)
        {
            int n = query.Count;
            var pairs = new Score[n, n];
            for (int q = 0; q < n; q++)
                for (int p = 0; p < n; p++)
                    pairs[q, p] = BestVariant(query[q], pattern.strokes[p]);

            var best = Score.MaxDistance;
            if (pattern.pattern.useLinesOrder) TryOrder(pairs, Enumerable.Range(0, n).ToArray(), ref best);
            else TryOrders(pairs, Enumerable.Range(0, n).ToArray(), 0, ref best);
            return best;
        }

        private static void TryOrders(Score[,] pairs, int[] order, int fixedCount, ref Score best)
        {
            if (fixedCount >= order.Length - 1)
            {
                TryOrder(pairs, order, ref best);
                return;
            }
            for (int i = fixedCount; i < order.Length; i++)
            {
                (order[fixedCount], order[i]) = (order[i], order[fixedCount]);
                TryOrders(pairs, order, fixedCount + 1, ref best);
                (order[fixedCount], order[i]) = (order[i], order[fixedCount]);
            }
        }

        private static void TryOrder(Score[,] pairs, int[] order, ref Score best)
        {
            var mean = new Score();
            for (int p = 0; p < order.Length; p++)
            {
                var pair = pairs[order[p], p];
                mean.positionDistance += pair.positionDistance / order.Length;
                mean.curvatureDistance += pair.curvatureDistance / order.Length;
                mean.angleDistance += pair.angleDistance / order.Length;
            }
            if (mean > best) best = mean;
        }

        private static Score BestVariant(Features query, List<Features> variants)
        {
            var best = CalcDistance(query, variants[0]);
            for (int i = 1; i < variants.Count; i++)
            {
                var score = CalcDistance(query, variants[i]);
                if (score > best) best = score;
            }
            return best;
        }

        private static Score CalcDistance(Features a, Features b)
        {
            float sqrt2 = Mathf.Sqrt(2);
            var result = new Score();
            for (int i = 0; i < a.points.Count; i++)
            {
                result.positionDistance += Vector2.Distance(a.points[i], b.points[i]) / sqrt2;
                result.curvatureDistance += Mathf.Abs(a.curvature[i] - b.curvature[i]) / 360f;
                result.angleDistance += Mathf.Abs(Mathf.DeltaAngle(a.angles[i], b.angles[i])) / 360f;
            }
            return result;
        }

        private static Features CalcFeatures(List<Vector2> points)
        {
            const int step = 10;
            int n = points.Count;
            var features = new Features { points = points, angles = new float[n], curvature = new float[n] };
            for (int i = 0; i < n; i++)
            {
                var direction = points[Mathf.Min(i + step, n - 1)] - points[Mathf.Max(i - step, 0)];
                features.angles[i] = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                if (i < step || i >= n - step) continue;
                var before = points[i] - points[i - step];
                var after = points[i + step] - points[i];
                features.curvature[i] = Mathf.DeltaAngle(
                    Mathf.Atan2(before.y, before.x) * Mathf.Rad2Deg,
                    Mathf.Atan2(after.y, after.x) * Mathf.Rad2Deg);
            }
            return features;
        }

        private Rect CalcRect(GestureData data)
        {
            float minx, miny, maxx, maxy;
            minx = maxx = data.lines[0].points[0].x;
            miny = maxy = data.lines[0].points[0].y;

            for (int j = 0; j < data.lines.Count; j++)
            {
                var points = data.lines[j].points;

                for (int i = 0; i < points.Count; i++)
                {

                    var p = points[i];
                    minx = Mathf.Min(minx, p.x);
                    maxx = Mathf.Max(maxx, p.x);
                    miny = Mathf.Min(miny, p.y);
                    maxy = Mathf.Max(maxy, p.y);
                }
            }
            Rect rect = Rect.MinMaxRect(minx, miny, maxx, maxy);
            float rectsize = Mathf.Max(rect.width, rect.height);
            rect = new Rect(rect.center - new Vector2(rectsize / 2, rectsize / 2), new Vector2(rectsize, rectsize));
            return rect;
        }

        private GestureData NormalizeClosedLines(GestureData data)
        {
            var result = new GestureData();
            foreach (var line in data.lines)
            {
                var resultLine = new GestureLine()
                {
                    points = line.points.ToList(),
                    closedLine = line.closedLine
                };
                if (line.closedLine)
                {
                    resultLine.points.Add(Vector2.Lerp(resultLine.points.Last(), resultLine.points[0], 0.99f));
                }
                result.lines.Add(resultLine);
            }
            return result;
        }

        private GestureData NormalizeScale(GestureData data)
        {
            var rect = CalcRect(data);
            var result = new GestureData();
            foreach (var line in data.lines)
            {
                result.lines.Add(new GestureLine()
                {
                    points = line.points.Select(e => Rect.PointToNormalized(rect, e)).ToList(),
                    closedLine = line.closedLine
                });
            }
            return result;
        }

        private Vector2 FindByNormalized(List<Vector2> vs, List<float> ts, float t)
        {
            for (int i = 0; i < ts.Count - 1; i++)
            {
                var t1 = ts[i];
                var t2 = ts[i + 1];
                if (t1 <= t && t <= t2)
                {
                    var v1 = vs[i];
                    var v2 = vs[i + 1];
                    float tt = Mathf.InverseLerp(t1, t2, t);
                    return Vector2.Lerp(v1, v2, tt);
                }
            }
            return t > 0.5f ? vs[vs.Count - 1] : vs[0];
        }

        private GestureData NormalizeDistribution(GestureData data, int n)
        {
            var result = new GestureData();
            foreach (var line in data.lines)
            {
                result.lines.Add(new GestureLine()
                {
                    points = NormalizeDistribution(line.points, n),
                    closedLine = line.closedLine
                });
            }
            return result;
        }

        private List<Vector2> NormalizeDistribution(List<Vector2> path, int n)
        {

            List<float> realPos = new List<float>();

            realPos.Add(0);
            for (int i = 1; i < path.Count; i++)
            {
                var v1 = path[i - 1];
                var v2 = path[i];
                realPos.Add(realPos[i - 1] + Vector2.Distance(v1, v2));
            }

            float totalDist = realPos.Last();

            var normPos = realPos.Select(e => e / totalDist).ToList();

            var result = new List<Vector2>();

            for (int ti = 0; ti <= n; ti++)
            {
                float t = (float)ti / n;
                result.Add(FindByNormalized(path, normPos, t));
            }

            return result;
        }

    }


}