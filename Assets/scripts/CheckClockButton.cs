using UnityEngine;
using UnityEngine.UI;

public class CheckClockButton : MonoBehaviour
{
    public BaseClock clock;
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnCheckClick);
        }

        // Если часы не назначены, ищем на родительском объекте
        if (clock == null)
        {
            clock = GetComponentInParent<BaseClock>();
        }
    }

    void OnCheckClick()
    {
        if (clock != null)
        {
            clock.CheckAndSolve();
            Debug.Log($"Check button clicked for clock: {clock.saveID}");
        }
        else
        {
            Debug.LogError("Clock not assigned to CheckClockButton!");
        }
    }
}