using System.Collections.Generic;
using System;

[Serializable]
public class SaveData
{
    public int clocksSolved;
    public string currentRoom;
    public List<string> inventoryItems = new List<string>();
    public List<RoomSaveData> roomStates = new List<RoomSaveData>();
}

[Serializable]
public class RoomSaveData
{
    public string roomName;
    public List<ItemState> itemStates = new List<ItemState>();
    public List<ClockSaveData> clockStates = new List<ClockSaveData>();
    public List<SafeSaveData> safeStates = new List<SafeSaveData>(); // 👈 ДОБАВИТЬ СЮДА!
}

[Serializable]
public class SafeSaveData
{
    public string saveID;
    public bool isUnlocked;
}

[Serializable]
public class ItemState
{
    public string saveID;
    public bool isAlternateState;
    public bool isInInventory;
}

[Serializable]
public class ClockSaveData
{
    public string saveID;
    public bool isSolved;
    public float currentMinuteAngle;
    public float currentHourAngle;
}