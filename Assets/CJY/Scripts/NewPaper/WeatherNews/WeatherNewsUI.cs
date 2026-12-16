
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeatherNewsUI : MonoBehaviour
{
    [Header("Button")]
    [SerializeField] private Button newspaperButton;

    [Header("News UI")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Image iconImage;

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
        if (WeatherNewsSystem.Instance != null)
        {
            WeatherNewsSystem.Instance.ShowTodayNews();
        }
        else
        {
            Debug.LogWarning("[WeatherNewsUI] WeatherNewsSystem이 씬에 없습니다!");
        }
    }

    // 시스템으로부터 데이터를 넘겨받아 화면에 세팅
    public void DisplayNews(string title, string content, Sprite icon)
    {
        titleText.text = title;
        contentText.text = content;
        iconImage.sprite = icon;
    }
}
