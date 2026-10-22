using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Enemies.Horror
{
    public class HorrorMover : MonoBehaviour
    {
        public Transform target;
        
        private Vector3 targetPosition;
        private NavMeshAgent agent;

        public float timeTillNextPoint;

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>(); ;
        }

        private void Update()
        {
            var velocity = agent.velocity;
            var rotationVelocity = new Vector3(velocity.x, 0, velocity.z);
            if (rotationVelocity.magnitude > 1.0F)
            {
                var look = Quaternion.LookRotation(rotationVelocity, Vector3.up);
                var euler = look.eulerAngles;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(euler.x, euler.y - 90, euler.z), Time.deltaTime * 10);
            }
            
            agent.SetDestination(targetPosition);
            
            if (timeTillNextPoint <= 0)
            { 
                targetPosition = GetRandomPoint(transform.position, 50f);
                timeTillNextPoint = Random.Range(5f, 10f);
            } 
            else
            {
                timeTillNextPoint -= Time.deltaTime;
            }
        }
        
        private static Vector3 GetRandomPoint(Vector3 origin, float radius)
        {
            var randomDirection = Random.insideUnitSphere * radius;
            randomDirection += origin;
            randomDirection.y = 0;
            
            return NavMesh.SamplePosition(randomDirection, out var hit, radius, NavMesh.AllAreas) ? hit.position : origin;
        }
    }
}