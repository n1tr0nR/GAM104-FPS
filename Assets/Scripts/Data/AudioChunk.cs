using UnityEngine;

namespace Data
{
    /// <summary>
    /// Scriptable Object used to have a multitude of AudioClips that a random one is chosen from.
    /// It also allows for control over the pitch when its played.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioChunk", menuName = "Data/AudioChunk", order = 0)]
    public class AudioChunk : ScriptableObject
    {
        public float defaultPitch;
        public float pitchVariance;
        public AudioClip[] clips;

        public void Play(Vector3 point)
        {
            var clip = clips[Random.Range(0, clips.Length - 1)];
            Play(clip, point);
        }
        
        public void Play(Vector3 point, float volume)
        {
            var clip = clips[Random.Range(0, clips.Length - 1)];
            Play(clip, point, volume);
        }
        
        public void PlayParented(Transform parent)
        {
            var clip = clips[Random.Range(0, clips.Length - 1)];
            PlayParented(clip, parent);
        }
        
        
        /// <summary>
        /// Copied from <see cref="AudioSource.PlayClipAtPoint(AudioClip, Vector3)"/>, in order to
        /// allow for correct clip selection and pitch modulation
        /// </summary>
        /// <param name="clip"></param>
        /// <param name="position"></param>
        private void Play(AudioClip clip, Vector3 position)
        {
            var gameObject = new GameObject("AudioChunk " + name)
            {
                transform =
                {
                    position = position
                }
            };
            
            var audioSource = (AudioSource) gameObject.AddComponent(typeof (AudioSource));
            audioSource.clip = clip;
            audioSource.spatialBlend = 1f;
            audioSource.volume = 1f;
            audioSource.pitch = Random.Range(defaultPitch - pitchVariance, defaultPitch + pitchVariance);
            audioSource.Play();
            Destroy(gameObject, clip.length * (Time.timeScale < 0.009999999776482582 ? 0.01f : Time.timeScale));
        }
        
        /// <summary>
        /// Copied from <see cref="AudioSource.PlayClipAtPoint(AudioClip, Vector3)"/>, in order to
        /// allow for correct clip selection and pitch modulation
        /// </summary>
        /// <param name="clip"></param>
        /// <param name="position"></param>
        private void Play(AudioClip clip, Vector3 position, float volume)
        {
            var gameObject = new GameObject("AudioChunk " + name)
            {
                transform =
                {
                    position = position
                }
            };
            
            var audioSource = (AudioSource) gameObject.AddComponent(typeof (AudioSource));
            audioSource.clip = clip;
            audioSource.spatialBlend = 1f;
            audioSource.volume = volume;
            audioSource.pitch = Random.Range(defaultPitch - pitchVariance, defaultPitch + pitchVariance);
            audioSource.Play();
            Destroy(gameObject, clip.length * (Time.timeScale < 0.009999999776482582 ? 0.01f : Time.timeScale));
        }
        
        /// <summary>
        /// Copied from <see cref="AudioSource.PlayClipAtPoint(AudioClip, Vector3)"/>, in order to
        /// allow for correct clip selection and pitch modulation
        ///
        /// Attached it to the transform for if it is a moving source
        /// </summary>
        /// <param name="clip"></param>
        /// <param name="position"></param>
        private void PlayParented(AudioClip clip, Transform parent)
        {
            var gameObject = new GameObject("AudioChunk " + name);
            gameObject.transform.SetParent(parent);
            gameObject.transform.localPosition = Vector3.zero;
            
            var audioSource = (AudioSource) gameObject.AddComponent(typeof (AudioSource));
            audioSource.clip = clip;
            audioSource.spatialBlend = 1f;
            audioSource.volume = 1f;
            audioSource.pitch = Random.Range(defaultPitch - pitchVariance, defaultPitch + pitchVariance);
            audioSource.Play();
            Destroy(gameObject, clip.length * (Time.timeScale < 0.009999999776482582 ? 0.01f : Time.timeScale));
        }
    }
}