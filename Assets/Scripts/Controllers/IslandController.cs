using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[DefaultExecutionOrder(2)]
public class IslandController : Clickable
{
    public int id;
    public int level;
    public int upgradePrice;
    public IslandStrategy strategy;

    [SerializeField] private HomeBaseController _homeBase;
    [SerializeField] private FieldController _field;
    [SerializeField] private Transform _emptyIsland;

    [Space(5)]
    [Header("3d Canvas Settings")]
    [SerializeField] private Canvas _canvas;
    [SerializeField] private RectTransform _chooseBehaviourUI;
    [SerializeField] private TextMeshProUGUI _chooseBehaviourUI_levelText;
    [SerializeField] private TextMeshProUGUI _chooseBehaviourUI_fieldPriceText;
    [SerializeField] private TextMeshProUGUI _chooseBehaviourUI_homebasePriceText;
    [SerializeField] private TextMeshProUGUI _chooseBehaviourUI_fieldPricePassiveText;
    [SerializeField] private TextMeshProUGUI _chooseBehaviourUI_homebasePricePassiveText;
    [Space(3)]
    [Header("Island Selection Buttons")]
    [SerializeField] private Button _chooseBehaviourUI_fieldButton;
    [SerializeField] private Button _chooseBehaviourUI_homebaseButton;
    [SerializeField] private Button _chooseBehaviourUI_fieldButtonPassive;
    [SerializeField] private Button _chooseBehaviourUI_homebaseButtonPassive;
    [Space(5)]
    [SerializeField] private RectTransform homebaseUI;
    [SerializeField] private RectTransform fieldUI;
    [SerializeField] private TextMeshProUGUI homebaseLevelText;
    [SerializeField] private TextMeshProUGUI fieldLevelText;
    [SerializeField] private TextMeshProUGUI homebaseUpgradePriceText;
    [SerializeField] private TextMeshProUGUI fieldUpgradePriceText;
    [SerializeField] private Button _homebaseUpgradeButton;
    [SerializeField] private Button _fieldUpgradeButton;
    [SerializeField] private TextMeshProUGUI _homebaseMaxText;
    [SerializeField] private TextMeshProUGUI _fieldMaxText;
    [Header("Leave empty.")]
    public GameObject unlockButtonHolder;
    public GameObject unlockButtonActive;
    public GameObject unlockButtonPassive;
    [Space(5)]
    //public TextMeshProUGUI unlockPriceText;
    bool unlockButtonInteractable = false;
    Button _upgradeButton;
    TextMeshProUGUI _upgradePriceText;
    RectTransform UI;
    TextMeshProUGUI _levelText;
    TextMeshProUGUI _maxText;

    public InGameEventChannel inGameEventChannel;
    public HomeBaseController homeBase => _homeBase;
    public FieldController field => _field;
    public Transform emptyIsland => _emptyIsland;

    public IslandType islandType;
    public bool isUnlocked;
    public IIslandChildController activeChild;
    public List<int> neighbourIslandIDs;

    // x: opening duration, y: closing duration
    Vector2 UIScaleDurations = new Vector2(.25f, .1f);
    Vector3 UIInitScale;
    Vector3 chooseBehaviourUIInitScale;

    private void Awake()
    {
        inGameEventChannel.LevelStartedEvent += OnLevelStarted;
        inGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;
        inGameEventChannel.CameraZoomEvent += OnCameraZoom;
    }

    private void OnDestroy()
    {
        inGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        inGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;
        inGameEventChannel.CameraZoomEvent -= OnCameraZoom;
    }

    private void Start()
    {
        //_canvas.worldCamera = CameraController.Instance.cam;
        Vector3 turn = Vector3.Cross(Vector3.up, unlockButtonHolder.transform.position - Vector3.zero);
        turn.x = unlockButtonHolder.transform.rotation.eulerAngles.x;
        turn.z = unlockButtonHolder.transform.rotation.eulerAngles.z;
        unlockButtonInteractable = GameManager.Instance.currentMoney >= strategy.unlockPrice;
        unlockButtonHolder.transform.rotation = Quaternion.Euler(turn);

        Collider[] islandColls = Physics.OverlapSphere(transform.position, 11f);
        foreach (Collider islandColl in islandColls)
        {
            if (islandColl.TryGetComponent(out IslandController neighbourIsland))
            {
                if (isUnlocked && !neighbourIsland.isUnlocked)
                {
                    neighbourIsland.unlockButtonHolder.SetActive(true);
                }

                neighbourIslandIDs.Add(neighbourIsland.id);
            }
        }

        chooseBehaviourUIInitScale = _chooseBehaviourUI.localScale;
    }

    private void Update()
    {
        if (UI && UI.gameObject.activeSelf)
        {
            UI.rotation = CameraController.Instance.cam.transform.rotation;
        }

        if (_chooseBehaviourUI.gameObject.activeSelf)
        {
            _chooseBehaviourUI.rotation = CameraController.Instance.cam.transform.rotation;
        }

        if (unlockButtonHolder.activeSelf)
        {
            if (unlockButtonInteractable)
            {
                unlockButtonPassive.SetActive(false);
                unlockButtonActive.SetActive(true);
            }
            else
            {
                unlockButtonPassive.SetActive(true);
                unlockButtonActive.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            activeChild?.OnStickmanEnter(other, stickman);
        }
    }

    private void OnLevelStarted()
    {
        SetupIsland();
    }

    private void OnCameraZoom()
    {
        //Transform camHolder = CameraController.Instance.cameraHolder;

        //_canvas.transform.localScale = (camHolder.position.y / 30) * _canvas.transform.localScale;
    }

    private void OnMoneyUpdated(float updatedAmount)
    {
        if (_upgradeButton)
        {
            _upgradeButton.interactable = GameManager.Instance.currentMoney >= upgradePrice;
        }

        if (unlockButtonHolder.activeSelf)
        {
            unlockButtonInteractable = GameManager.Instance.currentMoney >= strategy.unlockPrice;
        }



        if (GameManager.Instance.currentMoney >= strategy.unlockPrice)
        {
            _chooseBehaviourUI_fieldPriceText.text = strategy.unlockPrice.ToString();
            _chooseBehaviourUI_homebasePriceText.text = strategy.unlockPrice.ToString();

            _chooseBehaviourUI_fieldButton.gameObject.SetActive(true);
            _chooseBehaviourUI_fieldButtonPassive.gameObject.SetActive(false);
            _chooseBehaviourUI_homebaseButton.gameObject.SetActive(true);
            _chooseBehaviourUI_homebaseButtonPassive.gameObject.SetActive(false);
        }
        else
        {
            _chooseBehaviourUI_fieldPricePassiveText.text = strategy.unlockPrice.ToString();
            _chooseBehaviourUI_homebasePricePassiveText.text = strategy.unlockPrice.ToString();

            _chooseBehaviourUI_fieldButton.gameObject.SetActive(false);
            _chooseBehaviourUI_fieldButtonPassive.gameObject.SetActive(true);
            _chooseBehaviourUI_homebaseButton.gameObject.SetActive(false);
            _chooseBehaviourUI_homebaseButtonPassive.gameObject.SetActive(true);
        }
    }

    public void SetIslandType(IslandType type)
    {
        islandType = type;
    }

    private void SetupIsland()
    {
        if (islandType == IslandType.Homebase)
        {
            _homeBase.gameObject.SetActive(true);
            _field.gameObject.SetActive(false);
            _emptyIsland.gameObject.SetActive(false);

            level = level == 0 ? strategy.level : level;
            upgradePrice = upgradePrice == 0 ? strategy.homeBaseUpgradePrice : upgradePrice;
            _upgradeButton = _homebaseUpgradeButton;
            _upgradePriceText = homebaseUpgradePriceText;
            _maxText = _homebaseMaxText;

            if (level == strategy.maxLevel)
            {
                _upgradeButton.gameObject.SetActive(false);
                _maxText.gameObject.SetActive(true);
            }

            UI = homebaseUI;
            UIInitScale = UI.localScale;
            _levelText = homebaseLevelText;

            activeChild = homeBase;
        }
        else if (islandType == IslandType.Field)
        {
            _homeBase.gameObject.SetActive(false);
            _field.gameObject.SetActive(true);
            _emptyIsland.gameObject.SetActive(false);

            level = level == 0 ? strategy.level : level;
            upgradePrice = upgradePrice == 0 ? strategy.moneyFieldUpgradePrice : upgradePrice;
            _upgradeButton = _fieldUpgradeButton;
            _upgradePriceText = fieldUpgradePriceText;
            _maxText = _fieldMaxText;

            if (level == strategy.maxLevel)
            {
                _upgradeButton.gameObject.SetActive(false);
                _maxText.gameObject.SetActive(true);
            }

            UI = fieldUI;
            UIInitScale = UI.localScale;
            _levelText = fieldLevelText;

            activeChild = field;
        }
        else
        {
            _homeBase.gameObject.SetActive(false);
            _field.gameObject.SetActive(false);
            //_emptyIsland.gameObject.SetActive(true);

            activeChild = null;
        }
    }

    public void Unlock(IslandType islandType)
    {
        transform.DORewind();
        transform.DOPunchScale(Vector3.one * .5f, .25f)
            .OnStart(() => 
            {
                unlockButtonHolder.SetActive(false);
                isUnlocked = true;
                SetIslandType(islandType);
                SetupIsland();
                inGameEventChannel.RaiseIslandUnlockedEvent(this);
            })
            .OnComplete(() => this.CloseUIAll());
    }

    public void ShowInfoUI()
    {
        _upgradePriceText.text = upgradePrice.ToString();
        _levelText.text = "LEVEL " + level.ToString();

        if (_upgradeButton)
        {
            _upgradeButton.interactable = GameManager.Instance.currentMoney >= upgradePrice;
        }

        _upgradeButton.onClick.AddListener(HandleUpgradeButtonClick);

        UI.DOBlendableScaleBy(UIInitScale, UIScaleDurations.x)
            .OnStart(() =>
            {
                UI.localScale = Vector3.zero;
                UI.gameObject.SetActive(true);
            });
            //.OnComplete(() => _upgradeButton.onClick.AddListener(HandleUpgradeButtonClick));
    }

    public void CloseInfoUI()
    {
        UI.DOScale(Vector3.zero, UIScaleDurations.y)
            .OnComplete(() =>
            {
                UI.gameObject.SetActive(false);
                UI.localScale = UIInitScale;
            });
        _upgradeButton.onClick.RemoveAllListeners();
    }

    public void ShowUnlockUI()
    {
        _chooseBehaviourUI_levelText.text = "LEVEL " + level.ToString();
        _chooseBehaviourUI_fieldPriceText.text = strategy.unlockPrice.ToString();
        _chooseBehaviourUI_homebasePriceText.text = strategy.unlockPrice.ToString();

        if (GameManager.Instance.currentMoney >= strategy.unlockPrice)
        {
            _chooseBehaviourUI_fieldPriceText.text = strategy.unlockPrice == 0 ? "Free" : strategy.unlockPrice.ToString();
            _chooseBehaviourUI_homebasePriceText.text = strategy.unlockPrice == 0 ? "Free" : strategy.unlockPrice.ToString();

            _chooseBehaviourUI_fieldButton.gameObject.SetActive(true);
            _chooseBehaviourUI_fieldButtonPassive.gameObject.SetActive(false);
            if (strategy.unlockPrice == 0)
            {
                _chooseBehaviourUI_homebaseButton.gameObject.SetActive(false);
            }
            else
            {
                _chooseBehaviourUI_homebaseButton.gameObject.SetActive(true);
            }
            _chooseBehaviourUI_homebaseButtonPassive.gameObject.SetActive(false);
        }
        else
        {
            _chooseBehaviourUI_fieldPricePassiveText.text = strategy.unlockPrice.ToString();
            _chooseBehaviourUI_homebasePricePassiveText.text = strategy.unlockPrice.ToString();

            _chooseBehaviourUI_fieldButton.gameObject.SetActive(false);
            _chooseBehaviourUI_fieldButtonPassive.gameObject.SetActive(true);
            _chooseBehaviourUI_homebaseButton.gameObject.SetActive(false);
            _chooseBehaviourUI_homebaseButtonPassive.gameObject.SetActive(true);
        }

        _chooseBehaviourUI.DOBlendableScaleBy(chooseBehaviourUIInitScale, UIScaleDurations.x)
            .OnStart(() =>
            {
                unlockButtonHolder.SetActive(false);
                _chooseBehaviourUI.localScale = Vector3.zero;
                _chooseBehaviourUI.gameObject.SetActive(true);
            });
    }

    public void CloseUnlockUI()
    {
        _chooseBehaviourUI.DOScale(Vector3.zero, UIScaleDurations.y)
            .OnComplete(() =>
            {
                _chooseBehaviourUI.gameObject.SetActive(false);
                _chooseBehaviourUI.localScale = chooseBehaviourUIInitScale;
                
                if (isUnlocked)
                {
                    unlockButtonHolder.SetActive(false);
                }
                else
                {
                    unlockButtonHolder.SetActive(true);
                }
            });
    }

    public void CloseUIAll()
    {
        if (_chooseBehaviourUI.gameObject.activeSelf)
        {
            CloseUnlockUI();
        }

        if (UI && UI.gameObject.activeSelf)
        {
            CloseInfoUI();
        }
    }

    #region Button Click Events

    public void OnHomebaseButtonClick()
    {
        _chooseBehaviourUI.gameObject.SetActive(false);

        if (GameManager.Instance.TryUpdateMoney(-strategy.unlockPrice))
        {
            Taptic.Light();
            Unlock(IslandType.Homebase);
        }
    }

    public void OnFieldButtonClick()
    {
        _chooseBehaviourUI.gameObject.SetActive(false);

        if (GameManager.Instance.TryUpdateMoney(-strategy.unlockPrice))
        {
            Taptic.Light();
            Unlock(IslandType.Field);
        }
    }

    public void OnUnlockButtonClick()
    {
        Taptic.Light();
        inGameEventChannel.RaiseUnlockButtonClickEvent(this);
    }

    IEnumerator UpgradeButtonHandler()
    {
        bool shouldButtonInteractable = activeChild?.GenerateNextUpgradePrice() <= (GameManager.Instance.currentMoney - upgradePrice);

        yield return new WaitForFixedUpdate();

        if (level != strategy.maxLevel)
        {
            if (level + 1 == strategy.maxLevel)
            {
                _upgradeButton.gameObject.SetActive(false);
                _maxText.gameObject.SetActive(true);
            }

            _upgradeButton.interactable = shouldButtonInteractable;
            if (GameManager.Instance.TryUpdateMoney(-upgradePrice))
            {
                Taptic.Light();
                activeChild?.Upgrade();
                inGameEventChannel.RaiseIslandUpgradedEvent(this);
                JSONDataManager.Instance.UpdateIslandData(this);

                transform.DORewind();
                transform.DOPunchPosition(Vector3.one * -.2f, 1.25f, 3, 2)
                    .SetEase(Ease.OutElastic)
                    .OnStart(() =>
                    {
                        ObjectPooler.Instance
                            .SpawnFromPool("landWaterParticle", transform.position, Quaternion.identity, instantEnqueue: true)
                            .GetComponent<ParticleSystem>()
                            .Play();
                    });

                _upgradePriceText.text = upgradePrice.ToString();
                _levelText.text = "LEVEL " + level.ToString();
            }
        }
    }

    private void HandleUpgradeButtonClick()
    {
        _upgradeButton.interactable = false;
        StartCoroutine(UpgradeButtonHandler());
    }

    protected override void OnClick(PointerEventData eventData)
    {
        inGameEventChannel.RaiseIslandClickEvent(this);
    }

    #endregion
}

public enum IslandType
{
    None,
    Homebase,
    Field
}
