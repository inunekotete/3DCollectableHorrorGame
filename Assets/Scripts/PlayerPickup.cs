using UnityEngine;
using UnityEngine.UI;

public class PlayerPickup : MonoBehaviour
{
    public Transform holdPoint;

    private PickUpObject heldObject;

    void Update()
    {
        if (heldObject != null)
        {
            heldObject.transform.position =
                holdPoint.position;
        }
    }

    public void Pickup(PickUpObject obj) //オブジェクトを持ち上げる
    {
        if (heldObject != null)
            return;

        heldObject = obj;
    }

    public void Drop() // オブジェクトを落とす
    {
        heldObject = null;
    }
    public bool IsHolding() // オブジェクトを持ってるか
    {
        return heldObject != null;
    }
}