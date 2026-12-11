
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryNewsUI : MonoBehaviour
{
    [Header("Button")]
    [SerializeField] private Button newspaperButton;

    [Header("References")]
    [SerializeField] private LobbyMonthInitializer monthInitializer;

    [Header("News UI")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI dateText;

    private void Awake()
    {
        newspaperButton.onClick.AddListener(OnClickNewspaperButton);
    }

    private void OnDestroy()
    {
        if (newspaperButton != null)
        {
            newspaperButton.onClick.RemoveListener(OnClickNewspaperButton);
        }
    }

    private void OnClickNewspaperButton()
    {
        if (monthInitializer == null)
        {
            Debug.LogWarning("[StoryNewsUI] LobbyMonthInitializer가 연결되지 않았습니다!");
            return;
        }

        if (StoryNewsSystem.Instance != null)
        {
            StoryNewsSystem.Instance.ShowStoryNews(monthInitializer.currentMonth);
        }
        else
        {
            Debug.LogWarning("[StoryNewsUI] StoryNewsSystem이 씬에 없습니다!");
        }
    }

    // 시스템으로부터 데이터를 넘겨받아 화면에 세팅
    public void DisplayNews(string title, string content, Sprite icon, int month)
    {
        titleText.text = title;
        contentText.text = content;
        iconImage.sprite = icon;

        if (dateText != null)
        {
            dateText.text = $"{month:D2}.xx";
        }
    }
}
