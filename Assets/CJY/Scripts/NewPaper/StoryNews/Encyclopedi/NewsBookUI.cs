
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class NewsBookUI : MonoBehaviour
{
    [System.Serializable]
    public class NewsSlot
    {
        public StoryNewsData newsData;
        public GameObject newsImageObject;
    }

    [Header("도감에 연결된 전체 신문 오브젝트 목록")]
    [SerializeField] private List<NewsSlot> newsSlots;

    [Header("신문 스크랩 팝업 UI")]
    [SerializeField] private GameObject newsPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI dateText;

    private readonly List<(Button button, UnityAction action)>
        registeredListeners = new List<(Button, UnityAction)>();

    private void Awake()
    {
        InitSlotButtons();
    }

    private void OnDestroy()
    {
        foreach (var listener in registeredListeners)
        {
            if (listener.button != null)
            {
                listener.button.onClick.RemoveListener(listener.action);
            }
        }

        registeredListeners.Clear();
    }

    private void InitSlotButtons()
    {
        if (newsSlots == null || newsSlots.Count == 0)
            return;

        foreach (var slot in newsSlots)
        {
            if (slot.newsImageObject == null)
                continue;

            // 비활성화된 하위 버튼까지 검색
            Button button =
                slot.newsImageObject.GetComponentInChildren<Button>(true);

            if (button == null)
            {
                Debug.LogWarning(
                    $"[NewsBookUI] 버튼을 찾을 수 없습니다: {slot.newsImageObject.name}",
                    slot.newsImageObject
                );

                continue;
            }

            StoryNewsData data = slot.newsData;

            UnityAction action = () => OpenNewsPopup(data);

            button.onClick.AddListener(action);

            registeredListeners.Add((button, action));
        }
    }

    /// <summary>
    /// 해금된 신문 슬롯만 화면에 표시합니다.
    /// </summary>
    public void UpdateBookUI()
    {
        if (newsSlots == null)
            return;

        foreach (var slot in newsSlots)
        {
            if (slot.newsImageObject == null)
                continue;

            bool isUnlocked = false;

            if (slot.newsData != null)
            {
                isUnlocked =
                    NewsUnlockManager.IsUnlocked(slot.newsData.id);
            }

            slot.newsImageObject.SetActive(isUnlocked);
        }
    }

    public void OpenNewsPopup(StoryNewsData data)
    {
        Debug.Log($"[NewsBookUI] 신문 클릭 : {data?.title}", this);

        if (newsPanel == null)
        {
            Debug.LogError(
                "[NewsBookUI] News Panel이 연결되지 않았습니다.",
                this
            );

            return;
        }

        newsPanel.SetActive(true);
        newsPanel.transform.SetAsLastSibling();

        if (data != null)
        {
            if (titleText != null)
                titleText.text = data.title;

            if (contentText != null)
                contentText.text = data.content;

            if (iconImage != null)
            {
                iconImage.sprite = data.icon;
                iconImage.gameObject.SetActive(data.icon != null);
            }

            if (dateText != null)
                dateText.text = $"{data.targetMonth:D2}.xx";
        }

        Debug.Log(
            $"[NewsBookUI] 팝업 상태 : " +
            $"Self = {newsPanel.activeSelf}, " +
            $"Hierarchy = {newsPanel.activeInHierarchy}",
            newsPanel
        );
    }

    public void CloseNewsPopup()
    {
        if (newsPanel != null)
        {
            newsPanel.SetActive(false);
        }
    }
}
