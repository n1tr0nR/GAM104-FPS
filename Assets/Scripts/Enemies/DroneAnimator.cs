using System;
using UnityEngine;

namespace Enemies
{
    public class DroneAnimator : MonoBehaviour
    {
        public Transform fan; /// Transformed fan object
        public float fanSpeed = 10; /// How fast the fan moves
        public float rotateSpeed = 1; /// How fast the entire object wobbles
        public float rotateAmount = 5; /// How much the entire object wobbles
        
        private float fanRotation;

        private void Update()
        {
            fanRotation += Time.time * fanSpeed;
            fan.localRotation = Quaternion.Euler(0, fanRotation, 0); //Apply the rotation to the fan
            
            var sin =  Mathf.Sin(Time.time * rotateSpeed) * rotateAmount;
            var cos =  Mathf.Cos(Time.time * rotateSpeed) * rotateAmount;
            transform.rotation = Quaternion.Euler(sin, 0, cos); //Apply the rotation to the object
        }
    }
}
