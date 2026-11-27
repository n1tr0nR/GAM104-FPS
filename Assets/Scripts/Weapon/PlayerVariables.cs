using System;
using System.Collections;
using Assets.Scripts.Hud;
using Data;
using Data.Messages;
using Hud;
using Player;
using UnityEngine;
using UnityEngine.UI;
using Weapon.Bullet;

namespace Weapon
{
    /// <summary>
    /// Instanced class with many public variables, references and helper methods
    /// that can be called from any class.
    /// </summary>
    public class PlayerVariables : MonoBehaviour
    {
        public static PlayerVariables instance;

        public MessageManager messageManager;
        public DeathScreenHandler deathScreenHandler;
        public FadeHandler FadeHandler;
        public TaskManager taskManager;
        public Pause pause;

        public Sprite weaponNormal;
        public Sprite weaponShoot;
        public Sprite weaponCocked;
        public Sprite fists;
        public Sprite powerCell;
        public Transform leftHandBulletSpawn;
        public Transform rightHandBulletSpawn;
        public Material bulletMat;
        public GameObject bulletFlarePrefab;
        public GameObject impactPrefab;
        public GameObject powerCellPrefab;

        public Transform cam;
        public Transform camCore;
        public Transform oritentation;
        public AudioSource logSource;
        
        public Sprite[] ammoCounters;
        public Sprite[] flippedAmmoCounters;
        public Sprite cockedAmmo;
        public Sprite shootAmmo;
        public Image leftCounter;
        public Image rightCounter;

        public Motor motor;
        
        public Screenshake screenshake;
        public AnimationCurve gunShootAnimationCurve;
        public AnimationCurve fistPunchAnimationCurve;

        public AudioChunk fireChunk;
        public AudioChunk reloadChunk;
        public AudioChunk swingChunk;
        public AudioChunk hitChunk;
        public AudioChunk stepChunk;
        public float distanceBetweenSteps = 0.25F;

        [Header("Gun Reload Animation Curves")]
        public AnimationCurve gunRotationOffsetZ;
        public AnimationCurve gunPositionOffsetX;
        public AnimationCurve gunPositionOffsetY;
        public Slider debugSlider;
        
        private void Awake()
        {
            instance = this;
            
            messageManager.SendMessage(new Message(MessageType.IMPORTANT, "[ ESCAPE ]"));
            Invoke(nameof(FadeOut), 1);
        }

        private void FadeOut()
        {
            FadeHandler.type = FadeType.Out;
        }

        /// <summary>
        /// Instantiates a bullet visual prefab at a given start and end position
        /// </summary>
        /// <param name="start">The start position, typically the gun barrel</param>
        /// <param name="end">The end position, typically what it hit</param>
        public void SpawnBullet(Vector3 start, Vector3 end)
        {
            var go = new GameObject()
            {
                transform =
                {
                    position = start,
                }
            };
            var bullet = go.AddComponent<BulletTrail>();
            var renderer = go.AddComponent<LineRenderer>();
            
            renderer.material = bulletMat;
            bullet.startPosition = start;
            bullet.endPosition = end;
            
            var flare = Instantiate(bulletFlarePrefab, start, Quaternion.identity);
            Destroy(flare, 1.0F);
        }

        /// <summary>
        /// Instantiates a particle system prefab at a point that it hits
        /// </summary>
        /// <param name="position"></param>
        /// <param name="normal"></param>
        public void SpawnImpact(Vector3 position, Vector3 normal)
        {
            var go = Instantiate(impactPrefab, position, Quaternion.Euler(normal)); //TODO: Redo this rotation calculation- ts is not right
            Destroy(go, 1);
        }

        public void PlaySound(SoundSubtitle soundSubtitle)
        {
            logSource.Stop();
            logSource.clip = soundSubtitle.clip;
            logSource.Play();
            StartCoroutine(Audio(soundSubtitle));
        }
        
        private IEnumerator Audio(SoundSubtitle subtitle)
        {
            foreach (var soundSubtitleData in subtitle.subtitleData)
            {
                yield return new WaitForSeconds(soundSubtitleData.waitTimeInSeconds);
                GlobalSubtitleHandler.Instance.AddSubtitle(soundSubtitleData.text);
            }
        }
    }
}