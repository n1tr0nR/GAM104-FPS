using System;
using TMPro;
using UnityEngine;

namespace Objects
{
    public class PowerCellHolder : MonoBehaviour
    {
        [HideInInspector] public bool equippedTop; ///If the top power cell is inserted
        [HideInInspector] public bool equippedBottom; ///If the bottom power cell is inserted

        public GameObject top; ///Top power cell transform
        public GameObject bottom; ///Bottom power cell transform
        
        public TextMeshPro text; ///Text on the object showing if it's powered or not
        public string noPower; ///Without power text
        public string withPower; ///With power text

        private void Update()
        {
            // Only show the object if they're actually
            // equipped within the holder.
            top.SetActive(equippedTop);
            bottom.SetActive(equippedBottom);
            
            
            //Change the text and color
            if (equippedTop && equippedBottom)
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
    }
}