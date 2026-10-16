using System;
using UnityEngine;

namespace Weapon.Bullet
{
    /// <summary>
    /// Visual effect for the bullets.
    /// Control where it stars, where it ends and the time its alive.
    /// </summary>
    public class BulletTrail : MonoBehaviour
    {
        private LineRenderer _lineRenderer;
        
        public Vector3 startPosition;
        public Vector3 endPosition;

        public float aliveTime = 1.0F;

        private void Start()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }

        [Obsolete("Obsolete")]
        private void Update()
        {
            aliveTime = Mathf.Lerp(aliveTime, 0.0F, 10 * Time.deltaTime);
            //Set the positions
            _lineRenderer.SetPosition(0, startPosition);
            _lineRenderer.SetPosition(1, endPosition);
            
            _lineRenderer.SetColors(Color.yellow, Color.red); //Set the colors at the start and the end of the trail
            _lineRenderer.widthMultiplier = aliveTime * 0.1F; //Multiply the width by the alive time, shrinking it over time
            if (aliveTime <= 0.01F)
            {
                Destroy(gameObject);
            }
        }
    }
}