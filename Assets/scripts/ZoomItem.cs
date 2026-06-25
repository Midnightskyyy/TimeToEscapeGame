//using UnityEngine;

//public class ZoomItem : InteractableItem
//{
//    [Header("Zoom Settings")]
//    public Camera zoomCamera;
//    public Camera mainCamera;
//    public bool closeOnClick = true;

//    public new void OnClick()
//    {
//        // Сначала стандартная логика
//        base.OnClick();

//        // Потом переключение камеры
//        if (zoomCamera != null)
//        {
//            zoomCamera.gameObject.SetActive(true);
//        }

//        if (mainCamera == null)
//            mainCamera = Camera.main;
//        if (mainCamera != null)
//        {
//            mainCamera.gameObject.SetActive(false);
//        }
//    }

//    public void CloseZoom()
//    {
//        if (zoomCamera != null)
//        {
//            zoomCamera.gameObject.SetActive(false);
//        }
//        if (mainCamera != null)
//        {
//            mainCamera.gameObject.SetActive(true);
//        }
//    }
//}