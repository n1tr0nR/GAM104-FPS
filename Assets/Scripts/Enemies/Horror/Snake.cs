using Data;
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
        [Tooltip("Only the player and the walls should be searchable")]
        public LayerMask searchLayer;
        
        public NavMeshAgent navMeshAgent;
        public AudioChunk spottedChunk;
        public AudioChunk hurtChunk;
        public AudioChunk spawnChunk;
        public AudioChunk fleeChunk;
        
        private float _openAmount;

        private int _health = 8;
        private float _hurtTime;

        private float _visibleTime;

        private Vector3 target;
        
        
        private void Start()
        {
            target = GetRandomPoint(transform.position, 20);
            navMeshAgent.SetDestination(target);
        }

        private void Update()
        {
            var canSee = CanSeePlayer();

            _hurtTime -= Time.deltaTime;
            navMeshAgent.speed = _hurtTime > 0 ? 10.0F : canSee ? 6.0F : 4.5F;

            if (_hurtTime > 0)
            {
                state = SnakeState.Fleeing;

                if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance + 0.5F)
                    target = GetRandomPoint(transform.position, 30);
            }
            else if (canSee)
            {
                state = SnakeState.Hunting;
                target = player.position;
                _visibleTime = 5;
            }
            else
            {
                state = SnakeState.Moving;

                if (_visibleTime > 0)
                    _visibleTime -= Time.deltaTime;

                if (_visibleTime <= 0 && navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance + 0.5F)
                    target = GetRandomPoint(transform.position, 20);
            }

            navMeshAgent.SetDestination(target);

            UpdateHeadVisuals();

            var velocity = navMeshAgent.velocity;
            var rotationVelocity = new Vector3(velocity.x, 0, velocity.z);

            if (rotationVelocity.magnitude > 1.0F)
            {
                var look = Quaternion.LookRotation(rotationVelocity, Vector3.up);
                var euler = look.eulerAngles;

                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(euler.x, euler.y - 180, 0), Time.deltaTime * 10);
            }

            if (!(_visibleTime <= 0) || !canSee) return;
            
            spottedChunk.Play(player.position);
            _visibleTime = 5;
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
            var centerPosition = transform.position + new Vector3(0, 1.375F, 0);
            var playerPosition = player.position + new Vector3(0, 1.0F, 0);

            return Physics.Raycast(centerPosition, playerPosition - centerPosition, out var hit, 100, searchLayer) && hit.collider.CompareTag("Player");
        }
        
        private static Vector3 GetRandomPoint(Vector3 origin, float radius)
        {
            var randomDirection = Random.insideUnitSphere * radius;
            randomDirection += origin;
            randomDirection.y = 0;
            
            return NavMesh.SamplePosition(randomDirection, out var hit, radius, NavMesh.AllAreas) ? hit.position : origin;
        }

        public void OnShot(Weapon.Weapon weapon, Transform player)
        {
            hurtChunk.Play(transform.position, 5);
            _health--;
            if (_health > 0) return;
            
            _health = 8;
            fleeChunk.Play(transform.position, 5);
            _hurtTime = 5;
        }
    }

    public enum SnakeState
    {
        Moving, // Generally moving around, not hunting
        Hunting, // After spotting the player and chasing
        Fleeing, // After being shot enough times by the player
    }
}