using System;
using UnityEngine;

namespace Enemies
{
    public class DroneAnimator : MonoBehaviour
    {
        public Transform fan;
        public float fanSpeed = 10;
        public float rotateSpeed = 1;
        public float rotateAmount = 5;
        
        private float fanRotation;

        private void Update()
        {
            fanRotation += Time.time * fanSpeed;
            fan.localRotation = Quaternion.Euler(0, fanRotation, 0);
            
            var sin =  Mathf.Sin(Time.time * rotateSpeed) * rotateAmount;
            var cos =  Mathf.Cos(Time.time * rotateSpeed) * rotateAmount;
            transform.rotation = Quaternion.Euler(sin, 0, cos);
        }
    }
}
