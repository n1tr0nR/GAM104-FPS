using Data;
using UnityEngine;

namespace Hud
{
    [CreateAssetMenu(fileName = "new SoundSubtitle", menuName = "Solitude/Subtitle", order = 0)]
    public class SoundSubtitle : ScriptableObject
    {
        public SoundSubtitleData[]  subtitleData;
        public AudioClip clip;
    }

    [System.Serializable]
    public struct SoundSubtitleData
    {
        public string text;
        public float waitTimeInSeconds;
    }
}