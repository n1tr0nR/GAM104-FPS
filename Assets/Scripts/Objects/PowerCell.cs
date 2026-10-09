using System;
using Data;
using UnityEngine;
using Weapon.Interaction;

namespace Objects
{
    public class PowerCell : MonoBehaviour, Punchable, IHaveAHint
    {
        public AudioChunk hitSound; ///Sound for when the object hits the ground/other colliders
        
        /// <summary>
        /// <see cref="Punchable"/>
        /// </summary>
        public void OnPunched(Weapon.Weapon weapon, Transform player)
        {
            weapon.SetPowerCell(true);
            Destroy(gameObject);
        }

        private void Update()
        {
            // Always lerp the scale up to 1;
            // When its dropped, the scale is set to 0.1F on all axis, giving it the effect that it
            // fades in instead of spawning.
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1, 1, 1), 5 * Time.deltaTime); 
        }
        
        /// <summary>
        /// <see cref="IHaveAHint"/>
        /// </summary>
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