using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public GameObject closedDoor;
    public GameObject openDoor;
    private bool isOpen = false;

    void Start()
    {
        // Ќачальное состо€ние: дверь закрыта
        if (closedDoor != null) closedDoor.SetActive(true);
        if (openDoor != null) openDoor.SetActive(false);
        isOpen = false;
    }

    void Update()
    {
        // ѕровер€ем состо€ние каждые несколько кадров (можно и в Update, но лучше через событие)
        // Ёто запасной вариант, основной будет через вызов метода
        if (!isOpen && GameManager.Instance != null &&
            GameManager.Instance.clocksSolved >= GameManager.Instance.totalClocks)
        {
            OpenDoor();
        }
    }

    // ћетод, который вызывает GameManager когда все часы решены
    public void CheckAllClocksSolved()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.clocksSolved >= GameManager.Instance.totalClocks)
        {
            OpenDoor();
        }
    }

    void OpenDoor()
    {
        if (isOpen) return;

        isOpen = true;
        if (closedDoor != null) closedDoor.SetActive(false);
        if (openDoor != null) openDoor.SetActive(true);

        Debug.Log("Door opened!");
    }

    public void OnDoorClick()
    {
        if (isOpen)
        {
            GameManager.Instance.Win();
        }
    }
}