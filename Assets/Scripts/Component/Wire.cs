using DefaultNamespace;
using DefaultNamespace.Model;
using UnityEngine;

public class Wire : MonoBehaviour
{
    [SerializeField] private WireType wireType;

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
}