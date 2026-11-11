using Data;
using UnityEngine;
using Weapon.Interaction;

namespace Objects
{
    public class PowerCellSlot : MonoBehaviour, IHaveAHint
    {
        public bool isInserted; /// Whether the slot is the top slot.
        public Transform target; /// Transform target of the power cell; For visual animation when inserting 
        public AudioChunk insert; /// The Audio played when the cell is inserted

        private Vector3 setPos; /// Original position of the target, for the animation
        
        private void Awake()
        {
            setPos = target.localPosition;
        }
        
        /// <summary>
        /// <see cref="Weapon"/>, Its coded specifically for the power cells
        /// to allow inserting into the machine
        /// </summary>
        public void OnInteracted(Weapon.Weapon weapon)
        {
            isInserted = true;
            insert.Play(transform.position);
            target.localPosition = target.transform.forward * 0.5F;
            weapon.EquipItem(null);
        }

        private void Update()
        {
            // Always lerp back to the original position, so that when setting
            // the position in the "OnInteracted" method, it'll animate back to the original
            target.localPosition = Vector3.Lerp(target.localPosition, setPos, 5 * Time.deltaTime);
        }
        
        /// <summary>
        /// <see cref="IHaveAHint"/>
        /// </summary>
        public bool ShouldRender(Weapon.Weapon weapon)
        {
            return false; //TODO: Check if its a power cell item
        }
    }
}