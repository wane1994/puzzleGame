using UnityEngine;

namespace CheckpointRacer
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class RaceCarController : MonoBehaviour
    {
        public float acceleration = 18f;
        public float reverseAcceleration = 16f;
        public float turnSpeed = 110f;
        public float maxSpeed = 16f;
        public float maxReverseSpeed = 8f;
        public Vector3 spawnPoint;
        public Quaternion spawnRotation;
        public RaceHud hud;

        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetCar();
            }
        }

        private void FixedUpdate()
        {
            float throttle = Input.GetAxisRaw("Vertical");
            float steering = Input.GetAxisRaw("Horizontal");

            Vector3 flatVelocity = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
            float signedSpeed = Vector3.Dot(flatVelocity, transform.forward);
            float enginePower = throttle >= 0f ? acceleration : reverseAcceleration;
            body.AddForce(transform.forward * throttle * enginePower, ForceMode.Acceleration);

            flatVelocity = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
            signedSpeed = Vector3.Dot(flatVelocity, transform.forward);
            float speedLimit = signedSpeed >= 0f ? maxSpeed : maxReverseSpeed;

            if (flatVelocity.magnitude > speedLimit)
            {
                Vector3 limitedVelocity = flatVelocity.normalized * speedLimit;
                body.linearVelocity = new Vector3(limitedVelocity.x, body.linearVelocity.y, limitedVelocity.z);
            }

            if (flatVelocity.sqrMagnitude > 0.08f)
            {
                float direction = signedSpeed >= 0f ? 1f : -1f;
                float turnAmount = steering * direction * turnSpeed * Time.fixedDeltaTime;
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, turnAmount, 0f));
            }

            hud.SetSpeed(flatVelocity.magnitude);
        }

        public void Boost(float force)
        {
            body.AddForce(transform.forward * force, ForceMode.VelocityChange);
        }

        public void ResetCar()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            transform.SetPositionAndRotation(spawnPoint, spawnRotation);
            hud.ShowHint("Car reset. Drive through checkpoints in order.");
        }
    }
}
