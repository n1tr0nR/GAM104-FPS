using Data;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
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

        public AudioChunk startOpening;
        public AudioChunk opened;
        public AudioChunk pressed;
        public AudioSource openingSource;
        public AnimationCurve openCurve;
        public AnimationCurve closeCurve;

        private bool on;
        private Vector3 setPos;
        private bool opening;

        private float openPercent;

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
            pressed.Play(transform.position);
            //Don't work unless both power cells were inserted
            if (!holder.equippedBottom || !holder.equippedTop) return;
            on = !on;
            startOpening.Play(door.position);
            opening = false;
        }

        private void Update()
        {
            renderedObject.material.color = on ? Color.green : Color.red;
            openPercent += on ? 0.001F : -0.001F;
            openPercent = Mathf.Clamp(openPercent, 0, 1);

            var easingTarget = on ? openCurve.Evaluate(openPercent) : closeCurve.Evaluate(openPercent);
            var targetPosition = setPos + new Vector3(0, 4 * easingTarget, 0);
            door.position = targetPosition;
            var distance = !on ? Vector3.Distance(setPos, targetPosition) : Vector3.Distance(setPos + new Vector3(0, 4, 0), targetPosition);
            
            if (distance >= 0.25F)
            {
                //Loop while opening (i dont gaf)
            }
            else if (!opening)
            {
                PlayerVariables.instance.screenshake.Shake(0.25F); //Shake the screen when the door is opening
                opened.Play(door.position);
                opening = true;
            }
            
            openingSource.volume = distance;
        }
    }
}