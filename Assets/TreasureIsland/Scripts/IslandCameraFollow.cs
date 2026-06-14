using UnityEngine;

namespace TreasureIslandEscape
{
    public sealed class IslandCameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 10f, -9f);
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
            transform.LookAt(target.position + Vector3.up * 0.8f);
        }
    }
}
