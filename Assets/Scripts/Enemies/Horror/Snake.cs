using System;
using UnityEngine;
using UnityEngine.AI;
using Weapon;
using Weapon.Interaction;
using Random = UnityEngine.Random;

namespace Enemies.Horror
{
    /// <summary>
    /// Updates the AI for the evil snake
    /// </summary>
    public class Snake : MonoBehaviour, Shootable
    {
        public SnakeState state;
        public Transform head;
        public Transform jaw;
        public Transform player;
        
        public NavMeshAgent navMeshAgent;
        
        private float _openAmount;

        private int _health = 10;
        private float _hurtTime;
        
        private void Update()
        {
            _hurtTime -= Time.deltaTime;
            navMeshAgent.speed = _hurtTime > 0 ? 0.5F : 4.5F;
            
            UpdateHeadVisuals();
            
            navMeshAgent.SetDestination(player.position);
            
            var velocity = navMeshAgent.velocity;
            var rotationVelocity = new Vector3(velocity.x, 0, velocity.z);
            if (rotationVelocity.magnitude > 1.0F)
            {
                var look = Quaternion.LookRotation(rotationVelocity, Vector3.up);
                var euler = look.eulerAngles;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(euler.x, euler.y - 180, euler.z), Time.deltaTime * 10);
            }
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

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) //kill that guy
            {
                PlayerVariables.instance.deathScreenHandler.dead = true;
            }
        }

        private bool CanSeePlayer()
        {
            var centerPosition = transform.position += new Vector3(0, 1.375F, 0);
            return false;
        }

        public void OnShot(Weapon.Weapon weapon, Transform player)
        {
            _health--;
            if (_health <= 0)
            {
                _health = 10;
                _hurtTime = 5;
            }
        }
    }

    public enum SnakeState
    {
        Moving, // Generally moving around, not hunting
        Hunting, // After spotting the player and chasing
        Fleeing, // After being shot enough times by the player
    }
}