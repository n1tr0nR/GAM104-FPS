using UnityEngine;
using UnityEngine.AI;
using Weapon.Interaction;
using Random = UnityEngine.Random;

namespace Enemies.Horror
{
    public class HorrorMover : MonoBehaviour, Shootable
    {
        public Transform target;
        public LayerMask targetMask;
        
        private Vector3 targetPosition;
        private NavMeshAgent agent;

        public float timeTillNextPoint;
        public float timeTillForget;

        private float speed;

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>(); ;
        }

        private void Update()
        {
            var canSeeTarget = CanSeeTarget();

            var targetSpeed = timeTillForget > 0 ? 10 : 3;
            speed = Mathf.Lerp(speed, targetSpeed, Time.deltaTime * 5);
            
            var velocity = agent.velocity;
            var rotationVelocity = new Vector3(velocity.x, 0, velocity.z);
            if (rotationVelocity.magnitude > 1.0F)
            {
                var look = Quaternion.LookRotation(rotationVelocity, Vector3.up);
                var euler = look.eulerAngles;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(euler.x, euler.y - 90, euler.z), Time.deltaTime * 10);
            }
            
            agent.SetDestination(targetPosition);
            agent.speed = speed;
            
            if (timeTillNextPoint <= 0)
            {
                if (timeTillForget <= 0)
                {
                    targetPosition = GetRandomPoint(transform.position, 50f);
                    timeTillNextPoint = Random.Range(5f, 10f);
                }
            } 
            else
            {
                timeTillNextPoint -= Time.deltaTime;
            }

            if (timeTillForget > 0)
            {
                targetPosition = GetTargetPosition();
            }
            
            if (canSeeTarget)
            {
                targetPosition = GetTargetPosition();
                timeTillForget = 4;
            }
            else
            {
                timeTillForget -= Time.deltaTime;
            }
        }

        public bool CanSeeTarget()
        {
            var directionToTarget = (GetTargetPosition() - GetCenterPosition()).normalized;
            if (Physics.Raycast(GetCenterPosition(), directionToTarget, out var hit, targetMask)) // Target mask is the only thing
            {                                                                                              // "hittable", IE. The player and the walls.
                return hit.transform == target;                                                            // Just so the monster itself doesn't hit, itself.
            }

            return false;
        }
        
        private static Vector3 GetRandomPoint(Vector3 origin, float radius)
        {
            var randomDirection = Random.insideUnitSphere * radius;
            randomDirection += origin;
            randomDirection.y = 0;
            
            return NavMesh.SamplePosition(randomDirection, out var hit, radius, NavMesh.AllAreas) ? hit.position : origin;
        }

        private Vector3 GetCenterPosition()
        {
            return transform.position + new  Vector3(0, 1f, 0);
        }
        private Vector3 GetTargetPosition()
        {
            return target.position + new  Vector3(0, 1f, 0);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(targetPosition, 2f);
            
            
            var directionToTarget = (GetTargetPosition() - GetCenterPosition()).normalized;
            Gizmos.DrawRay(GetCenterPosition(), directionToTarget);
        }

        public void OnShot(Weapon.Weapon weapon, Transform player)
        {
            speed = 0;
        }
    }
}