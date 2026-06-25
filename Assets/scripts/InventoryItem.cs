//using UnityEngine;

//public class InventoryItem : MonoBehaviour
//{
//    public string itemID;
//    public Sprite inventoryIcon; // что показывать в €чейке
//    public GameObject activeState;   // состо€ние "после взаимодействи€"
//    public GameObject inactiveState; // состо€ние "до"
//    public bool isPickupOnly = false; // подбираетс€ и пропадает
//    public bool requiresItemUse = false; // нужен предмет из инвентар€
//    public string requiredItemID;

//    public void OnClick()
//    {
//        if (GameManager.Instance.isPaused) return;

//        Inventory inv = FindObjectOfType<Inventory>();

//        if (requiresItemUse)
//        {
//            if (inv.selectedItem != null && inv.selectedItem == requiredItemID)
//            {
//                // верное взаимодействие
//                SwitchState();
//                inv.UseSelectedItem(); // сн€ть выделение
//                GameManager.Instance.SaveGame();
//            }
//            else
//            {
//                // неверное действие
//                AudioManager.Instance.PlayWrong();
//            }
//        }
//        else if (isPickupOnly)
//        {
//            inv.AddItem(itemID, inventoryIcon);
//            Destroy(gameObject);
//            GameManager.Instance.SaveGame();
//        }
//        else
//        {
//            // просто переключение состо€ни€
//            SwitchState();
//            GameManager.Instance.SaveGame();
//        }
//    }

//    void SwitchState()
//    {
//        activeState.SetActive(true);
//        inactiveState.SetActive(false);
//    }
//}