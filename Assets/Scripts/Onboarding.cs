using System;
using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Onboarding : MonoBehaviour
{
    public GameObject screen;
    public RectTransform mask;
    public RectTransform masked;
    //public RectTransform handParent;
    public GameObject handUnlockButton;
    public GameObject handFirstIslandSelect;
    public GameObject handFirstIslandUpgrade;
    public GameObject handSecondIslandSelect;
    public GameObject handSecondIslandUpgrade;

    public IslandController firstIsland;
    public IslandController secondIsland;

    public RectTransform handRef_1;
    public RectTransform handRef_2;
    public RectTransform handRef_3;

    [SerializeField] private InGameEventChannel inGameEventChannel;

    bool zeroStepStarted;
    bool firstStepStarted;
    bool secondStepStarted;
    bool thirdStepStarted;

    bool zeroStepCompleted;
    bool firstStepCompleted;
    bool secondStepCompleted;
    bool thirdStepCompleted;
    IslandController selectedIsland;

    private void Awake()
    {
        inGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;
        inGameEventChannel.IslandClickFromSecondChannelEvent += OnIslandClick;
        inGameEventChannel.IslandUpgradedEvent += OnIslandUpgraded;
        inGameEventChannel.LevelStartedEvent += OnLevelStarted;
        inGameEventChannel.UnlockButtonClickFromSecondChannelEvent += OnUnlockButtonClick;
        inGameEventChannel.IslandUnlockedEvent += OnIslandUnlocked;
    }

    private void OnDestroy()
    {
        inGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;
        inGameEventChannel.IslandClickFromSecondChannelEvent -= OnIslandClick;
        inGameEventChannel.IslandUpgradedEvent -= OnIslandUpgraded;
        inGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        inGameEventChannel.UnlockButtonClickFromSecondChannelEvent -= OnUnlockButtonClick;
        inGameEventChannel.IslandUnlockedEvent -= OnIslandUnlocked;
    }

    private void OnLevelStarted()
    {
        if (!JSONDataManager.Instance.data.onboardingDone)
        {
            StartCoroutine(OnboardingProcess());
        }
        else
        {
            Destroy(this);
        }
    }

    IEnumerator OnboardingProcess()
    {
        inGameEventChannel.ToggleIslandClickEvent();

        yield return new WaitForSeconds(1f);

        if (!zeroStepStarted)
        {
            if (IslandManager.Instance.selectedIsland)
            {
                IslandManager.Instance.PretendUnSelectIsland();
            }

            Taptic.Light();

            IslandManager.Instance.PretendUnSelectIsland();

            screen.SetActive(true);

            DOVirtual.Float(20f, 3f, 1f, (floatValue) =>
            {
                mask.localScale = Vector3.one * floatValue;
            })
                .OnStart(() =>
                {
                    //inGameEventChannel.ToggleIslandClickEvent();
                    CameraController.Instance.LockAndFocus(secondIsland.transform.position);
                    mask.position = CameraController.Instance.cam.WorldToScreenPoint(firstIsland.transform.position);
                })
                .OnComplete(() =>
                {
                    //handParent.SetPositionAndRotation(handRef_1.position, handRef_1.rotation);
                    //handParent.gameObject.SetActive(true);
                    handUnlockButton.SetActive(true);
                    zeroStepStarted = true;
                });
        }
    }

    private void OnIslandClick(IslandController island)
    {
        if (island == firstIsland)
        {
            if (firstStepStarted && !firstStepCompleted && !selectedIsland)
            {
                Taptic.Light();
                selectedIsland = island;
                IslandManager.Instance.PretendOnIslandClick(island);

                mask.DOLocalMoveY(255f, .5f)
                    .OnStart(() => handFirstIslandSelect.SetActive(false))
                    .OnComplete(() =>
                    {
                        handFirstIslandUpgrade.SetActive(true);
                        //handParent.SetPositionAndRotation(handRef_2.position, handRef_2.rotation);

                        //handParent.gameObject.SetActive(true);
                    });
            }
        }
        else if (island == secondIsland)
        {
            if (secondStepStarted && !secondStepCompleted && !selectedIsland)
            {
                Taptic.Light();
                selectedIsland = island;
                IslandManager.Instance.PretendOnIslandClick(island);

                mask.DOLocalMoveY(250f, .5f)
                    .OnStart(() => handSecondIslandSelect.SetActive(false))
                    .OnComplete(() =>
                    {
                        handSecondIslandUpgrade.SetActive(true);
                        //handParent.position = handRef_2.position;
                        //handParent.rotation = handRef_2.rotation;

                        //handParent.gameObject.SetActive(true);
                        secondStepCompleted = true;
                    });
            }
        }
    }

    private void OnUnlockButtonClick(IslandController island)
    {
        if (zeroStepStarted && !zeroStepCompleted && !selectedIsland)
        {
            selectedIsland = island;
            IslandManager.Instance.PretendOnUnlockButtonClick(island);

            Sequence sequence = DOTween.Sequence();

            Tween moveTween = mask.DOLocalMoveY(430, .5f)
                //.OnStart(() => handParent.gameObject.SetActive(false))
                .OnComplete(() =>
                {
                    //handParent.SetPositionAndRotation(handRef_3.position, handRef_3.rotation);

                    //handParent.gameObject.SetActive(true);
                });

            Tween scaleTween = DOVirtual.Float(3f, 3.25f, .5f, (floatValue) =>
            {
                mask.localScale = Vector3.one * floatValue;
            });

            sequence.Join(moveTween).Join(scaleTween);
        }
    }

    private void OnIslandUnlocked(IslandController island)
    {
        if (zeroStepStarted && !zeroStepCompleted && selectedIsland && selectedIsland == island)
        {
            DOVirtual.Float(3.25f, 20f, 1f, (floatValue) =>
            {
                mask.localScale = Vector3.one * floatValue;
            })
                    //.OnStart(() => handParent.gameObject.SetActive(false))
                    .OnComplete(() =>
                    {
                        Vector3 maskLocalPos = mask.localPosition;
                        maskLocalPos.y = -475f;
                        mask.localPosition = maskLocalPos;

                        inGameEventChannel.ToggleIslandClickEvent();

                        screen.SetActive(false);

                        GameManager.Instance.Resume();
                        selectedIsland = null;

                        IslandManager.Instance.PretendUnSelectIsland();
                        CameraController.Instance.enabled = true;
                        zeroStepCompleted = true;
                    });
        }
    }

    private void OnIslandUpgraded(IslandController island)
    {
        if (firstStepStarted && !firstStepCompleted)
        {
            if (island == firstIsland || island == secondIsland)
            {
                DOVirtual.Float(3f, 20f, 1f, (floatValue) =>
                {
                    mask.localScale = Vector3.one * floatValue;
                })
                    .OnStart(() => handFirstIslandUpgrade.SetActive(false))
                    .OnComplete(() =>
                    {
                        Vector3 maskLocalPos = mask.localPosition;
                        maskLocalPos.y = -475f;
                        mask.localPosition = maskLocalPos;

                        inGameEventChannel.ToggleIslandClickEvent();

                        screen.SetActive(false);

                        GameManager.Instance.Resume();
                        selectedIsland = null;

                        IslandManager.Instance.PretendUnSelectIsland();
                        CameraController.Instance.enabled = true;
                        firstStepCompleted = true;
                    });
            }
        }

        if (secondStepCompleted)
        {
            if (island == firstIsland || island == secondIsland)
            {
                DOVirtual.Float(3f, 20f, 1f, (floatValue) =>
                {
                    mask.localScale = Vector3.one * floatValue;
                })
                    .OnStart(() => handSecondIslandUpgrade.SetActive(false))
                    .OnComplete(() =>
                    {
                        Vector3 maskLocalPos = mask.localPosition;
                        maskLocalPos.y = -475f;
                        mask.localPosition = maskLocalPos;

                        inGameEventChannel.ToggleIslandClickEvent();

                        screen.SetActive(false);

                        GameManager.Instance.Resume();
                        selectedIsland = null;

                        IslandManager.Instance.PretendUnSelectIsland();
                        CameraController.Instance.enabled = true;
                        JSONDataManager.Instance.data.islands.Add(IslandData.Build(island));
                        JSONDataManager.Instance.data.onboardingDone = true;
                        Destroy(this);
                    });
            }
        }
    }

    private void OnMoneyUpdated(float amount)
    {
        if (GameManager.Instance.currentMoney >= 10 && !firstStepStarted)
        {
            firstStepStarted = true;

            //IslandManager.Instance.PretendUnSelectIsland();

            screen.SetActive(true);

            DOVirtual.Float(20f, 3f, 1f, (floatValue) =>
            {
                mask.localScale = Vector3.one * floatValue;
            })
                .OnStart(() =>
                {
                    inGameEventChannel.ToggleIslandClickEvent();
                    IslandManager.Instance.PretendUnSelectIsland();
                    CameraController.Instance.LockAndFocus(firstIsland.transform.position);

                    Vector3 maskLocalPos = mask.localPosition;
                    maskLocalPos.y = -300f;
                    mask.localPosition = maskLocalPos;
                })
                .OnComplete(() =>
                {
                    if (!selectedIsland)
                    {
                        handFirstIslandSelect.SetActive(true);
                        //handParent.SetPositionAndRotation(handRef_1.position, handRef_1.rotation);
                        //handParent.gameObject.SetActive(true);
                    }
                });
        }

        if (GameManager.Instance.currentMoney >= 20 && firstStepCompleted && !secondStepStarted)
        {
            secondStepStarted = true;

            //IslandManager.Instance.PretendUnSelectIsland();

            screen.SetActive(true);

            DOVirtual.Float(20f, 3f, 1f, (floatValue) =>
            {
                mask.localScale = Vector3.one * floatValue;
            })
                .OnStart(() =>
                {
                    inGameEventChannel.ToggleIslandClickEvent();
                    IslandManager.Instance.PretendUnSelectIsland();
                    CameraController.Instance.LockAndFocus(secondIsland.transform.position);

                    Vector3 maskLocalPos = mask.localPosition;
                    maskLocalPos.y = -250f;
                    mask.localPosition = maskLocalPos;
                })
                .OnComplete(() =>
                {
                    if (!selectedIsland)
                    {
                        handSecondIslandSelect.SetActive(true);
                        //handParent.SetPositionAndRotation(handRef_1.position, handRef_1.rotation);
                        //handParent.gameObject.SetActive(true);
                    }
                });
        }
    }
}
