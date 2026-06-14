using UnityEngine;

namespace TreasureIslandEscape
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class MonsterController : MonoBehaviour
    {
        public Transform player;
        public TreasureGameManager manager;
        public float patrolRadius = 4f;
        public float patrolSpeed = 1.4f;
        public float chaseSpeed = 2.8f;
        public float visionDistance = 5f;

        private Rigidbody body;
        private Vector3 startPosition;
        private Vector3 patrolTarget;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            startPosition = transform.position;
            PickPatrolTarget();
        }

        private void FixedUpdate()
        {
            if (manager.GameOver || player == null)
            {
                body.linearVelocity = Vector3.zero;
                return;
            }

            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            bool shouldChase = distanceToPlayer < visionDistance || manager.EscapeStarted;
            Vector3 target = shouldChase ? player.position : patrolTarget;
            float speed = shouldChase ? chaseSpeed : patrolSpeed;

            Vector3 direction = target - transform.position;
            direction.y = 0f;

            if (!shouldChase && direction.magnitude < 0.7f)
            {
                PickPatrolTarget();
            }

            Vector3 velocity = direction.normalized * speed;
            body.linearVelocity = new Vector3(velocity.x, body.linearVelocity.y, velocity.z);

            if (direction.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.GetComponent<IslandPlayerController>() != null)
            {
                manager.TouchMonster();
            }
        }

        private void PickPatrolTarget()
        {
            Vector2 random = Random.insideUnitCircle * patrolRadius;
            patrolTarget = startPosition + new Vector3(random.x, 0f, random.y);
        }
    }
}
