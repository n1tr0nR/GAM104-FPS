using TMPro;
using UnityEngine;

namespace Hud
{
    /// <summary>
    /// Fades out and deletes the object after a set lifetime.
    /// </summary>
    public class SubtitleHandler : MonoBehaviour
    {
        [HideInInspector] public float lifetime;
        [HideInInspector] public string text = "Empty Subtitle";
        
        private CanvasGroup _canvasGroup;
        private TextMeshProUGUI _text;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            _text = GetComponent<TextMeshProUGUI>();
        }

        private void Update()
        {
            _text.text = text;
            
            if (lifetime > 0f) lifetime -= Time.unscaledDeltaTime;
            else _canvasGroup.alpha -= Time.unscaledDeltaTime;
            
            if (_canvasGroup.alpha <= 0f) Destroy(gameObject);
        }
    }
}