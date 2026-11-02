using Objects;
using UnityEngine;
using UnityEngine.UI;
using Weapon.Interaction;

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
        public bool powerCell;
        private bool equipped;

        public Weapon(RectTransform rectTransform, Image image, bool leftHand)
        {
            this.rectTransform = rectTransform;
            this.startPosition = rectTransform.localPosition;
            this.image = image;
            this.leftHand = leftHand;
        }
        
        private float useTime;

        public void Attack(bool equipped)
        {
            if (powerCell)
            {
                var raycast = Physics.Raycast(PlayerVariables.instance.cam.transform.position, PlayerVariables.instance.cam.transform.forward, out var hit, 3);
                if (raycast)
                {
                    if (hit.collider.TryGetComponent<PowerCellSlot>(out var comp))
                    {
                        comp.OnInteracted(this);
                    }
                }
                return;
            }
            if (Using()) return;
            if (equipped)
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
                PlayerVariables.instance.fireChunk.PlayParented(PlayerVariables.instance.cam);
                
                var backward = PlayerVariables.instance.oritentation.rotation * Vector3.back; //Calculate the rotation direction from the orientation
                PlayerVariables.instance.motor.AddImpulse(backward * 3);
            
                var raycast = Physics.Raycast(PlayerVariables.instance.cam.transform.position, PlayerVariables.instance.cam.transform.forward, out var hit, 100);
                if (raycast)
                {
                    PlayerVariables.instance.SpawnBullet(leftHand ? PlayerVariables.instance.leftHandBulletSpawn.position : PlayerVariables.instance.rightHandBulletSpawn.position, hit.point);
                    PlayerVariables.instance.SpawnImpact(hit.point, hit.normal + new Vector3(-90, 0, 0));
                    if (hit.collider.TryGetComponent<Shootable>(out var comp))
                    {
                        Debug.Log(hit.transform.name);
                        comp.OnShot(this, PlayerVariables.instance.transform);
                    }

                    if (hit.collider.TryGetComponent<Rigidbody>(out var rb))
                    {
                        var force = PlayerVariables.instance.camCore.forward * 2;
                        rb.AddForce(force, ForceMode.Impulse);
                    }
                }
                else
                {
                    PlayerVariables.instance.SpawnBullet(leftHand ? PlayerVariables.instance.leftHandBulletSpawn.position : PlayerVariables.instance.rightHandBulletSpawn.position, PlayerVariables.instance.cam.transform.forward * 100);
                }
            }
            else
            {
                useTime = MAX_USE_TIME;
                PlayerVariables.instance.swingChunk.PlayParented(PlayerVariables.instance.cam);
                
                var raycast = Physics.Raycast(PlayerVariables.instance.cam.transform.position, PlayerVariables.instance.cam.transform.forward, out var hit, 3);
                if (raycast)
                {
                    PlayerVariables.instance.hitChunk.PlayParented(PlayerVariables.instance.cam);
                    PlayerVariables.instance.screenshake.Shake(0.05F);
                    PlayerVariables.instance.SpawnImpact(hit.point, hit.normal + new Vector3(-90, 0, 0));
                    if (hit.collider.TryGetComponent<Punchable>(out var comp))
                    {
                        comp.OnPunched(this, PlayerVariables.instance.transform);
                    }
                }
            }
        }

        public void SetPowerCell(bool value)
        {
            powerCell = value;
            Bump();
        }

        private void StartReload()
        {
            reloading = true;
            PlayerVariables.instance.reloadChunk.PlayParented(PlayerVariables.instance.cam);
        }

        public void Update(bool equipped)
        {
            this.equipped = equipped;
            if (equipped) UpdateGun(); else UpdateHands();
            
            
            var distanceFromCenter = Vector2.Distance(rectTransform.localPosition, new Vector2(0, 0));
            var dist = distanceFromCenter / 200F;
            dist -= 0.6F;
            dist = Mathf.Clamp(dist, 0F, 1F);
            dist = 1.0F - dist;
            var color = Color.lightGoldenRodYellow;
            var ammoColor = Color.paleGreen;
            if (this.equipped && this.Using())
            {
                dist = 1;
                color = Color.softYellow;
            }
            
            color.r *= dist;
            color.g *= dist;
            color.b *= dist;
            
            ammoColor.r *= Mathf.Clamp01(dist * 4);
            ammoColor.g *= Mathf.Clamp01(dist * 4);
            ammoColor.b *= Mathf.Clamp01(dist * 4);
            
            image.color = color;
            
            var otherImg = leftHand ? PlayerVariables.instance.leftCounter : PlayerVariables.instance.rightCounter;
            otherImg.color = ammoColor;
            
            if (powerCell) image.sprite = PlayerVariables.instance.powerCell;
            
            if (leftHand)
            {
                var img = PlayerVariables.instance.leftCounter;
                img.enabled = equipped;
                
                if (reloading)
                {
                    img.sprite = reload is >= 0.85F and <= 0.9F
                        ? PlayerVariables.instance.cockedAmmo
                        : PlayerVariables.instance.ammoCounters[bullets];
                }
                else
                {
                    img.sprite = UseLerp() >= 0.35F
                        ? PlayerVariables.instance.shootAmmo
                        : PlayerVariables.instance.ammoCounters[bullets];
                }
            } else
            {
                var img = PlayerVariables.instance.rightCounter;
                img.enabled = equipped;
                if (reloading)
                {
                    img.sprite = reload is >= 0.85F and <= 0.9F
                        ? PlayerVariables.instance.cockedAmmo
                        : PlayerVariables.instance.flippedAmmoCounters[bullets];
                }
                else
                {
                    img.sprite = UseLerp() >= 0.35F
                        ? PlayerVariables.instance.shootAmmo
                        : PlayerVariables.instance.flippedAmmoCounters[bullets];
                }
            }
        }

        public void Bump()
        {
            rectTransform.localPosition -= new Vector3(0, 200, 0);
        }

        private void UpdateHands()
        {
            useTime = Mathf.Lerp(useTime, 0, 8 * Time.deltaTime);
            
            image.sprite = PlayerVariables.instance.fists;
            
            var baseVel = PlayerVariables.instance.motor.MovementVelocity;
            var vec2Vel = new Vector2(baseVel.x, baseVel.z);
            if (!PlayerVariables.instance.motor.controller.isGrounded)
            {
                vec2Vel = Vector2.zero;
            }
            movementOffset = Mathf.Lerp(movementOffset, Mathf.Clamp(Mathf.Abs(vec2Vel.magnitude), 0, 1), 4 * Time.deltaTime);

            var left = 0.0F;
            if (movementOffset >= 0.1F)
            {
                left = PlayerVariables.instance.motor.Input.x;
            }

            var curved = PlayerVariables.instance.fistPunchAnimationCurve.Evaluate(1.0F - UseLerp());
            var offset = this.leftHand ? new Vector3(200, 150, 0) : new Vector3(-200, 150, 0);
            offset *= curved;

            lrLerp = Mathf.Lerp(lrLerp, left, 5 * Time.deltaTime);
            var target = startPosition + GetPosition() + offset + GetMovementPosition(movementOffset, lrLerp) + new Vector3(0, airTime * 100, 0);
            rectTransform.localPosition = Vector3.Lerp(rectTransform.localPosition, target, 10 * Time.deltaTime);
            rectTransform.localRotation = Quaternion.Euler(0, 0, leftHand ? 30 * curved : -30 * curved);
            rectTransform.localScale = new Vector3(leftHand ? 1 : -1, 1, 1) - (new Vector3(leftHand ? curved : -curved, curved, 1) * 0.5F);
        }

        private void UpdateGun()
        {
            useTime = Mathf.Lerp(useTime, 0, 6 * Time.deltaTime);

            airTime = !PlayerVariables.instance.motor.controller.isGrounded ? Mathf.Lerp(airTime, 1, 1 * Time.deltaTime) : Mathf.Lerp(airTime, 0, 6 * Time.deltaTime);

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
                    ? PlayerVariables.instance.weaponCocked
                    : PlayerVariables.instance.weaponNormal;
            }
            else
            {
                image.sprite = UseLerp() >= 0.35F
                    ? PlayerVariables.instance.weaponShoot
                    : PlayerVariables.instance.weaponNormal;
            }
            
            var curvedLerp = PlayerVariables.instance.gunShootAnimationCurve.Evaluate(1.0F - UseLerp());
            
            var offset = new Vector3(-50, 50, 0) * curvedLerp;
            if (!leftHand) offset = new Vector3(50, 50, 0) * curvedLerp;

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
            var target = startPosition + offset + position + GetPosition() + GetMovementPosition(movementOffset, lrLerp) + new Vector3(0, airTime * 100, 0);
            rectTransform.localPosition = Vector3.Lerp(rectTransform.localPosition, target, 10 * Time.deltaTime);
            rectTransform.localRotation = !leftHand ? Quaternion.Euler(0, 0, -15 * curvedLerp - rotation) : Quaternion.Euler(0, 0, 15 * curvedLerp + rotation);
            rectTransform.localScale = new Vector3(leftHand ? 1 : -1, 1, 1);
        }

        private Vector3 GetPosition()
        {
            var sin = Mathf.Sin(Time.time + (leftHand ? 1 : 512F));
            var cos = Mathf.Cos(Time.time + (leftHand ? 1 : 512F));
            return new Vector3(sin * 10, cos * 10, 0);
        } 
        
        private Vector3 GetMovementPosition(float movement, float left)
        {
            var sin = Mathf.Sin((Time.time * 5.5F) + (leftHand ? 1 : 512F));
            var cos = Mathf.Cos((Time.time * 5.5F) + (leftHand ? 1 : 512F));
            return new Vector3(sin * 15 + (35 * -left), cos * 30, 0) * movement;
        } 

        public bool Using()
        {
            return useTime > 0.1;
        }

        public float UseLerp()
        {
            return useTime / MAX_USE_TIME;
        }

        public bool CanPocket()
        {
            return !Using() && !reloading;
        }

        public bool Equipped()
        {
            return equipped;
        }
    }
}
