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

        private float movementOffset;

        private int bullets = 8;
        private bool reloading;
        private float reload;
        private float lrLerp;

        private float airTime;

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
            if (reloading) return;
            if (bullets <= 0)
            {
                StartReload();
                return;
            }
            
            
            useTime = MAX_USE_TIME;
            PlayerVariables.instance.screenshake.Shake(0.025F);
            bullets--;
            
            var raycast = Physics.Raycast(PlayerVariables.instance.cam.transform.position, PlayerVariables.instance.cam.transform.forward, out var hit, 100);
            if (raycast)
            {
                PlayerVariables.instance.SpawnBullet(leftHand ? PlayerVariables.instance.leftHandBulletSpawn.position : PlayerVariables.instance.rightHandBulletSpawn.position, hit.point);
            }
            else
            {
                PlayerVariables.instance.SpawnBullet(leftHand ? PlayerVariables.instance.leftHandBulletSpawn.position : PlayerVariables.instance.rightHandBulletSpawn.position, PlayerVariables.instance.cam.transform.forward * 100);
            }
            Debug.Log("Bullets left = " + bullets);
        }

        private void StartReload()
        {
            reloading = true;
        }

        public void Update()
        {
            useTime = Mathf.Lerp(useTime, 0, 8 * Time.deltaTime);

            if (!PlayerVariables.instance.motor.controller.isGrounded)
            {
                airTime = Mathf.Lerp(airTime, 1, 1 * Time.deltaTime);
            }
            else
            {
                airTime = Mathf.Lerp(airTime, 0, 6 * Time.deltaTime);
            }

            if (reloading)
            {
                reload = Mathf.Lerp(reload, 1, 2.5F * Time.deltaTime);
                if (reload >= 0.9F)
                {
                    reloading = false;
                    bullets = 8;
                }
            }
            else
            {
                if (reload != 0)
                {
                    reload = Mathf.Lerp(reload, 1, 5 * Time.deltaTime);
                    if (reload >= 0.99F)
                    {
                        reload = 0;
                    }
                }
            }

            if (reloading)
            {
                image.sprite = reload is >= 0.85F and <= 0.9F
                    ? PlayerVariables.instance.weaponShoot
                    : PlayerVariables.instance.weaponNormal;
            }
            else
            {
                image.sprite = UseLerp() >= 0.35F
                    ? PlayerVariables.instance.weaponShoot
                    : PlayerVariables.instance.weaponNormal;
            }
            
            var curvedLerp = PlayerVariables.instance.gunShootAnimationCurve.Evaluate(1.0F - UseLerp());
            
            var offset = new Vector3(-100, 50, 0) * curvedLerp;
            if (!leftHand) offset = new Vector3(100, 50, 0) * curvedLerp;

            var baseVel = PlayerVariables.instance.motor.MovementVelocity;
            var vec2Vel = new Vector2(baseVel.x, baseVel.z);
            if (!PlayerVariables.instance.motor.controller.isGrounded)
            {
                vec2Vel = Vector2.zero;
            }
            movementOffset = Mathf.Lerp(movementOffset, Mathf.Clamp(Mathf.Abs(vec2Vel.magnitude), 0, 1), 4 * Time.deltaTime);

            PlayerVariables.instance.debugSlider.value = this.reload;
            var rotation = PlayerVariables.instance.gunRotationOffsetZ.Evaluate(reload);
            var position = new Vector3(
                PlayerVariables.instance.gunPositionOffsetX.Evaluate(reload),
                PlayerVariables.instance.gunPositionOffsetY.Evaluate(reload),
                0
                    );

            if (leftHand)
            {
                position = new Vector3(
                    -PlayerVariables.instance.gunPositionOffsetX.Evaluate(reload),
                    PlayerVariables.instance.gunPositionOffsetY.Evaluate(reload),
                    0
                );
            }

            var left = 0.0F;
            if (movementOffset >= 0.1F)
            {
                left = PlayerVariables.instance.motor.Input.x;
            }

            lrLerp = Mathf.Lerp(lrLerp, left, 5 * Time.deltaTime);
            rectTransform.localPosition = startPosition + offset + position + GetPosition() + GetMovementPosition(movementOffset, lrLerp) + new Vector3(0, airTime * 100, 0);

            rectTransform.localRotation = !leftHand ? Quaternion.Euler(0, 0, -45 * curvedLerp - rotation) : Quaternion.Euler(0, 0, 45 * curvedLerp + rotation);
        }

        private Vector3 GetPosition()
        {
            var sin = Mathf.Sin(Time.time + (leftHand ? 1 : 512F));
            var cos = Mathf.Cos(Time.time + (leftHand ? 1 : 512F));
            return new Vector3(sin * 10, cos * 10, 0);
        } 
        
        private Vector3 GetMovementPosition(float movement, float left)
        {
            var sin = Mathf.Sin((Time.time * 7) + (leftHand ? 1 : 512F));
            var cos = Mathf.Cos((Time.time * 7) + (leftHand ? 1 : 512F));
            return new Vector3(sin * 15 + (35 * -left), cos * 30, 0) * movement;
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
