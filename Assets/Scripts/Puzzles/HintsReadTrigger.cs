using System.Linq;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>Reveals a final hint once every listed sign has been read.</summary>
    public class HintsReadTrigger : MonoBehaviour
    {
        [SerializeField] private ReadableSign[] signs;
        [SerializeField] private GameObject finalHint;

        private void OnEnable()
        {
            foreach (var sign in signs) sign.Read += OnSignRead;
        }

        private void OnDisable()
        {
            foreach (var sign in signs)
                if (sign != null) sign.Read -= OnSignRead;
        }

        private void OnSignRead()
        {
            if (signs.All(sign => sign.HasBeenRead)) finalHint.SetActive(true);
        }
    }
}
