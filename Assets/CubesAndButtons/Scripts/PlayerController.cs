using UnityEngine;

namespace CubesAndButtons
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 7f;
        public float pushForce = 9f;
        public Vector3 spawnPoint;
        public HudController hud;

        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            var input = new Vector3(horizontal, 0f, vertical).normalized;

            Vector3 velocity = input * moveSpeed;
            body.linearVelocity = new Vector3(velocity.x, body.linearVelocity.y, velocity.z);

            if (input.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(input, Vector3.up);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetPlayer();
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            if (!collision.collider.TryGetComponent(out PushableCube cube))
            {
                return;
            }

            Vector3 pushDirection = collision.transform.position - transform.position;
            pushDirection.y = 0f;
            cube.Push(pushDirection.normalized * pushForce);
        }

        private void ResetPlayer()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.position = spawnPoint;
            hud.ShowHint("Player reset. Push both cubes onto the green buttons.");
        }
    }
}
