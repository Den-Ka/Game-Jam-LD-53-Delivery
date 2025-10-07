using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerSquad : Squad
{
    public BattleUnit PlayerUnit;
    [SerializeField] private AudioClip AudioEmpty;

    private void Awake()
    {
        TryToAddMember(PlayerUnit);
    }

    protected override int GetNextAttackId(Squad squad, int LastId)
    {
        return squad.Size - 1;
    }
    public override IEnumerator AttackSquad(Squad squad)
    {
        int attackNext = squad.Size - 1;

        bool soundShot = false;
        

        foreach (var unit in Members)
        {
            if (GameManager.Instance.PlayerResources.Take(ResourceType.Ammo, 1) > 0)
            {
                if (!soundShot)
                {
                    _audioSource.PlayOneShot(AudioShot);
                    soundShot = true;
                }
                unit.Attack(squad.Members[attackNext]);
                attackNext = GetNextAttackId(squad, attackNext);
                if (attackNext < 0) //All dead
                {
                    break;
                }
            }
            else
            {
                _audioSource.PlayOneShot(AudioEmpty);
                break;
            }
        }

        yield return new WaitForSeconds(AttackSquadTime);
    }
}
