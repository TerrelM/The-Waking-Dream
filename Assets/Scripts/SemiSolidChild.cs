using UnityEngine;

public class SemiSolidChild : MonoBehaviour
{
    private SemiSolid parent;
    public int semiSolidID;
    void OnEnable()
    {
        int layer = LayerMask.NameToLayer("SemiSolidChild");
        gameObject.layer = layer;

        parent = GetComponentInParent<SemiSolid>();
        semiSolidID = parent.semiSolidID;
    }
}
