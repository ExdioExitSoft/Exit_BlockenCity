
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LobbyMonthInitializer : MonoBehaviour
{
    [Header("Test Option")]
    public bool useTestMonth = false;
    public int testMonth = 1;

    [Header("Runtime")]
    public int currentMonth = 1;

    [SerializeField] private TMP_Text uiText;

    private void Start()
    {
        if (GameObstacleSystem.Instance == null)
        {
            Debug.LogError("GameObstacleSystem.Instance is null!");
            return;
        }

        if (uiText == null)
        {
            Debug.LogError("uiText is null!");
            return;
        }

        // 테스트 모드 분기
        if (useTestMonth)
        {
            currentMonth = Mathf.Clamp(testMonth, 1, 12);
        }
        else
        {
            currentMonth = GameDataManager.Instance.GetCurrentStage();
            currentMonth = Mathf.Clamp(currentMonth, 1, 12);
        }

        ApplyMonth(currentMonth);
    }

    private void ApplyMonth(int month)
    {
        GameObstacleSystem.Instance.SelectObstacleForMonth(month);

        uiText.text = $"{month}";
    }
}
