using DefaultNamespace;
using DefaultNamespace.Model;
using UnityEngine;

public class Wire : MonoBehaviour
{
    [SerializeField] private WireType wireType;
    [SerializeField] private Transform probePositionTransform;
    private Probe connectedProbe;

    public bool TryConnect(Probe probe)
    {
        if (connectedProbe != null && connectedProbe != probe)
        {
            return false;
        }

        connectedProbe = probe;
        return true;
    }

    public void Disconnect(Probe probe)
    {
        if (connectedProbe == probe)
        {
            connectedProbe = null;
        }
    }

    public WireType GetWireType()
    {
        return wireType;
    }

    public Transform GetProbeTransform()
    {
        return probePositionTransform;
    }
}