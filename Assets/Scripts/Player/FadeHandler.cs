using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    public class FadeHandler : MonoBehaviour
    {
        public FadeType type;
        
        public Image image;

        private void Awake()
        {
            image.color = new Color(0, 0, 0, 1);
        }

        private void Update()
        {
            image.color = Color.Lerp(image.color, new Color(0, 0, 0, type.Equals(FadeType.In) ? 1F : 0F), 3 * Time.unscaledDeltaTime);
        }
    }

    public enum FadeType
    {
        In,
        Out
    }
}