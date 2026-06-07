using UnityEngine;

namespace CheckpointRacer
{
    public sealed class RaceCameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 7f, -9f);
        public float followSpeed = 8f;
        public float lookHeight = 1.2f;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 wantedPosition = target.TransformPoint(offset);
            transform.position = Vector3.Lerp(transform.position, wantedPosition, followSpeed * Time.deltaTime);
            transform.LookAt(target.position + Vector3.up * lookHeight);
        }
    }
}
