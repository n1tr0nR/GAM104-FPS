using UnityEngine;

namespace Hud
{
    public class GlobalSubtitleHandler : MonoBehaviour
    {
        public GameObject subtitlePrefab;
        public Transform subtitleParent;
        
        public static GlobalSubtitleHandler Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void AddSubtitle(string text)
        {
            var length = text.Length;
            // if length = 10, time = 2
            var timeInSeconds = length / 5;
            
            var instantiatedGo = Instantiate(subtitlePrefab, subtitleParent.position, Quaternion.identity);
            instantiatedGo.transform.SetParent(subtitleParent);
            if (!instantiatedGo.TryGetComponent<SubtitleHandler>(out var subtitleHandler)) return;
            subtitleHandler.text = text;
            subtitleHandler.lifetime = timeInSeconds;
        }
    }
}