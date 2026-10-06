using UnityEngine;
using Weapon.Interaction;

namespace Objects
{
    /// <summary>
    /// Debug class for testing if the interaction is functional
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

        public void OnInteracted(Weapon.Weapon weapon, Transform player)
        {
            if (!holder.equippedBottom || !holder.equippedTop) return;
            on = !on;
        }

        private void Update()
        {
            renderedObject.material.color = on ? Color.green : Color.red;
            if (on)
            {
                door.position = Vector3.Lerp(door.position, setPos + new Vector3(0, 4, 0), Time.deltaTime * 5);
            }
            else
            {
                door.position = Vector3.Lerp(door.position, setPos, Time.deltaTime * 5);
            }
        }
    }
}