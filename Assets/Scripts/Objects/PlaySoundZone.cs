using System;
using Data;
using UnityEngine;
using UnityEngine.Events;
using Weapon;

namespace Objects
{
    public class PlaySoundZone : MonoBehaviour
    {
        public AudioClip clip;
        public float pitchVariation;

        public UnityEvent onTrigger;

        private bool played;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !played)
            {
                played = true;
                var audioChunk = ScriptableObject.CreateInstance<AudioChunk>();
                audioChunk.clips = new[] { clip };
                audioChunk.clips[0] = clip;
                audioChunk.defaultPitch = 1;
                audioChunk.pitchVariance = pitchVariation;
                
                onTrigger.Invoke();
                audioChunk.PlayParented(other.transform);
                PlayerVariables.instance.screenshake.Shake(0.25F);
            }
        }
    }
}