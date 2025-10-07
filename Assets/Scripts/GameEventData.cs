using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Game Event", menuName = "Game Event", order = 0)]
public class GameEventData : ScriptableObject
{
    public GameEvent Initial;

    public void Activate()
    {
        Initial.Activate();
    }
}
