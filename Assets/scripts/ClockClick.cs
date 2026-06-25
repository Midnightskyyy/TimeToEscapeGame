//using UnityEngine;
//using System.Collections;

//public class ClockClick : MonoBehaviour
//{
//    private BaseClock clock;
//    private Coroutine incrementCoroutine;
//    private InteractableItem interactableItem;

//    [Header("Настройки прокрутки")]
//    [SerializeField] private float initialDelay = 0.5f;
//    [SerializeField] private float repeatRate = 0.1f;

//    void Start()
//    {
//        clock = GetComponentInParent<BaseClock>();
//        if (clock == null)
//            clock = GetComponent<BaseClock>();

//        // Получаем InteractableItem на этом же объекте
//        interactableItem = GetComponent<InteractableItem>();

//        if (GetComponent<Rigidbody2D>() == null)
//        {
//            var rb = gameObject.AddComponent<Rigidbody2D>();
//            rb.bodyType = RigidbodyType2D.Kinematic;
//        }
//    }

//    // НЕ используем OnMouseDown - InteractableItem его перехватывает
//    // Вместо этого создаём публичный метод для вызова из InteractableItem

//    public void OnClockClick()
//    {
//        Debug.Log($"ClockClick: обработка поворота часов {gameObject.name}");

//        if (clock != null && !GameManager.Instance.isPaused)
//        {
//            clock.TryIncrement();

//            if (incrementCoroutine != null)
//                StopCoroutine(incrementCoroutine);
//            incrementCoroutine = StartCoroutine(RepeatIncrement());
//        }
//    }

//    public void OnClockRelease()
//    {
//        if (incrementCoroutine != null)
//        {
//            StopCoroutine(incrementCoroutine);
//            incrementCoroutine = null;
//        }
//    }

//    private IEnumerator RepeatIncrement()
//    {
//        yield return new WaitForSeconds(initialDelay);

//        while (true)
//        {
//            if (clock != null && !GameManager.Instance.isPaused)
//            {
//                clock.TryIncrement();
//                Debug.Log($"ClockClick: повторный поворот");
//            }
//            yield return new WaitForSeconds(repeatRate);
//        }
//    }

//    void OnMouseUp()
//    {
//        OnClockRelease();
//    }

//    void OnMouseExit()
//    {
//        OnClockRelease();
//    }
//}