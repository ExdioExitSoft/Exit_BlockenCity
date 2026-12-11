
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SocialLinkButton : MonoBehaviour
{
    [Header("Social Link Buttons")]
    [SerializeField] private Button instagramButton;
    [SerializeField] private Button blogButton;
    [SerializeField] private Button twitterButton;

    [Header("Social Link Data")]
    [SerializeField] private SocialLinkData linkData;

    private void Awake()
    {
        instagramButton.onClick.AddListener(OpenInstagram);
        blogButton.onClick.AddListener(OpenBlog);
        twitterButton.onClick.AddListener(OpenTwitter);
    }

    private void OnDestroy()
    {
        instagramButton.onClick.RemoveListener(OpenInstagram);
        blogButton.onClick.RemoveListener(OpenBlog);
        twitterButton.onClick.RemoveListener(OpenTwitter);
    }

    private void OpenInstagram()
    {
        OpenLink(SocialLinkType.Instagram);
    }

    private void OpenBlog()
    {
        OpenLink(SocialLinkType.Blog);
    }

    private void OpenTwitter()
    {
        OpenLink(SocialLinkType.Twitter);
    }

    public void OpenLink(SocialLinkType linkType)
    {
        string url = linkData.GetUrl(linkType);

        if (string.IsNullOrEmpty(url))
        {
            Debug.LogWarning($"URL not set : {linkType}");
            return;
        }

        Application.OpenURL(url);
    }
}
