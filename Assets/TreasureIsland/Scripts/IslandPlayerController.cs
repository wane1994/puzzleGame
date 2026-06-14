using UnityEngine;

namespace TreasureIslandEscape
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class IslandPlayerController : MonoBehaviour
    {
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public Vector3 spawnPoint;
        public TreasureHud hud;
        public TreasureGameManager manager;

        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (manager != null && manager.GameOver)
            {
                body.linearVelocity = Vector3.zero;
                return;
            }

            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector3 input = new Vector3(horizontal, 0f, vertical).normalized;

            float hungerFactor = manager != null ? manager.HungerSpeedFactor : 1f;
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            Vector3 velocity = input * speed * hungerFactor;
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

        public void ResetPlayer()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.position = spawnPoint;
            hud.ShowHint("Player reset.");
        }
    }
}
