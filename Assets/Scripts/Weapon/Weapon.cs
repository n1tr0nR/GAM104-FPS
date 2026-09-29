
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Weapon
{
    public class Weapon
    {
        private const float MAX_USE_TIME = 0.25F;
        
        private readonly RectTransform rectTransform;
        private readonly Image image;
        private readonly bool leftHand;
        private readonly Vector3 startPosition;

        public Weapon(RectTransform rectTransform, Image image, bool leftHand)
        {
            this.rectTransform = rectTransform;
            this.startPosition = rectTransform.localPosition;
            this.image = image;
            this.leftHand = leftHand;
        }
        
        private float useTime;

        public void Shoot()
        {
            useTime = MAX_USE_TIME;
            PlayerVariables.instance.screenshake.Shake(0.1F);
            
            var raycast = Physics.Raycast(PlayerVariables.instance.cam.transform.position, PlayerVariables.instance.cam.transform.forward, out var hit, 100);
            if (raycast)
            {
                PlayerVariables.instance.SpawnBullet(leftHand ? PlayerVariables.instance.leftHandBulletSpawn.position : PlayerVariables.instance.rightHandBulletSpawn.position, hit.point);
            }
            else
            {
                PlayerVariables.instance.SpawnBullet(leftHand ? PlayerVariables.instance.leftHandBulletSpawn.position : PlayerVariables.instance.rightHandBulletSpawn.position, PlayerVariables.instance.cam.transform.forward * 100);
            }
        }

        public void Update()
        {
            useTime = Mathf.Lerp(useTime, 0, 8 * Time.deltaTime);
            
            image.sprite = UseLerp() >= 0.35F
                ? PlayerVariables.instance.weaponShoot
                : PlayerVariables.instance.weaponNormal;
            
            var curvedLerp = PlayerVariables.instance.gunShootAnimationCurve.Evaluate(1.0F - UseLerp());
            
            var offset = new Vector3(-100, 50, 0) * curvedLerp;
            if (!leftHand) offset = new Vector3(100, 50, 0) * curvedLerp;
            
            rectTransform.localPosition = startPosition + offset + GetPosition();

            rectTransform.localRotation = !leftHand ? Quaternion.Euler(0, 0, -45 * curvedLerp) : Quaternion.Euler(0, 0, 45 * curvedLerp);
        }

        public Vector3 GetPosition()
        {
            var sin = Mathf.Sin(Time.time + (leftHand ? 1 : 512F));
            var cos = Mathf.Cos(Time.time + (leftHand ? 1 : 512F));
            return new Vector3(sin * 10, cos * 10, 0);
        } 

        public bool Using()
        {
            return useTime > 0;
        }

        public float UseLerp()
        {
            return useTime / MAX_USE_TIME;
        }
    }
}
