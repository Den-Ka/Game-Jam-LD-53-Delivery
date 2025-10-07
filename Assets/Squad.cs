using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Squad : MonoBehaviour
{
    public const int MaxMembers = 5;
    [SerializeField] private int _movementSpeed = 1;
    [SerializeField] private SquadPresets _presets;

    [SerializeField] protected AudioSource _audioSource;
    [SerializeField] private AudioClip _shotClip;
    [SerializeField] private List<AudioClip> _zombieClips;
    [SerializeField] private AudioClip _fallClip;

    public AudioClip AudioShot => _shotClip;
    public AudioClip AudioZombie => _zombieClips[UnityEngine.Random.Range(0, _zombieClips.Count)];
    

    public List<BattleUnit> Members = new List<BattleUnit>();
    public int Size => Members.Count;

    private Coroutine _movementCoroutine;

    public SquadPresets DefaultPresets;
    public const float MoveToSpotsTime = 1f;
    public const float AttackSquadTime = 1f;

    public event Action SquadChanged;
    public event Action SquadDestroyed;

    public bool TryToAddMember(BattleUnit unit)
    {
        if (Size >= 5) return false;

        Members.Add(unit);
        unit.Squad = this;
        SquadChanged?.Invoke();

        return true;
    }
    public void RemoveMember(BattleUnit unit)
    {
        Members.Remove(unit);
        unit.Squad = null;
        SquadChanged?.Invoke();
    }
    public bool TryToSpawnMember(BattleUnit unit)
    {
        if(Size >= MaxMembers) return false;

        BattleUnit newUnit = Instantiate(unit, transform);
        Members.Add(newUnit);
        newUnit.Squad = this;
        SquadChanged?.Invoke();

        return true;
    }

    public void SetToCell(MapCell cell)
    {
        Vector3 pos = cell.transform.position;
        pos.y = transform.position.y;
        transform.position = pos;
    }

    internal void MoveTo(MapCell cell)
    {
        if (_movementCoroutine != null)
        {
            StopCoroutine(_movementCoroutine);
        }

        _movementCoroutine = StartCoroutine(Move(cell));
    }

    private IEnumerator Move(MapCell cell)
    {
        GameManager.Instance.BlockControl(this);

        _audioSource.Play();

        Vector3 startPos = transform.position;
        Vector3 targetPos = cell.transform.position;
        targetPos.y = startPos.y;

        foreach (BattleUnit unit in Members)
        {
            unit.LookAt(targetPos);
            unit.Animator.SetTrigger("Walk");
        }

        float timeRequired = Vector3.Distance(startPos, targetPos) / _movementSpeed;
        float time = 0;

        do
        {
            time += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, targetPos, time / timeRequired);
            yield return null;
        }
        while (time < timeRequired);

        transform.position = targetPos;
        foreach (BattleUnit unit in Members)
        {
            unit.Animator.SetTrigger("Idle");
        }
        _movementCoroutine = null;

        _audioSource.Stop();

        GameManager.Instance.PassDay();
        cell.Visit();

        GameManager.Instance.ReleaseControl(this);
    }

    public void SetDefaultPositions()
    {
        StartCoroutine(SetPositions(_presets));
    }
    public void SetDefaultPositionsQuick()
    {
        SquadPreset p = DefaultPresets.GetPresetByCount(Size);
        for (int i = 0; i < Size; i++)
        {
            Members[i].transform.position = p.Spots[i].transform.position;
        }
    }

    public IEnumerator SetPositions(SquadPresets presets)
    {
        GameManager.Instance.BlockControl(this);
        _audioSource.Play();

        SquadPreset preset = presets.GetPresetByCount(Size);
        Vector3[] start = new Vector3[Size];
        Vector3[] end = new Vector3[Size];
        for (int i = 0; i < Size; i++)
        {
            start[i] = Members[i].transform.position;
            end[i] = preset.Spots[i].transform.position;
            Members[i].Animator.SetTrigger("Walk");
        }
        float time = 0;
        do
        {
            time += Time.deltaTime;
            for (int i = 0; i < Size; i++)
            {
                Members[i].transform.position = Vector3.Lerp(start[i], end[i], time / MoveToSpotsTime);
            }
            yield return null;

        } while (time < MoveToSpotsTime);
        for (int i = 0; i < Size; i++)
        {
            Members[i].transform.position = end[i];
            Members[i].Animator.SetTrigger("Idle");
        }
        _audioSource.Stop();
        GameManager.Instance.ReleaseControl(this);
    }
    public virtual IEnumerator AttackSquad(Squad squad)
    {
        int attackNext = squad.Size - 1;

        bool shotSound = false;
        bool zombieSound = false;

        foreach (var unit in Members)
        {
            if (unit.Attack(squad.Members[attackNext]))
            {
                if (!shotSound && unit.gameObject.name.Contains("Bandit"))
                {
                    shotSound = true;
                    _audioSource.PlayOneShot(AudioShot);
                }
                if (!zombieSound && unit.gameObject.name.Contains("Zombie"))
                {
                    zombieSound = true;
                    _audioSource.PlayOneShot(AudioZombie);
                }
            }

            attackNext = GetNextAttackId(squad, attackNext);
            if (attackNext < 0) //All dead
            {
                break;
            }
        }

        yield return new WaitForSeconds(AttackSquadTime);
    }

    public void PlayFallSound()
    {
        _audioSource.PlayOneShot(_fallClip);
    }

    protected virtual int GetNextAttackId(Squad squad, int LastId)
    {
        if (squad.Size < 2) return squad.Size - 1;

        LastId--;
        if(LastId <= 0) LastId = squad.Size - 1;
        return LastId;
    }

    internal void Destroyed()
    {
        SquadDestroyed?.Invoke();
        Destroy(gameObject);
    }
}
