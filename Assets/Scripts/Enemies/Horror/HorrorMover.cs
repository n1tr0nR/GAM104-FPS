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

            var rot = Quaternion.LookRotation(targetPosition - transform.position);
            var euler = rot.eulerAngles;
            transform.rotation = Quaternion.Euler(euler.x, euler.y - 90, euler.z);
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