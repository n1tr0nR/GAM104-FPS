using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Objects
{
    public class PowerCellHolder : MonoBehaviour
    {
        public PowerCellSlotHandler[] slots;
        
        public TextMeshPro text; ///Text on the object showing if it's powered or not
        public string noPower; ///Without power text
        public string withPower; ///With power text
                                 ///
        public UnityEvent allCellsInserted;

        private bool _prevState;

        private void Update()
        {
            if (IsAllCellsIn() && !_prevState) allCellsInserted.Invoke();
            _prevState = IsAllCellsIn();
            
            // Only show the object if they're actually
            // equipped within the holder.
            foreach (var powerCellSlotHandler in slots)
            {
                powerCellSlotHandler.toEnable.SetActive(powerCellSlotHandler.slot.isInserted);
            }
            
            //Change the text and color
            if (IsAllCellsIn())
            {
                text.text = withPower;
                text.color = Color.green;
            }
            else
            {
                text.text = noPower;
                text.color = Color.red;
            }
        }

        public bool IsAllCellsIn()
        {
            var count = slots.Count(powerCellSlotHandler => powerCellSlotHandler.slot.isInserted);
            return count == slots.Length;
        }
    }

    [Serializable]
    public struct PowerCellSlotHandler
    {
        public GameObject toEnable;
        public PowerCellSlot slot;
    }
}