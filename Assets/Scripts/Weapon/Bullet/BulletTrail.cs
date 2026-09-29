using System;
using UnityEngine;

namespace Weapon.Bullet
{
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
            aliveTime = Mathf.Lerp(aliveTime, 0.0F, 5 * Time.deltaTime);
            _lineRenderer.SetPosition(0, startPosition);
            _lineRenderer.SetPosition(1, endPosition);
            
            _lineRenderer.SetColors(Color.yellow, Color.red);
            _lineRenderer.widthMultiplier = aliveTime * 0.1F;
            if (aliveTime <= 0.01F)
            {
                Destroy(gameObject);
            }
        }
    }
}