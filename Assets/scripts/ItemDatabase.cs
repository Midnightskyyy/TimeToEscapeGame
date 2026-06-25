// ItemDatabase.cs
using UnityEngine;
using System.Collections.Generic;

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance;

    [System.Serializable]
    public class ItemData
    {
        public string id;
        public Sprite icon;
    }

    public ItemData[] allItems;

    private Dictionary<string, Sprite> itemSprites = new Dictionary<string, Sprite>();

    void Awake()
    {
        Instance = this;
        foreach (var item in allItems)
        {
            if (!itemSprites.ContainsKey(item.id))
                itemSprites.Add(item.id, item.icon);
        }
    }

    public Sprite GetSprite(string id)
    {
        itemSprites.TryGetValue(id, out Sprite sprite);
        return sprite;
    }
}