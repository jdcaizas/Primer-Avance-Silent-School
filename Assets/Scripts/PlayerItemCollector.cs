using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventoryController;

    void Start()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Debug.Log("Recogido");

            bool itemAdded = inventoryController.AddItem(collision.gameObject);

            if (!itemAdded)
            {
                Debug.Log("No hay espacio en inventario");
            }
        }
    }
}
