using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class NotificationPanel : MonoBehaviour
{
    [Header("Настройки панели")]
    [SerializeField] private Text messageText;
    [SerializeField] private Image panelImage;          // 👈 Image панели
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.3f;

    [Header("Цвета")]
    [SerializeField] private Color panelColor = new Color(0, 0, 0, 0.95f); // 95% непрозрачности
    [SerializeField] private Color textColor = Color.white;

    private bool isShowing = false;
    private Coroutine currentAnimation;

    void Start()
    {
        // Если Image не назначен — берём с панели
        if (panelImage == null)
        {
            panelImage = GetComponent<Image>();
            if (panelImage == null)
            {
                panelImage = gameObject.AddComponent<Image>();
                panelImage.color = new Color(0, 0, 0, 0);
                panelImage.raycastTarget = true;
            }
        }

        // Если Text не назначен — ищем на дочерних объектах
        if (messageText == null)
        {
            messageText = GetComponentInChildren<Text>();
            if (messageText == null)
            {
                Debug.LogError("NotificationPanel: Text not found!");
            }
        }

        // Настраиваем текст
        if (messageText != null)
        {
            messageText.color = textColor;
        }

        // Скрываем панель при старте
        SetPanelAlpha(0f);
        gameObject.SetActive(false);

        // Добавляем Button для перехвата кликов
        Button btn = gameObject.GetComponent<Button>();
        if (btn == null)
        {
            btn = gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(HidePanel);
        }
        else
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(HidePanel);
        }
    }

    public void ShowPanel(string message)
    {
        if (isShowing) return;

        if (messageText != null)
        {
            messageText.text = message;
            messageText.color = textColor; // Сбрасываем цвет текста
        }

        gameObject.SetActive(true);

        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentAnimation = StartCoroutine(FadeIn());
    }

    public void HidePanel()
    {
        if (!isShowing) return;

        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentAnimation = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeIn()
    {
        isShowing = true;

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, panelColor.a, elapsed / fadeInDuration);
            SetPanelAlpha(alpha);
            yield return null;
        }

        SetPanelAlpha(panelColor.a); // Фиксируем финальную прозрачность
        currentAnimation = null;
    }

    private IEnumerator FadeOut()
    {
        float startAlpha = panelImage != null ? panelImage.color.a : 0f;

        float elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeOutDuration);
            SetPanelAlpha(alpha);
            yield return null;
        }

        SetPanelAlpha(0f);
        gameObject.SetActive(false);
        isShowing = false;
        currentAnimation = null;
    }

    // 👇 УПРАВЛЯЕМ ПРОЗРАЧНОСТЬЮ ЧЕРЕЗ Image
    private void SetPanelAlpha(float alpha)
    {
        if (panelImage != null)
        {
            Color c = panelImage.color;
            c.a = alpha;
            panelImage.color = c;
        }

        // Также делаем текст чуть прозрачнее вместе с панелью (но не полностью)
        if (messageText != null && alpha > 0.1f)
        {
            Color c = textColor;
            c.a = Mathf.Lerp(0f, textColor.a, alpha / panelColor.a);
            messageText.color = c;
        }
        else if (messageText != null && alpha <= 0.1f)
        {
            Color c = textColor;
            c.a = 0f;
            messageText.color = c;
        }
    }
}