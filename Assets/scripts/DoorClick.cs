// DoorClick.cs
using UnityEngine;

public class DoorClick : MonoBehaviour
{
    void OnMouseDown()
    {
        GetComponent<ExitDoor>().OnDoorClick();
    }
}