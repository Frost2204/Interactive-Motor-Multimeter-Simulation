using DefaultNamespace.Model;
using DG.Tweening;
using UnityEngine;

namespace DefaultNamespace
{
    public class Probe : MonoBehaviour
    {
        [SerializeField] private Transform alineTransform;
        [SerializeField] private BoxCollider tipCollider;
        [SerializeField] private float snapDuration = 0.25f;

        public ProbeType probeType;

        private bool isPicked;
        private bool isFrozen;
        private Wire connectedWire;
        private Rigidbody body;
        private bool kinematicBeforeFreeze;
        private Collider[] colliders;
        private bool[] triggerBeforeFreeze;
        private Sequence snapSequence;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            colliders = GetComponentsInChildren<Collider>();
            triggerBeforeFreeze = new bool[colliders.Length];
        }

        private void OnDestroy()
        {
            snapSequence?.Kill();
        }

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
            snapSequence?.Kill();

            if (connectedWire != null)
            {
                connectedWire.Disconnect(this);
                connectedWire = null;
            }

            Unfreeze();
            isPicked = true;
        }

        public void OnPickDrop()
        {
            isPicked = false;

            if (TryConnectToWire())
            {
                SnapToWire();
            }
        }

        private void SnapToWire()
        {
            Transform target = connectedWire.GetProbeTransform();

            Freeze();

            if (target == null)
            {
                return;
            }

            snapSequence?.Kill();
            snapSequence = DOTween.Sequence();
            snapSequence.Join(transform.DOMove(target.position, snapDuration).SetEase(Ease.OutSine));
            snapSequence.Join(transform.DORotateQuaternion(target.rotation, snapDuration).SetEase(Ease.OutSine));
        }

        public WireType GetConnectedWireType()
        {
            if (connectedWire == null)
            {
                return WireType.NULL;
            }

            return connectedWire.GetWireType();
        }

        private bool TryConnectToWire()
        {
            if (tipCollider == null)
            {
                return false;
            }

            Transform tip = tipCollider.transform;
            Vector3 center = tip.TransformPoint(tipCollider.center);
            Vector3 scale = tip.lossyScale;
            Vector3 halfExtents = Vector3.Scale(
                tipCollider.size,
                new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z))
            ) * 0.5f;

            Collider[] hits = Physics.OverlapBox(
                center,
                halfExtents,
                tip.rotation,
                Physics.AllLayers,
                QueryTriggerInteraction.Collide
            );

            foreach (Collider hit in hits)
            {
                Wire wire = hit.GetComponentInParent<Wire>();

                if (wire != null && wire.TryConnect(this))
                {
                    connectedWire = wire;
                    return true;
                }
            }

            return false;
        }

        private void Freeze()
        {
            if (isFrozen)
            {
                return;
            }

            isFrozen = true;

            if (body != null)
            {
                kinematicBeforeFreeze = body.isKinematic;
                body.isKinematic = true;
            }

            for (int i = 0; i < colliders.Length; i++)
            {
                triggerBeforeFreeze[i] = colliders[i].isTrigger;
                colliders[i].isTrigger = true;
            }
        }

        private void Unfreeze()
        {
            if (!isFrozen)
            {
                return;
            }

            isFrozen = false;

            if (body != null)
            {
                body.isKinematic = kinematicBeforeFreeze;
            }

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].isTrigger = triggerBeforeFreeze[i];
            }
        }
    }
}