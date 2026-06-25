using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    [Header("Текст для показа")]
    [TextArea(3, 10)]
    [SerializeField]
    private string[] storyParts = new string[]
    {
        "А, это ты... Курьер.",
        "Ты, наверное, удивлён, что я тебя вызвал...",
        "Но время пришло. Башня ждёт своего спасителя.",
        "Старые часы остановились, и мир застыл в ожидании...",
        "Ты должен найти все часы в этой башне.",
        "Каждые часы хранят часть времени, которое нужно вернуть.",
        "Но будь осторожен — не все часы так просты, как кажутся.",
        "Некоторые спрятаны, другие заперты...",
        "Тебе понадобится смекалка и терпение.",
        "Вот первый ключ. Он откроет тебе путь в комнату с часами.",
        "Помни: время идёт только тогда, когда ты действуешь.",
        "Тиканье часов — это голос самой башни.",
        "Прислушайся к нему, и он приведёт тебя к цели.",
        "Но если ты ошибёшься — башня накажет тебя.",
        "У тебя есть 5 попыток. Используй их с умом.",
        "Когда все часы будут заведены — время вернётся.",
        "И тогда ты сможешь покинуть эту башню...",
        "Удачи тебе, Курьер. Время ждёт."
    };

    [Header("Настройки")]
    [SerializeField] private float partDisplayDelay = 3f;
    [SerializeField] private float typewriterSpeed = 0.03f;
    [SerializeField] private float initialDelay = 0.5f;

    [Header("Настройки тапов (мобильные устройства)")]
    [SerializeField] private float tapCooldown = 0.2f; // 👈 УМЕНЬШИЛ ДО 0.2

    [Header("UI элементы")]
    [SerializeField] private Text storyText;
    [SerializeField] private GameObject tapHint;

    [Header("Переход")]
    [SerializeField] private string nextSceneName = "Room1";

    private int currentPartIndex = 0;
    private bool isTyping = false;
    private bool isWaitingForNext = false;
    private bool isIntroComplete = false;
    private Coroutine typewriterCoroutine;
    private Coroutine delayCoroutine;
    private float lastTapTime = -1f;

    void Start()
    {
        if (tapHint != null)
            tapHint.SetActive(false);

        if (storyText != null)
            storyText.text = "";

        StartCoroutine(StartIntro());
    }

    void Update()
    {
        if (isIntroComplete) return;

        bool isTapped = false;

        if (Input.GetMouseButtonDown(0))
        {
            isTapped = true;
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                isTapped = true;
            }
        }

        if (isTapped)
        {
            HandleTap();
        }
    }

    void HandleTap()
    {
        // ✅ ЗАЩИТА ОТ ДВОЙНЫХ ТАПОВ (только для очень быстрых кликов)
        if (Time.time - lastTapTime < tapCooldown)
        {
            Debug.Log($"⏳ Tap ignored: cooldown {tapCooldown}s");
            return;
        }
        lastTapTime = Time.time;

        // ✅ УБИРАЕМ IsPointerOverGameObject() — она блокирует клики по тексту!
        // if (UnityEngine.EventSystems.EventSystem.current != null &&
        //     UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
        // {
        //     return;
        // }

        if (isIntroComplete) return;

        if (isTyping)
        {
            Debug.Log("🖱️ CASE 1: isTyping = true → допечатываем текст");
            StopTypewriter();
            ShowFullCurrentPart();
            isTyping = false;
            StartDelayBeforeNext();
        }
        else if (isWaitingForNext)
        {
            Debug.Log($"🖱️ CASE 2: isWaitingForNext = true → переходим к следующему фрагменту (index {currentPartIndex} → {currentPartIndex + 1})");
            StopDelayCoroutine();
            currentPartIndex++;
            ShowNextPart();
        }
        else
        {
            Debug.Log($"🖱️ CASE 3: ничего не происходит → переходим к следующему фрагменту (index {currentPartIndex} → {currentPartIndex + 1})");
            currentPartIndex++;
            ShowNextPart();
        }
    }

    IEnumerator StartIntro()
    {
        Debug.Log("📖 StartIntro: waiting initial delay");
        yield return new WaitForSeconds(initialDelay);
        Debug.Log("📖 StartIntro: showing first part");
        ShowNextPart();
    }

    void ShowNextPart()
    {
        Debug.Log($"📖 ShowNextPart called! currentPartIndex={currentPartIndex}, totalParts={storyParts.Length}");

        if (currentPartIndex >= storyParts.Length)
        {
            Debug.Log("📖 All parts shown! Transitioning to game...");
            StartCoroutine(TransitionToGame());
            return;
        }

        if (tapHint != null)
            tapHint.SetActive(false);

        Debug.Log($"📖 Starting typewriter for part {currentPartIndex}");
        StartTypewriter(storyParts[currentPartIndex]);
    }

    void StartTypewriter(string text)
    {
        if (typewriterCoroutine != null)
            StopCoroutine(typewriterCoroutine);

        typewriterCoroutine = StartCoroutine(TypewriterRoutine(text));
    }

    IEnumerator TypewriterRoutine(string text)
    {
        isTyping = true;
        storyText.text = "";

        foreach (char c in text)
        {
            storyText.text += c;
            yield return new WaitForSeconds(typewriterSpeed);
        }

        isTyping = false;

        if (tapHint != null)
            tapHint.SetActive(true);

        StartDelayBeforeNext();
    }

    void StopTypewriter()
    {
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
            typewriterCoroutine = null;
        }
        isTyping = false;
    }

    void ShowFullCurrentPart()
    {
        if (currentPartIndex < storyParts.Length)
        {
            storyText.text = storyParts[currentPartIndex];
        }
    }

    void StartDelayBeforeNext()
    {
        StopDelayCoroutine();
        isWaitingForNext = true;
        delayCoroutine = StartCoroutine(DelayBeforeNext());
    }

    void StopDelayCoroutine()
    {
        if (delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
            delayCoroutine = null;
        }
        isWaitingForNext = false;
    }

    IEnumerator DelayBeforeNext()
    {
        yield return new WaitForSeconds(partDisplayDelay);
        isWaitingForNext = false;
        currentPartIndex++;
        ShowNextPart();
    }

    IEnumerator TransitionToGame()
    {
        isIntroComplete = true;
        yield return new WaitForSeconds(0.5f);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGameAfterIntro();
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }

        yield return new WaitForSeconds(0.5f);

        Scene introScene = SceneManager.GetSceneByName("IntroScene");
        if (introScene.isLoaded)
        {
            SceneManager.UnloadSceneAsync(introScene);
            Debug.Log("IntroScene unloaded successfully (UIScene still active)");
        }
        else
        {
            Debug.LogWarning("IntroScene not found or already unloaded");
        }
    }

    public bool IsIntroComplete()
    {
        return isIntroComplete;
    }
}