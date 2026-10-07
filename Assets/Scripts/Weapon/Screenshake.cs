using System;
using UnityEngine;

namespace Weapon
{
    public class Screenshake : MonoBehaviour
    {
        public Transform cameraPivot;
        public RectTransform canvasPivot;
        
        private float screenshake;
        private Vector3 originalPos;

        private void Awake()
        {
            originalPos = cameraPivot.localRotation.eulerAngles;
        }

        private void Update()
        {
            screenshake = Mathf.Lerp(screenshake, 0, 4 * Time.deltaTime);
            var sin = Mathf.Sin((screenshake * 5) * Time.time) * screenshake;
            var cos = Mathf.Cos((screenshake * 5) * Time.time) * screenshake;
            
            cameraPivot.localRotation = Quaternion.Euler(originalPos + new Vector3(sin, cos, 0));
            canvasPivot.localRotation = Quaternion.Euler(new Vector3(sin, cos, 0));
        }

        public void Shake(float f)
        { 
            screenshake += f * 10;
        }
    }
}