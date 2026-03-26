using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Money : MonoBehaviour
{
    public int worth;
    public bool isTargeted = false;
    public bool isCollected = false;
    public Transform smokeParticleParent;

    [SerializeField] private GameObject moneyHolded;
    [SerializeField] private GameObject moneyOnField;

    public GameObject MoneyHolded => moneyHolded;
    public GameObject MoneyOnField => moneyOnField;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman) && stickman.currentMoneyTarget && stickman.currentMoneyTarget == this)
        {
            GetComponent<Collider>().enabled = false;
            stickman.CollectMoney(this);
            isCollected = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out StickmanController stickman) && stickman.currentMoneyTarget && stickman.currentMoneyTarget == this)
        {
            GetComponent<Collider>().enabled = false;
            stickman.CollectMoney(this);
            isCollected = true;
        }
    }

    public void Switch()
    {
        moneyOnField.SetActive(false);
        moneyHolded.SetActive(true);
    }

    public void SetParticleParent(Transform particleParent)
    {
        this.smokeParticleParent = particleParent;
        smokeParticleParent.parent = transform;
    }

    public Transform DetachParticleParent()
    {
        if (smokeParticleParent)
        {
            Transform particleParent = smokeParticleParent;

            smokeParticleParent.parent = null;
            smokeParticleParent = null;

            return particleParent;
        }
        else
        {
            return null;
        }
    }

    public void EnableCollider()
    {
        GetComponent<Collider>().enabled = true;
    }

    public void ResetAll()
    {
        isTargeted = false;
        isCollected = false;
        GetComponent<Collider>().enabled = false;

        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        moneyHolded.SetActive(false);
        moneyOnField.SetActive(true);
    }
}
