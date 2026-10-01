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

        private bool on;

        private void Awake()
        {
            renderedObject.material = new Material(material);
        }

        public void OnInteracted(Weapon.Weapon weapon, Transform player)
        {
            on = !on;
        }

        private void Update()
        {
            renderedObject.material.color = on ? Color.green : Color.red;
        }
    }
}