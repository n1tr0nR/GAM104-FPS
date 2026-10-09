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
            setPos = target.position;
            setEuler = target.eulerAngles;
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
                    weapon.SetPowerCell(false); //Remove the power cell item from the hand
                    target.position = setPos + new Vector3(0, 0, 0.5F); //Set the animation position
                    target.rotation = Quaternion.Euler(setEuler + new Vector3(45, 0, 0));
                    insert.Play(transform.position); //Play the sound effect
                    equipped = true;
                    break;
                case false when !holder.equippedBottom:
                    holder.equippedBottom = true; //Set the holder to true
                    weapon.SetPowerCell(false); //Remove the power cell item from the hand
                    target.position = setPos + new Vector3(0, 0, 0.5F); //Set the animation position
                    target.rotation = Quaternion.Euler(setEuler + new Vector3(45, 0, 0));
                    insert.Play(transform.position); //Play the sound effect
                    equipped = true;
                    break;
            }
        }

        private void Update()
        {
            // Always lerp back to the original position, so that when setting
            // the position in the "OnInteracted" method, it'll animate back to the original
            target.position = Vector3.Lerp(target.position, setPos, 5 * Time.deltaTime);
            target.rotation = Quaternion.Euler(Vector3.Lerp(target.eulerAngles, setEuler, 5 * Time.deltaTime));
        }
        
        /// <summary>
        /// <see cref="IHaveAHint"/>
        /// </summary>
        public bool ShouldRender(Weapon.Weapon weapon)
        {
            return !equipped && weapon.powerCell;
        }
    }
}