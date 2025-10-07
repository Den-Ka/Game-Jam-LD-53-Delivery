using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie : BattleUnit
{
    public int Delay = 2;

    public override bool Attack(BattleUnit battleUnit)
    {
        if (Delay > 0)
        {
            Delay--;
            return false;
        }
        else
        {
            base.Attack(battleUnit);
            return true;
        }
    }
}
