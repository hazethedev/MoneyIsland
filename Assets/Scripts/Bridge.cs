using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;

public class Bridge : MonoBehaviour
{
    public int id;
    public bool isActive;

    [SerializeField] private List<Transform> woodStairs;

    public List<int> islandIDs;

    private Sequence stairsSequence;

    private void Start()
    {
        if (isActive)
        {
            Animate();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman))
        {
            Collider coll = GetComponent<Collider>();
            Vector3 closestPoint = coll.ClosestPointOnBounds(stickman.transform.position);

            float animLifeTime = 1.25f;
            float timePosition = 0f;
            int index = 0;

            if (stairsSequence == null)
            {
                stairsSequence = DOTween.Sequence();
                woodStairs.ForEach(wood => wood.DORewind());
                if (woodStairs[0].InverseTransformPoint(closestPoint).x > 0)
                {
                    for (int i = 0; i < woodStairs.Count; i++)
                    {
                        Transform wood = woodStairs[i];
                        Tween moveTween = wood.DOPunchPosition(Vector3.one * -.2f, animLifeTime, 3, 2)
                            .SetEase(Ease.OutElastic);

                        timePosition = animLifeTime * ((float)index++ / woodStairs.Count);

                        stairsSequence.Insert(timePosition, moveTween);
                    }
                }
                else
                {
                    for (int i = woodStairs.Count - 1; i > -1; i--)
                    {
                        Transform wood = woodStairs[i];
                        Tween moveTween = wood.DOPunchPosition(Vector3.one * -.2f, animLifeTime, 3, 2)
                            .SetEase(Ease.OutElastic);

                        timePosition = animLifeTime * ((float)index++ / woodStairs.Count);

                        stairsSequence.Insert(timePosition, moveTween);
                    }
                }

                stairsSequence.OnComplete(() => stairsSequence = null);
            }
        }
    }

    public void Build()
    {
        Animate().OnStart(() => transform.gameObject.SetActive(true));
    }

    private Tween Animate()
    {
        float animLifeTime = .5f;
        float timePosition = .0f;
        int index = 0;

        Sequence sequence = DOTween.Sequence();

        foreach (Transform wood in woodStairs)
        {
            float initPosY = wood.localPosition.y;
            Vector3 initLocalRot = wood.localRotation.eulerAngles;

            Vector3 woodLocalPos = wood.localPosition;
            woodLocalPos.y -= 1f;

            wood.localPosition = woodLocalPos;

            Vector3 localRotate = wood.localRotation.eulerAngles;
            localRotate.x -= 15f;

            wood.localRotation = Quaternion.Euler(localRotate);

            Tween moveTween = wood.DOLocalMoveY(initPosY, animLifeTime * 2)
                .OnStart(() => wood.gameObject.SetActive(true))
                .SetEase(Ease.OutElastic);

            Tween rotateTween = wood.DOLocalRotate(initLocalRot, animLifeTime)
                .SetEase(Ease.OutElastic);

            timePosition = animLifeTime * ((float)index++ / woodStairs.Count);

            sequence.Insert(timePosition, moveTween)
                .Insert(timePosition, rotateTween);
        }

        return sequence;
    }

    public bool IsBuildableFor(int islandId)
    {
        return IslandManager.Instance
            .FindIslandById(islandIDs.Find(id => id != islandId))
            .isUnlocked;
    }

    public void SenseIslands()
    {
        Vector3 size = transform.Find("NavMeshBridge").GetComponent<Renderer>().bounds.size;
        Collider[] islandColls = Physics.OverlapBox(transform.position, size);
        foreach (Collider islandColl in islandColls)
        {
            if (islandColl.TryGetComponent(out IslandController island))
            {
                islandIDs.Add(island.id);
            }
        }
    }
}
