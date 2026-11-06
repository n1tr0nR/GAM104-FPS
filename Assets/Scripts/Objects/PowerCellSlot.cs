using System;
using Data;
using UnityEngine;
using Weapon.Interaction;

namespace Objects
{
    public class PowerCellSlot : MonoBehaviour, IHaveAHint
    {
        public bool top; /// Whether the slot is the top slot. TODO: Maybe change this to an enum? Ie, Slot.TOP or Slot.BOTTOM
        public PowerCellHolder holder; /// Target holder it would insert into
        public Transform target; /// Transform target of the power cell; For visual animation when inserting 
        public AudioChunk insert; /// The Audio played when the cell is inserted

        private bool equipped; /// If it was inserted

        private Vector3 setPos; /// Original position of the target, for the animation
        private Vector3 setEuler; /// Original rotation of the target, for the animation
        
        private void Awake()
        {
            setPos = target.localPosition;
            setEuler = target.localRotation.eulerAngles;
        }

        
        /// <summary>
        /// <see cref="Weapon"/>, Its coded specifically for the power cells
        /// to allow inserting into the machine
        /// </summary>
        public void OnInteracted(Weapon.Weapon weapon)
        {
            switch (top)
            {
                case true when !holder.equippedTop:
                    holder.equippedTop = true; //Set the holder to true
                    weapon.EquipItem(null); //Remove the power cell item from the hand
                    target.localPosition = setPos + new Vector3(0, 0.35F, 0.35F); //Set the animation position
                    insert.Play(transform.position); //Play the sound effect
                    equipped = true;
                    break;
                case false when !holder.equippedBottom:
                    holder.equippedBottom = true; //Set the holder to true
                    weapon.EquipItem(null); //Remove the power cell item from the hand
                    target.localPosition = setPos + new Vector3(0, 0.35F, 0.35F); //Set the animation position
                    insert.Play(transform.position); //Play the sound effect
                    equipped = true;
                    break;
            }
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