using DefaultNamespace.Model;
using UnityEngine;

namespace DefaultNamespace
{
    public class Probe : MonoBehaviour
    {
        [SerializeField] private ProbeType probeType;
        [SerializeField] private Transform alineTransform;
        [SerializeField] private BoxCollider tipCollider;

        private bool isPicked;

        private void Update()
        {
            if (!isPicked)
            {
                return;
            }

            transform.rotation = alineTransform.rotation;
        }

        public void OnPickUp()
        {
            isPicked = true;
        }

        public void OnPickDrop()
        {
            isPicked = false;
        }
    }
}