using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquadPresets : MonoBehaviour
{
    public SquadPreset[] preset = new SquadPreset[5];
    
    public SquadPreset GetPresetByCount(int count)
    {
        return preset[count - 1];
    }
}
