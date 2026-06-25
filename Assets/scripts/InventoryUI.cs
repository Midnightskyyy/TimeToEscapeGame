using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;

    public void RefreshUI()
    {
        if (inventory != null)
        {
            inventory.RefreshUI();
        }
    }
}