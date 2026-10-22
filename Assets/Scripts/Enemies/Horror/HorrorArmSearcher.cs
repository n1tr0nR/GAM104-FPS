using System;
using Data;
using UnityEngine;
using Weapon;
using Random = UnityEngine.Random;

namespace Enemies.Horror
{
    /// <summary>
    /// Works with Unity's animation package
    /// to move the Inverse Kinematics target to a point
    /// smoothly, as the entity moves.
    ///
    /// TODO: Maybe make it less resource intensive? If too many hands are trying to search at the same time it could TANK performance
    /// </summary>
    public class HorrorArmSearcher : MonoBehaviour
    {
        [SerializeField] private Transform root; ///The upper arm root that doesn't move
        [SerializeField] private Transform target; ///The IK target for this arm
        [SerializeField] private Transform handTransform; ///The actual hand of the arm, not the Pivot point but the model object

        [SerializeField] private float reach = 4;
        [SerializeField] private float minReach = 1;
        [SerializeField] private float speed = 6;
        [SerializeField] private float height = 1.5f;
        [SerializeField] private LayerMask surface;
        [SerializeField] private int count = 16;
        [SerializeField] private float angle = 70;
        
        [SerializeField] private AudioChunk anticipateStep;
        [SerializeField] private AudioChunk step;

        private Vector3 startPos;
        private Vector3 dest;
        private float moveTime;
        private float moveDur;
        private bool moving;
        private bool hasTarget;
        private Vector3 lastRootPosition;

        private void Start()
        {
            if (root is null || target is null) return;

            lastRootPosition = root.position;
            hasTarget = true;
        }

        private void Update()
        {
            if (root is null || target is null) return;

            var rootDelta = root.position - lastRootPosition; // The difference between this position and the last position
            if (!moving && rootDelta != Vector3.zero) target.position -= rootDelta; // Make sure the target DOES NOT move with the parent
            lastRootPosition = root.position; // Reset the position, so the loop can happen again

            if (moving)
            {
                // Up the time it is moving
                //
                // When adding Time.deltaTime every frame, it ticks up
                // the variable by seconds. Which means, after 1 second moveTime would
                // be 1, after 5 seconds it would be 5, and so on.
                moveTime += Time.deltaTime;

                var t = Mathf.Clamp01(moveTime / moveDur);
                var smoothT = Mathf.SmoothStep(0f, 1f, t);

                var pos = Vector3.Lerp(startPos, dest, smoothT); //Move from the start position to the target using a smooth variable of moveTime
                pos += root.up * (Mathf.Sin(smoothT * Mathf.PI) * height); //Raise it up by the root to give it a "stepping" motion
                target.position = pos;

                if (!(t >= 1f)) return;
                
                target.position = dest;
                moving = false;
                if (Random.value <= 0.2f)
                {
                    PlayerVariables.instance.screenshake.Shake(0.01F);
                    step.Play(transform.position, 4);
                }
                return;
            }

            var distance = Vector3.Distance(root.position, target.position);
            if (hasTarget && distance <= reach) return; //Don't change the target position if the root hasn't moved far enough

            var origin = root.position;
            var found = false;
            var best = default(RaycastHit);
            var bestScore = float.MaxValue;

            for (var i = 0; i < count; i++)
            {
                //Horizontal raycast angle, using the i variable to change the angle
                var horizontal = count <= 1 ? 0f : Mathf.Lerp(-angle, angle, (float)i / (count - 1));
                
                for (var j = 0; j < count; j++)
                {
                    //Vertical raycast angle, using the i variable to change the angle
                    var vertical = count <= 1 ? 0f : Mathf.Lerp(-angle * 0.5f, angle * 0.5f, (float)j / (count - 1));

                    var direction = Quaternion.AngleAxis(horizontal, root.up) * root.forward;
                    var right = Vector3.Cross(root.up, direction).normalized;
                    direction = Quaternion.AngleAxis(vertical, right) * direction;
                    direction.Normalize();
                    
                    // Raycast out, and if it doesn't hit a surface then continue to the next ray attempt.
                    if (!Physics.Raycast(origin, direction, out var hit, reach, surface, QueryTriggerInteraction.Ignore)) continue;

                    // Comparing how far it is, and if it's too close then once again continue to the next ray
                    var hitDistance = Vector3.Distance(origin, hit.point);
                    if (hitDistance < minReach) continue;

                    // Make's sure the object is actually in front of the root
                    var forwardAmount = Vector3.Dot(root.forward, direction);
                    if (forwardAmount < 0f) continue;

                    var distanceScore = hitDistance / reach;
                    var directionScore = 1f - forwardAmount;
                    var score = distanceScore + directionScore * 2f; // Compares all hits with the others to make sure the 
                                                                          // raycast is the BEST one it could've picked

                    if (!(score < bestScore)) continue;
                    
                    bestScore = score;
                    best = hit;
                        
                    // Move the hand to look like a hand and only a hand because i want a hand pleaseeeeee
                    // https://discussions.unity.com/t/setting-rotation-from-hit-normal/495163/2
                    // Transform the handTransform to point 'away' from the surface it's on, making
                    // it look more like a hand grabbing a surface than just a static object.
                    var lookAt = Vector3.Cross(-best.normal, transform.right);
                    lookAt = lookAt.y < 0 ? -lookAt : lookAt;
                    handTransform.rotation = Quaternion.LookRotation(best.point + lookAt, best.normal);
                        
                    found = true;
                    if (Random.value <= 0.05f)
                    {
                        anticipateStep.Play(transform.position);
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

            if (!hasTarget) return;
            
            // Simply makes it so if there is no target, it moves to the center of the object, and 
            // makes it so it shouldn't move at all
            startPos = target.position;
            dest = root.position;
            moveTime = 0f;
            var distanceToRoot = Vector3.Distance(startPos, dest);
            moveDur = Mathf.Max(distanceToRoot / speed, 0.05f);
            hasTarget = false;
            moving = true;
        }
    }
}