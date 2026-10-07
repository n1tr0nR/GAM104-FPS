using System;
using Data;
using UnityEngine;
using Weapon.Interaction;

namespace Objects
{
    public class PowerCell : MonoBehaviour, Punchable, IHaveAHint
    {
        public AudioChunk hitSound;
        
        public void OnPunched(Weapon.Weapon weapon, Transform player)
        {
            weapon.SetPowerCell(true);
            Destroy(gameObject);
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1, 1, 1), 5 * Time.deltaTime);
        }

        public bool ShouldRender(Weapon.Weapon weapon)
        {
            return !weapon.powerCell && !weapon.Equipped();
        }

        private void OnCollisionEnter(Collision collision)
        {
            hitSound.Play(transform.position);
        }
    }
}