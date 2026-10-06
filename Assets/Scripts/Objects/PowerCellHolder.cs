using System;
using TMPro;
using UnityEngine;

namespace Objects
{
    public class PowerCellHolder : MonoBehaviour
    {
        [HideInInspector] public bool equippedTop;
        [HideInInspector] public bool equippedBottom;

        public GameObject top;
        public GameObject bottom;
        
        public TextMeshPro text;
        public string noPower;
        public string withPower;

        private void Update()
        {
            top.SetActive(equippedTop);
            bottom.SetActive(equippedBottom);
            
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