using UnityEngine;
using Weapon.Interaction;

namespace Player
{
    public class WorldItem : MonoBehaviour, Punchable, IHaveAHint
    {
        public Item item;
        
        public void OnPunched(Weapon.Weapon weapon, Transform player)
        {
            weapon.EquipItem(item);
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
            return weapon.currentItem is null && !weapon.Equipped();
        }

        private void OnCollisionEnter(Collision collision)
        {
            item.hitSound.Play(transform.position);
        }
    }
}