using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace GestureRecognizer
{
	/// <summary>
	/// Captures player drawing and calls the Recognizer to discover which gesture the player drew.
	/// After a short pause the drawing is tried as it stands. If it isn't a gesture yet the strokes stay, so the player
	/// can keep adding to them; it is only judged for good when it is finished or left alone.
	/// Modified from the original asset; the game listens to OnRecognize rather than being called from here.
	/// </summary>
	public class DrawDetector : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		public Recognizer recognizer;

		public UILineRenderer line;

		[Range(0f, 1f)]
		public float scoreToAccept = 0.8f;

		[Range(1, 10)]
		public int minLines = 1;
		public int MinLines { set { minLines = Mathf.Clamp(value, 1, 10); } }

		[Range(1, 10)]
		public int maxLines = 2;
		public int MaxLines { set { maxLines = Mathf.Clamp(value, 1, 10); } }

		public enum RemoveStrategy { RemoveOld, ClearAll }
		public RemoveStrategy removeStrategy;

		public bool clearNotRecognizedLines;

		public bool fixedArea = false;

		[Tooltip("Pause after the last stroke before the drawing is recognized.")]
		public float recognitionDelay = 0.6f;

		[Tooltip("How long a finished drawing stays on screen.")]
		public float completionDelay = 1f;

		[System.Serializable]
		public class ResultEvent : UnityEvent<RecognitionResult> { }
		public ResultEvent OnRecognize;

		private const float MinStrokeLength = 12f;

		private readonly GestureData data = new GestureData();
		private readonly List<UILineRenderer> lines = new List<UILineRenderer>();
		private RectTransform rectTransform;
		private bool isDrawing;
		private bool isPending;
		private bool hasTriedEarly;
		private bool isFinished;
		private float idleTime;

		void OnValidate()
		{
			maxLines = Mathf.Max(minLines, maxLines);
		}

		void Awake()
		{
			line.relativeSize = true;
			line.LineList = false;
			lines.Add(line);
			rectTransform = transform as RectTransform;
			UpdateLines();
		}

		void OnDisable()
		{
			isDrawing = false;
		}

		void Update()
		{
			if (isDrawing) return;

			idleTime += Time.unscaledDeltaTime;
			if (idleTime >= recognitionDelay + completionDelay)
			{
				if (isPending) FinishDrawing();
				else if (isFinished) ClearLines();
			}
			else if (isPending && !hasTriedEarly && idleTime >= recognitionDelay)
			{
				hasTriedEarly = true;
				var result = Recognize(isFinal: false);
				if (result.gesture != null) Accept(result);
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left) return;
			if (isFinished) ClearLines();

			isDrawing = true;
			if (data.lines.Count >= maxLines)
			{
				if (removeStrategy == RemoveStrategy.RemoveOld) data.lines.RemoveAt(0);
				else data.lines.Clear();
			}
			data.lines.Add(new GestureLine());
			AddPoint(eventData.pressPosition);
			AddPoint(eventData.position);
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (isDrawing) AddPoint(eventData.position);
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (!isDrawing) return;
			AddPoint(eventData.position);
			FinishStroke();
		}

		/// <summary>Judges the current drawing right away instead of waiting for the pause.</summary>
		public void FinishDrawing()
		{
			if (isDrawing) FinishStroke();
			if (isPending) Accept(Recognize(isFinal: true));
		}

		private void Accept(RecognitionResult result)
		{
			isPending = false;
			isFinished = true;
			OnRecognize.Invoke(result);
		}

		public void ClearLines()
		{
			isPending = false;
			isFinished = false;
			data.lines.Clear();
			UpdateLines();
		}

		/// <summary>
		/// Tries the whole drawing first, then drops the oldest strokes one at a time so a stray mark doesn't spoil a rune.
		/// </summary>
		private RecognitionResult Recognize(bool isFinal)
		{
			for (int size = data.lines.Count; size >= Mathf.Max(1, minLines); size--)
			{
				var attempt = new GestureData { lines = data.lines.GetRange(data.lines.Count - size, size) };
				var result = recognizer.Recognize(fixedArea ? NormalizeToArea(attempt) : attempt, normalizeScale: !fixedArea);
				if (result.gesture == null || result.score.score < scoreToAccept) continue;
				if (result.gesture.onlyWhenFinished && !isFinal) continue;

				if (clearNotRecognizedLines)
				{
					data.lines = attempt.lines;
					UpdateLines();
				}
				return result;
			}
			return RecognitionResult.Empty;
		}

		private void FinishStroke()
		{
			isDrawing = false;
			hasTriedEarly = false;
			idleTime = 0f;

			// A click or tiny twitch isn't a stroke, and the recognizer can't normalize a single point.
			if (StrokeLength(data.LastLine) < MinStrokeLength)
			{
				data.lines.RemoveAt(data.lines.Count - 1);
				UpdateLines();
			}
			isPending = data.lines.Count > 0;
		}

		private void AddPoint(Vector2 position)
		{
			var points = data.LastLine.points;
			if (points.Count > 0 && points[points.Count - 1] == position) return;
			points.Add(position);
			UpdateLines();
		}

		private static float StrokeLength(GestureLine stroke)
		{
			float length = 0f;
			for (int i = 1; i < stroke.points.Count; i++)
				length += Vector2.Distance(stroke.points[i - 1], stroke.points[i]);
			return length;
		}

		private void UpdateLines()
		{
			while (lines.Count < data.lines.Count)
				lines.Add(Instantiate(line, line.transform.parent));

			for (int i = 0; i < lines.Count; i++)
			{
				lines[i].Points = i < data.lines.Count
					? data.lines[i].points.Select(ToNormalized).ToArray()
					: new Vector2[0];
				lines[i].SetAllDirty();
			}
		}

		private GestureData NormalizeToArea(GestureData source)
		{
			return new GestureData
			{
				lines = source.lines.Select(stroke => new GestureLine
				{
					closedLine = stroke.closedLine,
					points = stroke.points.Select(ToNormalized).ToList()
				}).ToList()
			};
		}

		private Vector2 ToNormalized(Vector2 position)
		{
			return Rect.PointToNormalized(rectTransform.rect, rectTransform.InverseTransformPoint(position));
		}
	}
}
