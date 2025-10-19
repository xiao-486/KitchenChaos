using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKitchenObjectParents
{
    Transform GetKithenObjectFollowTransform();

    public void SetKitchenObject(KitchenObject kitchenObject);

    public KitchenObject GetKitchenObject();

    public void ClearKitchenObject();

    public bool HasKichenObject();

}
