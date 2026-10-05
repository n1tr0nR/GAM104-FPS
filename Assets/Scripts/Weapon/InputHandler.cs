using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Weapon
{
    public class InputHandler : MonoBehaviour
    {
        public RectTransform leftWeaponTransform;
        public RectTransform rightWeaponTransform;
        public Image rightWeaponImage;
        public Image leftWeaponImage;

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
                    Instantiate(PlayerVariables.instance.powerCellPrefab, transform.position + (PlayerVariables.instance.camCore.forward * 3) + new Vector3(0, 2, 0), Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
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
                    Instantiate(PlayerVariables.instance.powerCellPrefab, transform.position + (PlayerVariables.instance.camCore.forward * 3) + new Vector3(0, 2, 0), Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360)));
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
        }
    }
}