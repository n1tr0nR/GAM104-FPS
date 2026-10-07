using System;
using Data;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Weapon.Interaction;
using Random = UnityEngine.Random;

namespace Weapon
{
    public class InputHandler : MonoBehaviour
    {
        public RectTransform leftWeaponTransform;
        public RectTransform rightWeaponTransform;
        public Image rightWeaponImage;
        public Image leftWeaponImage;
        public Image leftVisual;
        public Image rightVisual;
        public AudioChunk throwSound;

        private bool equippedLeft = true;
        private bool equippedRight = true;

        private Weapon leftWeapon;
        private Weapon rightWeapon;

        private void Awake()
        {
            leftWeapon = new Weapon(this.leftWeaponTransform, this.leftWeaponImage, true);
            rightWeapon = new Weapon(this.rightWeaponTransform, this.rightWeaponImage, false);
        }

        public void LMB(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) leftWeapon.Attack(equippedLeft);
        }
        
        public void RMB(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) rightWeapon.Attack(equippedRight);
        }

        public void LeftEquip(InputAction.CallbackContext ctx)
        {
            if (ctx.performed && leftWeapon.CanPocket())
            {
                if (leftWeapon.powerCell)
                {
                    //Drop power cell when trying to swap hands.
                    var obj = Instantiate(PlayerVariables.instance.powerCellPrefab, transform.position + (PlayerVariables.instance.camCore.forward * 1) + new Vector3(0, 2, 0), Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                    obj.transform.localScale = new Vector3(0.05F, 0.05F, 0.05F);
                    if (obj.TryGetComponent<Rigidbody>(out var rb))
                    {
                        var force = PlayerVariables.instance.camCore.forward * 4;
                        rb.AddForce(force, ForceMode.VelocityChange);
                    }
                    throwSound.Play(transform.position);
                    leftWeapon.SetPowerCell(false);
                    return;
                }
                equippedLeft = !equippedLeft;
                leftWeapon.Bump();
            }
        }
        
        public void RightEquip(InputAction.CallbackContext ctx)
        {
            if (ctx.performed && rightWeapon.CanPocket())
            {
                if (rightWeapon.powerCell)
                {
                    //Drop power cell when trying to swap hands.
                    var obj = Instantiate(PlayerVariables.instance.powerCellPrefab, transform.position + (PlayerVariables.instance.camCore.forward * 1) + new Vector3(0, 2, 0), Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
                    obj.transform.localScale = new Vector3(0.05F, 0.05F, 0.05F);
                    if (obj.TryGetComponent<Rigidbody>(out var rb))
                    {
                        var force = PlayerVariables.instance.camCore.forward * 4;
                        rb.AddForce(force, ForceMode.VelocityChange);
                    }
                    throwSound.Play(transform.position);
                    rightWeapon.SetPowerCell(false);
                    return;
                }
                equippedRight = !equippedRight;
                rightWeapon.Bump();
            }
        }

        private void Update()
        {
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