using System;
using UnityEngine;

namespace Objects
{
    public class PowerCellHolder : MonoBehaviour
    {
        [HideInInspector] public bool equippedTop;
        [HideInInspector] public bool equippedBottom;

        public GameObject top;
        public GameObject bottom;

        private void Update()
        {
            top.SetActive(equippedTop);
            bottom.SetActive(equippedBottom);
        }
    }
}