using System.Collections;

using UnityEngine;
using UnityEngine.AI;

namespace Enemy {
    public class PlayerDetection : MonoBehaviour {
        [Header("Parameters")]
        [SerializeField] [Range(0.1F, 100F)] private float detectionRadius;
        [SerializeField] LayerMask playerLayerMask;
        [SerializeField] LayerMask obstacleLayerMask;

        private Vector3 _lastPlayerPosition;
        private bool _isChasing;

        public Vector3 LastPlayerPosition => _lastPlayerPosition;

        public bool IsChasing {
            get => _isChasing;
            private set => _isChasing = value;
        }

        private void Start() {
            StartCoroutine(DetectPlayer());
        }

        private IEnumerator DetectPlayer() {
            while (true) {
                yield return new WaitForSeconds(0.1F);
                Collider[] colliders = new Collider[16];
                int collidersAmount =
                    Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, colliders, playerLayerMask);
                if (IsChasing && Vector3.Distance(transform.position, _lastPlayerPosition) < 1.0F) {
                    _isChasing = false;
                }
                if (collidersAmount > 0) {
                    float distanceToPlayer = Vector3.Distance(transform.position, colliders[0].transform.position);
                    Vector3 direction = colliders[0].transform.position - transform.position;
                    if (Physics.Raycast(transform.position, direction, distanceToPlayer, obstacleLayerMask)) {
                        _isChasing = true;
                        _lastPlayerPosition = colliders[0].transform.position;
                    }
                }
                if (Vector3.Distance(_lastPlayerPosition, transform.position) < 1.0F) {
                    _isChasing = false;
                }
            }
        }
    }
}