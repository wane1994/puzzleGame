using UnityEngine;

namespace CubesAndButtons
{
    public sealed class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 9f, -8f);
        public float smoothTime = 0.12f;

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 wantedPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, wantedPosition, ref velocity, smoothTime);
            transform.LookAt(target.position + Vector3.up * 0.5f);
        }
    }
}
