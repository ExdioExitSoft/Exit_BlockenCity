
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ShopUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private ShopManager shopManager;

    [SerializeField]
    private ShopCharacterPresenter characterPresenter;


    [Header("Normal Items")]
    [SerializeField]
    private ItemData undoItem;

    [SerializeField]
    private ItemData bottomLayerClearItem;

    [SerializeField]
    private ItemData bombItem;


    [Header("Item Buttons")]
    [SerializeField]
    private Button undoButton;

    [SerializeField]
    private Button bottomLayerClearButton;

    [SerializeField]
    private Button bombButton;


    [Header("Faction Buttons")]
    [SerializeField]
    private Button danwolButton;

    [SerializeField]
    private Button yaseoButton;

    [SerializeField]
    private Button hongryeonButton;


    [Header("Broker UI")]
    [SerializeField]
    private Button brokerButton;

    [SerializeField]
    private Button brokerCloseButton;

    [SerializeField]
    private GameObject brokerPanel;


    private void Awake()
    {
        FindReferences();

        RegisterButtonEvents();
    }


    private void OnDestroy()
    {
        UnregisterButtonEvents();
    }


    // =====================================================
    // 참조 찾기
    // =====================================================

    private void FindReferences()
    {
        if (shopManager == null)
        {
            shopManager =
                FindObjectOfType<ShopManager>();
        }


        if (characterPresenter == null)
        {
            characterPresenter =
                FindObjectOfType<ShopCharacterPresenter>();
        }
    }


    // =====================================================
    // 버튼 이벤트 등록
    // =====================================================

    private void RegisterButtonEvents()
    {
        // 일반 아이템
        AddButtonListener(
            undoButton,
            OnClickBuyUndo
        );

        AddButtonListener(
            bottomLayerClearButton,
            OnClickBuyBottomLayerClear
        );

        AddButtonListener(
            bombButton,
            OnClickBuyBomb
        );


        // 세력 우호도
        AddButtonListener(
            danwolButton,
            OnClickDanwol
        );

        AddButtonListener(
            yaseoButton,
            OnClickYaseo
        );

        AddButtonListener(
            hongryeonButton,
            OnClickHongryeon
        );


        // 브로커 열기 / 닫기
        AddButtonListener(
            brokerButton,
            OnClickBroker
        );

        AddButtonListener(
            brokerCloseButton,
            OnClickCloseBroker
        );
    }


    // =====================================================
    // 버튼 이벤트 해제
    // =====================================================

    private void UnregisterButtonEvents()
    {
        // 일반 아이템
        RemoveButtonListener(
            undoButton,
            OnClickBuyUndo
        );

        RemoveButtonListener(
            bottomLayerClearButton,
            OnClickBuyBottomLayerClear
        );

        RemoveButtonListener(
            bombButton,
            OnClickBuyBomb
        );


        // 세력 우호도
        RemoveButtonListener(
            danwolButton,
            OnClickDanwol
        );

        RemoveButtonListener(
            yaseoButton,
            OnClickYaseo
        );

        RemoveButtonListener(
            hongryeonButton,
            OnClickHongryeon
        );


        // 브로커 열기 / 닫기
        RemoveButtonListener(
            brokerButton,
            OnClickBroker
        );

        RemoveButtonListener(
            brokerCloseButton,
            OnClickCloseBroker
        );
    }


    private void AddButtonListener(
        Button button,
        UnityAction action)
    {
        if (button != null)
        {
            button.onClick.AddListener(action);
        }
        else
        {
            Debug.LogWarning(
                $"[ShopUI] 버튼이 연결되지 않았습니다: " +
                $"{action.Method.Name}",
                this
            );
        }
    }


    private void RemoveButtonListener(
        Button button,
        UnityAction action)
    {
        if (button != null)
        {
            button.onClick.RemoveListener(action);
        }
    }


    // =====================================================
    // 브로커 UI 열기
    // =====================================================

    public void OnClickBroker()
    {
        FindReferences();


        // 브로커 패널 활성화
        if (brokerPanel != null)
        {
            brokerPanel.SetActive(true);
        }


        // 브로커 캐릭터 및 대사 전환
        if (characterPresenter != null)
        {
            characterPresenter.PlayBrokerGreeting();
        }
    }


    // =====================================================
    // 브로커 UI 닫기
    // =====================================================

    public void OnClickCloseBroker()
    {
        FindReferences();

        // 상점 캐릭터 및 대사 복구
        if (characterPresenter != null)
        {
            characterPresenter.PlayShopRepurchasePrompt();
        }
    }


    // =====================================================
    // 일반 아이템
    // =====================================================

    public void OnClickBuyUndo()
    {
        TryPurchaseItem(
            undoItem
        );
    }


    public void OnClickBuyBottomLayerClear()
    {
        TryPurchaseItem(
            bottomLayerClearItem
        );
    }


    public void OnClickBuyBomb()
    {
        TryPurchaseItem(
            bombItem
        );
    }


    private void TryPurchaseItem(
        ItemData itemData)
    {
        FindReferences();


        if (shopManager == null)
        {
            Debug.LogError(
                "[ShopUI] ShopManager를 찾을 수 없습니다."
            );

            return;
        }


        ShopPurchaseResult result =
            shopManager.TryPurchaseItem(
                itemData
            );


        if (result.Success)
        {
            if (characterPresenter != null)
            {
                characterPresenter
                    .PlayItemPurchaseSuccess(
                        itemData
                    );
            }
        }
        else
        {
            if (characterPresenter != null)
            {
                characterPresenter
                    .PlayItemPurchaseFailed(
                        itemData
                    );
            }


            Debug.LogWarning(
                $"[ShopUI] 구매 실패 | " +
                $"Reason: {result.FailureReason} | " +
                $"{result.Message}"
            );
        }
    }


    // =====================================================
    // 세력 우호도 구매
    // =====================================================

    public void OnClickDanwol()
    {
        TryPurchaseFavor(
            RelationshipType.Danwol
        );
    }


    public void OnClickYaseo()
    {
        TryPurchaseFavor(
            RelationshipType.Yaseo
        );
    }


    public void OnClickMacheon()
    {
        TryPurchaseFavor(
            RelationshipType.Macheon
        );
    }


    public void OnClickHongryeon()
    {
        TryPurchaseFavor(
            RelationshipType.Hongryeon
        );
    }


    public void OnClickJeonSangYeon()
    {
        TryPurchaseFavor(
            RelationshipType.JeonSangYeon
        );
    }


    private void TryPurchaseFavor(
        RelationshipType faction)
    {
        FindReferences();


        if (shopManager == null)
        {
            Debug.LogError(
                "[ShopUI] ShopManager를 찾을 수 없습니다."
            );

            return;
        }


        ShopPurchaseResult result =
            shopManager.TryPurchaseFavor(
                faction
            );


        if (result.Success)
        {
            if (characterPresenter != null)
            {
                characterPresenter
                    .PlayFavorPurchaseSuccess();
            }
        }
        else
        {
            if (characterPresenter != null)
            {
                characterPresenter
                    .PlayFavorPurchaseFailed();
            }


            Debug.LogWarning(
                $"[ShopUI] 우호도 구매 실패 | " +
                $"Faction: {faction} | " +
                $"Reason: {result.FailureReason} | " +
                $"{result.Message}"
            );
        }
    }
}
