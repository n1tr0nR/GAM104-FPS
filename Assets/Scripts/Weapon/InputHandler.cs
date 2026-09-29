using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Weapon
{
    public class InputHandler : MonoBehaviour
    {
        public RectTransform leftWeaponTransform;
        public RectTransform rightWeaponTransform;
        public Image rightWeaponImage;
        public Image leftWeaponImage;

        private Weapon leftWeapon;
        private Weapon rightWeapon;

        private void Awake()
        {
            leftWeapon = new Weapon(this.leftWeaponTransform, this.leftWeaponImage, true);
            rightWeapon = new Weapon(this.rightWeaponTransform, this.rightWeaponImage, false);
        }

        public void LMB(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) leftWeapon.Shoot();
        }
        
        public void RMB(InputAction.CallbackContext ctx)
        {
            if (ctx.performed) rightWeapon.Shoot();
        }

        private void Update()
        {
            this.leftWeapon.Update();
            this.rightWeapon.Update();
        }
    }
}