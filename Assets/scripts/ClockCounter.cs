using UnityEngine.UI;
using UnityEngine;

public class ClockCounter : MonoBehaviour
{
    public Text counterText;

    public void UpdateCounter(int value)
    {
        if (counterText != null)
        {
            counterText.text = value.ToString();
        }
    }
}