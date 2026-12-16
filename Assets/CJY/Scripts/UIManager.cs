
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    // Canvas 활성화 이벤트
    public static event Action<GameObject> OnCanvasOpened;

    [Header("관리할 모든 캔버스 리스트 (선택사항)")]
    public List<GameObject> allCanvases;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 특정 캔버스를 활성화하는 함수
    public void ShowCanvas(GameObject canvasToShow)
    {
        // HideAllCanvases();

        if (canvasToShow != null)
        {
            bool wasActive = canvasToShow.activeInHierarchy;

            canvasToShow.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Canvas 활성화 이후 이벤트 전달
            if (!wasActive && canvasToShow.activeInHierarchy)
            {
                OnCanvasOpened?.Invoke(canvasToShow);
            }
        }
    }

    // 모든 캔버스를 숨기는 기능
    public void HideAllCanvases()
    {
        foreach (var canvas in allCanvases)
        {
            if (canvas != null) canvas.SetActive(false);
        }
    }
}
