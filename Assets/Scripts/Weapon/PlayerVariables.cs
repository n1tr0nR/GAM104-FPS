using System;
using UnityEngine;
using Weapon.Bullet;

namespace Weapon
{
    public class PlayerVariables : MonoBehaviour
    {
        public static PlayerVariables instance;

        public Sprite weaponNormal;
        public Sprite weaponShoot;
        public Transform leftHandBulletSpawn;
        public Transform rightHandBulletSpawn;
        public Material bulletMat;
        public GameObject bulletFlarePrefab;

        public Transform cam;
        
        public Screenshake screenshake;
        public AnimationCurve gunShootAnimationCurve;
        
        private void Awake()
        {
            instance = this;
        }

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
    }
}