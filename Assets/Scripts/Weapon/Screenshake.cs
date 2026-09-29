using System;
using UnityEngine;
using Random = UnityEngine.Random;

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
            cameraPivot.localRotation = Quaternion.Euler(originalPos +
                                                         (new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), Random.Range(-10, 10)) *
                                                          screenshake));
            canvasPivot.localRotation = Quaternion.Euler(new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), Random.Range(-10, 10)) * screenshake);
        }

        public void Shake(float f)
        {
            screenshake += f;
        }
    }
}