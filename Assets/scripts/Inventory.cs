using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public List<string> items = new List<string>();
    public List<Image> slots;
    public List<Image> itemIcons;
    public string selectedItem = null;
    public int selectedSlot = -1;

    private Dictionary<string, Sprite> itemSprites = new Dictionary<string, Sprite>();

    void Start()
    {
        // Настраиваем кнопки на слотах
        for (int i = 0; i < slots.Count; i++)
        {
            int capturedIndex = i;
            Button btn = slots[i].GetComponent<Button>();
            if (btn == null)
                btn = slots[i].gameObject.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnSlotClick(capturedIndex));
        }

        RefreshUI();
    }

    // ✅ НОВЫЙ МЕТОД: полная очистка инвентаря (для новой игры)
    public void ClearInventory()
    {
        items.Clear();
        itemSprites.Clear();
        selectedItem = null;
        selectedSlot = -1;

        // Снимаем выделение
        foreach (Image slot in slots)
        {
            slot.color = Color.white;
        }

        RefreshUI();
        Debug.Log("Inventory cleared!");
    }

    public void AddItem(string id, Sprite icon)
    {
        // Проверяем, есть ли уже такой предмет в инвентаре
        if (items.Contains(id))
        {
            Debug.Log($"Item {id} already in inventory, skipping");
            return;
        }

        if (items.Count >= slots.Count)
        {
            Debug.Log("Inventory full!");
            return;
        }

        if (!itemSprites.ContainsKey(id) && icon != null)
            itemSprites.Add(id, icon);

        items.Add(id);

        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();

        RefreshUI();
        Debug.Log($"Item {id} added to inventory. Total items: {items.Count}");
    }

    public void OnSlotClick(int slotIndex)
    {
        if (slotIndex >= items.Count)
        {
            Debug.Log($"Slot {slotIndex} is empty");
            return;
        }

        // Снимаем выделение со всех слотов
        foreach (Image slot in slots)
        {
            slot.color = Color.white;
        }

        // Выделяем текущий слот
        slots[slotIndex].color = Color.white;
        selectedItem = items[slotIndex];
        selectedSlot = slotIndex;

        Debug.Log($"Slot {slotIndex} selected: {selectedItem}");
    }

    public void UseSelectedItem()
    {
        if (selectedSlot >= 0 && selectedSlot < items.Count)
        {
            Debug.Log($"Using item: {items[selectedSlot]} from slot {selectedSlot}");
            items.RemoveAt(selectedSlot);
        }

        selectedItem = null;
        selectedSlot = -1;

        // Снимаем выделение
        foreach (Image slot in slots)
        {
            slot.color = Color.white;
        }

        RefreshUI();

        if (GameManager.Instance != null)
            GameManager.Instance.SaveGame();
    }

    public void RefreshUI()
    {
        // Выключаем все иконки
        foreach (Image icon in itemIcons)
        {
            if (icon != null)
            {
                icon.sprite = null;
                icon.color = Color.clear;
                icon.gameObject.SetActive(false);
            }
        }

        // Заполняем иконки
        for (int i = 0; i < items.Count && i < itemIcons.Count; i++)
        {
            if (itemSprites.TryGetValue(items[i], out Sprite sprite))
            {
                itemIcons[i].sprite = sprite;
                itemIcons[i].color = Color.white;
                itemIcons[i].gameObject.SetActive(true);
            }
            else
            {
                Debug.LogWarning($"Sprite not found for item: {items[i]}");
            }
        }
    }

    public bool HasItem(string itemId)
    {
        return items.Contains(itemId);
    }
}