using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObject : MonoBehaviour
{

    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    private IKitchenObjectParents kitchenObjectParent;

    public KitchenObjectSO GetKitchenObjectSO() {
        return kitchenObjectSO;
    }

    public void SetKitchenObjectParent(IKitchenObjectParents  kitchenObjctParent) {
        if(this.kitchenObjectParent != null) {
            this.kitchenObjectParent.ClearKitchenObject();
        }

        this.kitchenObjectParent = kitchenObjctParent;

        if(kitchenObjctParent.HasKichenObject()) {
            Debug.LogError("!!!");
        }

        kitchenObjctParent.SetKitchenObject(this);

        transform.parent = kitchenObjctParent.GetKithenObjectFollowTransform();
        transform.localPosition = Vector3.zero;
    }
    public IKitchenObjectParents GetKitchenObjectParent(){
        return kitchenObjectParent;
    }

    public void DestorySelf() {
        kitchenObjectParent.ClearKitchenObject();

        Destroy(gameObject);
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject) {
        if(this is PlateKitchenObject) {
            plateKitchenObject = this as PlateKitchenObject;
            return true;
        }
        else {
            plateKitchenObject = null;
            return false;
        }
    }


    public static KitchenObject SpawnKitchenObject(KitchenObjectSO kitchenObjectSO,IKitchenObjectParents kitchenObjectParents) {
        Transform kitchenObjectTransform = Instantiate(kitchenObjectSO.preferb);
        
        KitchenObject kitchenObject = kitchenObjectTransform.GetComponent<KitchenObject>();
        
        kitchenObject .SetKitchenObjectParent(kitchenObjectParents);
        
        return kitchenObject;
    }

}
