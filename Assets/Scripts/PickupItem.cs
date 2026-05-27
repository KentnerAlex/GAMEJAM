using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public string itemName;

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                TrayInventory inv =
                    other.GetComponent<TrayInventory>();

                inv.AddItem(itemName);

                Destroy(gameObject);
            }
        }
    }
}