using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;

public class FieldController : MonoBehaviour, IIslandChildController
{
    [SerializeField] private Transform[] _slots;
    //public int index;
    public IslandController islandParent;
    public KdTree<Transform> slots { get; private set; }

    public Queue<Money> moneyQueue;

    public float spawnPeriod;
    private float nextSpawnTime;
    private float spawnStartTime;


    private Queue<StickmanController> waitingStickmenQueue;

    private void Start()
    {
        slots = new KdTree<Transform>();
        moneyQueue = new Queue<Money>();
        InitializeMoneySlots();
        waitingStickmenQueue = new Queue<StickmanController>();

        spawnPeriod = spawnPeriod == 0 ? islandParent.strategy.initialMoneyPopCooldown : spawnPeriod;
        nextSpawnTime += spawnPeriod;
    }

    private void LateUpdate()
    {
        if (waitingStickmenQueue.TryPeek(out StickmanController _) && moneyQueue.TryPeek(out Money _))
        {
            Money money = moneyQueue.Dequeue();
            StickmanController stickman = waitingStickmenQueue.Dequeue();

            stickman.SetTargetMoney(money);
            stickman.MoveTo(GetSlotPosition(money.transform.parent));
        }
    }

    private void FixedUpdate()
    {
        HandleMoneySpawn();
    }

    public void InitializeMoneySlots()
    {
        foreach (Transform slot in /*transform.Find("Slots")*/_slots)
        {
            slots.Add(slot);
        }
    }

    private void HandleMoneySpawn()
    {
        if (nextSpawnTime <= spawnStartTime)
        {
            nextSpawnTime += spawnPeriod;

            Transform slot = slots.Find((slot) => slot.childCount == 0);

            if (slot != null)
            {
                GameObject moneyGO = ObjectPooler.Instance.SpawnFromPool("money", slot.position, Quaternion.identity, false);

                if (moneyGO)
                {
                    Money money = moneyGO.GetComponent<Money>();

                    money.transform.parent = slot;

                    money.transform.DORewind();
                    Sequence sequence = DOTween.Sequence();

                    Tween moveTween = money.transform.DOLocalMoveY(.302f, .25f).SetEase(Ease.InExpo);

                    Vector3 localRotation = money.transform.localRotation.eulerAngles;
                    localRotation.z += 90f;
                    money.transform.localRotation = Quaternion.Euler(localRotation);
                    localRotation.z -= 90f;

                    Tween rotationTween = money.transform.DOLocalRotate(localRotation, .25f);

                    Vector3 punch = new Vector3(money.transform.localScale.x * .2f, money.transform.localScale.y * 1.5f, money.transform.localScale.z);
                    Tween scaleTween = money.transform
                        .DOPunchScale(punch, .5f, elasticity: .05f, vibrato: 15);

                    Vector3 particleSpawnPosition = money.transform.position;
                    particleSpawnPosition.y += 1f;
                    GameObject popParticleGO = ObjectPooler.Instance.SpawnFromPool("moneyPopParticle", particleSpawnPosition, Quaternion.identity, instantEnqueue: true);
                    ParticleSystem popParticle = popParticleGO.GetComponent<ParticleSystem>();

                    sequence.Join(moveTween).Join(rotationTween).Join(scaleTween)
                        .OnStart(() =>
                        {
                            popParticle.Play();
                            money.gameObject.SetActive(true);
                        })
                        .OnComplete(() =>
                        {
                            popParticle.gameObject.SetActive(false);
                            money.EnableCollider();
                            moneyQueue.Enqueue(money);

                            //if (waitingStickmenQueue.TryDequeue(out StickmanController stickman))
                            //{
                            //    stickman.SetTargetMoney(money);
                            //    stickman.MoveTo(GetSlotPosition(money.transform.parent));
                            //}
                        });
                }
            }
        }

        spawnStartTime += Time.deltaTime;
    }

    private void MakeStickmanWait(StickmanController stickman)
    {
        stickman.WaitBeforeMove(transform.parent.position);
        waitingStickmenQueue.Enqueue(stickman);
    }

    public void OnStickmanEnter(Collider other, StickmanController stickman)
    {
        slots.UpdatePositions();

        if (stickman.currentMoneyTarget != null)
        {
            return;
        }

        MakeStickmanWait(stickman);

        //Transform targetSlot = slots
        //    .FindAll(slot => slot.childCount != 0 && !slot.GetComponentInChildren<Money>().isTargeted)
        //    .FindClosest(stickman.transform.position);

        //if (targetSlot == null || waitingStickmenQueue.Count != 0)
        //{
        //    MakeStickmanWait(stickman);
        //    return;
        //}

        //Money targetMoney = targetSlot.GetComponentInChildren<Money>();

        //stickman.SetTargetMoney(targetMoney);
        //stickman.MoveTo(GetSlotPosition(targetSlot));
    }

    public void Upgrade()
    {
        if (spawnPeriod - (spawnPeriod * islandParent.strategy.cooldownReductionRatePerLevel) < islandParent.strategy.minMoneyPopCooldown)
        {
            spawnPeriod = islandParent.strategy.minMoneyPopCooldown;
        }
        else
        {
            spawnPeriod -= spawnPeriod * islandParent.strategy.cooldownReductionRatePerLevel;
        }

        islandParent.upgradePrice = GenerateNextUpgradePrice();
        islandParent.level++;
    }

    public int GenerateNextUpgradePrice()
    {
        return islandParent.upgradePrice + islandParent.strategy.fieldUpgradeIncreaseAmount;
    }

    private Vector3 GetSlotPosition(Transform slot)
    {
        Vector3 position = slot.position;
        //position.y += 1f;

        return position;
    }
}
