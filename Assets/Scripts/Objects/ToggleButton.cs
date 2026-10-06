using UnityEngine;
using Weapon;
using Weapon.Interaction;

namespace Objects
{
    /// <summary>
    /// Debug class for testing if the interaction is functional
    /// I tweaked this so this class will be the button class used for the "ending door"
    /// </summary>
    public class ToggleButton : MonoBehaviour, Interactable
    {
        public Material material;
        public Renderer renderedObject;
        public PowerCellHolder holder;
        public Transform door;

        private bool on;
        private Vector3 setPos;

        private void Awake()
        {
            renderedObject.material = new Material(material);
            setPos = door.position;
        }

        /// <summary>
        /// Called whenever the button is punched
        /// </summary>
        public void OnInteracted(Weapon.Weapon weapon, Transform player)
        {
            //Don't work unless both power cells were inserted
            if (!holder.equippedBottom || !holder.equippedTop) return;
            on = !on;
        }

        private void Update()
        {
            renderedObject.material.color = on ? Color.green : Color.red;
            
            var targetPosition = on ? setPos + new Vector3(0, 4, 0) : setPos;
            door.position = Vector3.Lerp(door.position, targetPosition, Time.deltaTime * 0.5F);
            var distance = Vector3.Distance(door.position, targetPosition);
            if (distance >= 0.1F)
            {
                PlayerVariables.instance.screenshake.Shake(0.0001F * distance); //Shake the screen when the door is opening
            }
        }
    }
}