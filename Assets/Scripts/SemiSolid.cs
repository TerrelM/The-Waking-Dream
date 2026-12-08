using UnityEngine;

public class SemiSolid : MonoBehaviour
{
    public int semiSolidID;
    void Awake()
    {
        int layer = LayerMask.NameToLayer("SemiSolid");
        gameObject.layer = layer;

        semiSolidID = Random.Range(1, 1000000000);
    }
}
