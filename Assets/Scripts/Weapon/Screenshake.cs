using System;
using UnityEngine;

namespace Weapon
{
    /// <summary>
    /// Wobbles the camera and the canvas using Sin and Cos using a force
    /// </summary>
    public class Screenshake : MonoBehaviour
    {
        public Transform cameraPivot; /// The camera pivot
        public RectTransform canvasPivot; /// The canvas pivot
        
        private float screenshake; /// The force of the current screenshake
        private Vector3 originalPos; /// The original camera position

        private void Awake()
        {
            originalPos = cameraPivot.localRotation.eulerAngles;
        }

        private void Update()
        {
            screenshake = Mathf.Lerp(screenshake, 0, 4 * Time.deltaTime); //Lerp back to 0, making it so you can just add screenshake and itll smoothly return to 0
            var sin = Mathf.Sin((screenshake * 5) * Time.time) * screenshake;
            var cos = Mathf.Cos((screenshake * 5) * Time.time) * screenshake;
            
            cameraPivot.localRotation = Quaternion.Euler(originalPos + new Vector3(sin, cos, 0)); // Rotate both the camera and the canvas using this
            canvasPivot.localRotation = Quaternion.Euler(new Vector3(sin * 5, cos * 5, 0));       // Multiply the canvas one by 5, because canvases are less noticable
        }

        /// <summary>
        /// Called whenever screenshake is wanted to be added.
        /// </summary>
        /// <param name="f">The force of the screenshake</param>
        public void Shake(float f)
        { 
            screenshake += f * 10;
        }
    }
}