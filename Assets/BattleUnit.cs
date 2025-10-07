using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] private int _baseHealth = 100;
    [SerializeField] private int _attack = 25;
    [SerializeField] private int _health = 100;
    [SerializeField] private Sprite _portrait;

    public event Action<int> HealthChange;

    public int BaseHealth
    {
        get {
            return _baseHealth;
        } 
        set
        {
            _baseHealth = value;
        }
    }
    public int Health
    {
        get
        {
            return _health;
        }
        set
        {
            _health = value;
            if(_health < 0) _health = 0;
            HealthChange?.Invoke(_health);
        }
    }

    public Sprite Portrait => _portrait;

    public Squad Squad;

    public Animator Animator;

    private void Awake()
    {
        Animator = GetComponent<Animator>();
    }

    public void LookAt(Transform target)
    {
        LookAt(target.position);
    }
    public void LookAt(Vector3 pos)
    {
        transform.LookAt(pos);
    }

    public virtual bool Attack(BattleUnit battleUnit)
    {
        int damage = _attack;
        Animator.SetTrigger("Shot");
        LookAt(battleUnit.transform);

        battleUnit.Damage(damage);

        return true;
    }

    private void Damage(int damage)
    {
        Health -= damage;
        if(Health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (Squad == GameManager.Instance.PlayerSquad && GameManager.Instance.PlayerResources.Take(ResourceType.Medicine, 1) > 0)
        {
            Health = BaseHealth;
        }
        else
        {
            Animator.SetTrigger("Die");
            Squad.PlayFallSound();
            transform.parent = null;
            Squad.RemoveMember(this);
        }
    }
}