using Data;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Weapon.Interaction;
using Random = UnityEngine.Random;

namespace Weapon
{
    /// <summary>
    /// Handling of both hands, and all Mouse/Keyboard input for the game.
    ///
    /// See <see cref="Weapon"/>, as most input leads there.
    /// </summary>
    public class InputHandler : MonoBehaviour
    {
        public RectTransform leftWeaponTransform; /// Left weapon Canvas object
        public RectTransform rightWeaponTransform; /// Right weapon Canvas object
        public Image rightWeaponImage; /// The actual image of the right weapon
        public Image leftWeaponImage; /// The actual image of the left weapon
        public Image leftVisual; /// The ammo counter image of the left weapon
        public Image rightVisual; /// The ammo counter image of the right weapon
        public AudioChunk throwSound; /// The sound for throwing out an item (Power cell)

        private bool equippedLeft = true; /// If the left weapon is equipped
        private bool equippedRight = true; /// If the right weapon is equipped

        private Weapon leftWeapon;
        private Weapon rightWeapon;

        private void Awake()
        {
            leftWeapon = new Weapon(this.leftWeaponTransform, this.leftWeaponImage, true);
            rightWeapon = new Weapon(this.rightWeaponTransform, this.rightWeaponImage, false);
        }

        public void LMB(InputAction.CallbackContext ctx)
        {
            if (PlayerVariables.instance.pause.paused) return;
            if (PlayerVariables.instance.deathScreenHandler.dead) return;

            if (ctx.performed)
            {
                leftWeapon.TryUse();
                leftWeapon.Attack(equippedLeft);
            } else if (ctx.canceled) leftWeapon.PostUse();
        }
        
        public void RMB(InputAction.CallbackContext ctx)
        {
            if (PlayerVariables.instance.pause.paused) return;
            if (PlayerVariables.instance.deathScreenHandler.dead) return;
            
            if (ctx.performed)
            {
                rightWeapon.TryUse();
                rightWeapon.Attack(equippedRight);
            } else if (ctx.canceled) rightWeapon.PostUse();
        }

        public void LeftEquip(InputAction.CallbackContext ctx)
        {
            if (PlayerVariables.instance.pause.paused) return;
            if (PlayerVariables.instance.deathScreenHandler.dead) return;
            
            if (!ctx.performed || !leftWeapon.CanPocket()) return;
            
            if (leftWeapon.currentItem != null)
            {
                //Drop power cell when trying to swap hands.
                var obj = Instantiate(leftWeapon.currentItem.dropPrefab, transform.position + (PlayerVariables.instance.camCore.forward * 1) + new Vector3(0, 2, 0), Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                obj.transform.localScale = new Vector3(0.05F, 0.05F, 0.05F);
                if (obj.TryGetComponent<Rigidbody>(out var rb))
                {
                    var force = PlayerVariables.instance.camCore.forward * 4;
                    rb.AddForce(force, ForceMode.VelocityChange);
                }
                throwSound.Play(transform.position);
                leftWeapon.EquipItem(null);
                return;
            }
            equippedLeft = !equippedLeft;
            leftWeapon.Bump();
        }
        
        public void RightEquip(InputAction.CallbackContext ctx)
        {
            if (PlayerVariables.instance.pause.paused) return;
            if (PlayerVariables.instance.deathScreenHandler.dead) return;
            
            if (!ctx.performed || !rightWeapon.CanPocket()) return;
            
            if (rightWeapon.currentItem != null)
            {
                //Drop power cell when trying to swap hands.
                var obj = Instantiate(rightWeapon.currentItem.dropPrefab, transform.position + (PlayerVariables.instance.camCore.forward * 1) + new Vector3(0, 2, 0), Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                obj.transform.localScale = new Vector3(0.05F, 0.05F, 0.05F);
                if (obj.TryGetComponent<Rigidbody>(out var rb))
                {
                    var force = PlayerVariables.instance.camCore.forward * 4;
                    rb.AddForce(force, ForceMode.VelocityChange);
                }
                throwSound.Play(transform.position);
                rightWeapon.EquipItem(null);
                return;
            }
            equippedRight = !equippedRight;
            rightWeapon.Bump();
        }

        private void Update()
        {
            if (PlayerVariables.instance.pause.paused) return;
            if (PlayerVariables.instance.deathScreenHandler.dead) return;
            
            this.leftWeapon.Update(equippedLeft);
            this.rightWeapon.Update(equippedRight);
            
            var raycast = Physics.Raycast(PlayerVariables.instance.cam.transform.position, PlayerVariables.instance.cam.transform.forward, out var hit, 3);
            if (raycast)
            {
                if (hit.collider.TryGetComponent<IHaveAHint>(out var hint))
                {
                    leftVisual.enabled = hint.ShouldRender(leftWeapon);
                    rightVisual.enabled = hint.ShouldRender(rightWeapon);
                } else
                {
                    leftVisual.enabled = false;
                    rightVisual.enabled = false;
                }
            }
            else
            {
                leftVisual.enabled = false;
                rightVisual.enabled = false;
            }
        }
    }
}