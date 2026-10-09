using System;
using UnityEngine;

namespace Enemies.Horror
{
    public class HorrorArmSearcher : MonoBehaviour
    {
        public Transform root;
        public Transform target;
        public Transform handTransform;

        public float reach = 4;
        public float minReach = 1;
        public float speed = 6;
        public float height = 1.5f;
        public LayerMask surface;
        public int count = 16;
        public float angle = 70;

        private Vector3 startPos;
        private Vector3 dest;
        private float moveTime;
        private float moveDur;
        private bool moving;
        private bool hasTarget;
        private Vector3 lastRootPosition;

        private void Start()
        {
            if (root == null || target == null)
                return;

            lastRootPosition = root.position;
            hasTarget = true;
        }

        private void Update()
        {
            if (root == null || target == null)
                return;

            var rootDelta = root.position - lastRootPosition;

            if (!moving && rootDelta != Vector3.zero)
                target.position -= rootDelta;

            lastRootPosition = root.position;

            if (moving)
            {
                moveTime += Time.deltaTime;

                var t = Mathf.Clamp01(moveTime / moveDur);
                var smoothT = Mathf.SmoothStep(0f, 1f, t);

                var pos = Vector3.Lerp(startPos, dest, smoothT);
                pos += root.up * (Mathf.Sin(smoothT * Mathf.PI) * height);

                target.position = pos;

                if (t >= 1f)
                {
                    target.position = dest;
                    moving = false;
                }

                return;
            }

            var distance = Vector3.Distance(root.position, target.position);

            if (hasTarget && distance <= reach)
                return;

            var origin = root.position;
            var found = false;
            var best = default(RaycastHit);
            var bestScore = float.MaxValue;

            for (var i = 0; i < count; i++)
            {
                var horizontal = count <= 1 ? 0f : Mathf.Lerp(-angle, angle, (float)i / (count - 1));

                for (var j = 0; j < count; j++)
                {
                    var vertical = count <= 1 ? 0f : Mathf.Lerp(-angle * 0.5f, angle * 0.5f, (float)j / (count - 1));

                    var direction = Quaternion.AngleAxis(horizontal, root.up) * root.forward;
                    var right = Vector3.Cross(root.up, direction).normalized;

                    direction = Quaternion.AngleAxis(vertical, right) * direction;
                    direction.Normalize();

                    Debug.DrawRay(origin, direction * reach, Color.red);

                    if (!Physics.Raycast(origin, direction, out var hit, reach, surface, QueryTriggerInteraction.Ignore))
                        continue;

                    var hitDistance = Vector3.Distance(origin, hit.point);

                    if (hitDistance < minReach)
                        continue;

                    var forwardAmount = Vector3.Dot(root.forward, direction);

                    if (forwardAmount < 0f)
                        continue;

                    var distanceScore = hitDistance / reach;
                    var directionScore = 1f - forwardAmount;
                    var score = distanceScore + directionScore * 2f;

                    if (score < bestScore)
                    {
                        bestScore = score;
                        best = hit;
                        
                        //Move the hand  to look like a hand and only a hand because i want a hand pleaseeeeee
                        //https://discussions.unity.com/t/setting-rotation-from-hit-normal/495163/2
                        var lookAt = Vector3.Cross(-best.normal, transform.right);
                        lookAt = lookAt.y < 0 ? -lookAt : lookAt;
                        handTransform.rotation = Quaternion.LookRotation(best.point + lookAt, best.normal);
                        
                        found = true;
                    }
                }
            }

            if (found)
            {
                startPos = target.position;
                dest = best.point + best.normal * 0.05f;

                moveTime = 0f;

                var distanceToTarget = Vector3.Distance(startPos, dest);
                moveDur = Mathf.Max(distanceToTarget / speed, 0.05f);

                hasTarget = true;
                moving = true;

                return;
            }

            if (hasTarget)
            {
                startPos = target.position;
                dest = root.position;

                moveTime = 0f;
                
                var distanceToRoot = Vector3.Distance(startPos, dest);
                moveDur = Mathf.Max(distanceToRoot / speed, 0.05f);

                hasTarget = false;
                moving = true;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (root == null)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(root.position, reach);

            Gizmos.color = Color.cyan;

            for (var i = 0; i < count; i++)
            {
                var horizontal = count <= 1 ? 0f : Mathf.Lerp(-angle, angle, (float)i / (count - 1));

                for (var j = 0; j < count; j++)
                {
                    var vertical = count <= 1 ? 0f : Mathf.Lerp(-angle * 0.5f, angle * 0.5f, (float)j / (count - 1));

                    var direction = Quaternion.AngleAxis(horizontal, root.up) * root.forward;
                    var right = Vector3.Cross(root.up, direction).normalized;

                    direction = Quaternion.AngleAxis(vertical, right) * direction;
                    direction.Normalize();

                    Gizmos.DrawRay(root.position, direction * reach);
                }
            }
        }
    }
}