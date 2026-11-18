using UnityEngine;

namespace Enemies.Horror
{
    /// <summary>
    /// Updates the AI for the evil snake
    /// </summary>
    public class Snake : MonoBehaviour
    {
        public SnakeState state;
        public Transform head;
        public Transform jaw;
        public Transform player;
        
        private float _openAmount;
        
        private void Update()
        {
            UpdateHeadVisuals();
        }


        private void UpdateHeadVisuals()
        {
            var sin = Mathf.Sin(Time.time) * 5 + 5; 
            
            _openAmount = state == SnakeState.Hunting ? Mathf.Lerp(_openAmount, 1, 0.5f * Time.deltaTime) : Mathf.Lerp(_openAmount, 0, 15f * Time.deltaTime);
            
            var targetEulerJaw = new Vector3(-sin - (10 * _openAmount), Random.Range(-10, 10) * _openAmount, Random.Range(-10, 10) * _openAmount + 45);
            var targetEulerHead = new Vector3(sin + (35 * _openAmount) + 47.5F, Random.Range(-10, 10) * _openAmount, Random.Range(-10, 10) * _openAmount);
            
            jaw.transform.localRotation = Quaternion.Lerp(jaw.transform.localRotation, Quaternion.Euler(targetEulerJaw), 15 * Time.deltaTime);
            head.transform.localRotation = Quaternion.Lerp(head.transform.localRotation, Quaternion.Euler(targetEulerHead), 15 * Time.deltaTime);
        }

        private bool CanSeePlayer()
        {
            var centerPosition = transform.position += new Vector3(0, 1.375F, 0);
            return false;
        }
    }

    public enum SnakeState
    {
        Moving, // Generally moving around, not hunting
        Hunting, // After spotting the player and chasing
        Fleeing, // After being shot enough times by the player
    }
}