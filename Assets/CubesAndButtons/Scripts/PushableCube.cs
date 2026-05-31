using UnityEngine;

namespace CubesAndButtons
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PushableCube : MonoBehaviour
    {
        private Rigidbody body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Push(Vector3 force)
        {
            body.AddForce(force, ForceMode.Force);
        }
    }
}
