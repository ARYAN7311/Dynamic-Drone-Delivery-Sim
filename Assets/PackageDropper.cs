using UnityEngine;

public class PackageDropper : MonoBehaviour
{
    public GameObject packagePrefab;
    public float dropHeight = 1f; 

    public void DropPackage(Vector3 deliveryPosition)
    {
        if (packagePrefab == null)
        {
            Debug.LogError("Package prefab not assigned!");
            return;
        }

        Vector3 dropPosition = new Vector3(
            deliveryPosition.x,
            deliveryPosition.y + dropHeight,
            deliveryPosition.z
        );

        Instantiate(packagePrefab, dropPosition, Quaternion.identity);

        Debug.Log($"Package dropped at {deliveryPosition}");
    }

    public void ForceDrop()
    {
        Debug.LogWarning("ForceDrop() called without position - using default");
        DropPackage(transform.position); 
    }
}
