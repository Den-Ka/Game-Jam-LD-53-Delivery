using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class SquadUI : MonoBehaviour
{

    [SerializeField] bool _showEmptyUnits = true;

    private Squad _squad;
    private UnitUI[] _units;

    private void Awake()
    {
        _units = GetComponentsInChildren<UnitUI>();
    }

    public void SetSquad(Squad squad)
    {
        if (_squad == squad) return;

        if (_squad != null)
        {
            _squad.SquadChanged -= UpdateSquad;
            _squad.SquadDestroyed -= RemoveSquad;
            _squad = null;
            gameObject.SetActive(false);
        }

        if(squad != null)
        {
            _squad = squad;
            _squad.SquadChanged += UpdateSquad;
            _squad.SquadDestroyed += RemoveSquad;
            gameObject.SetActive(true);

            UpdateSquad();
        }
    }

    private void UpdateSquad()
    {
        for (int i = 0; i < _units.Length; i++)
        {
            if (i < _squad.Size)
            {
                _units[i].SetUnit(_squad.Members[i]);
                _units[i].gameObject.SetActive(true);
            }
            else
            {
                _units[i].SetUnit(null);
                _units[i].gameObject.SetActive(_showEmptyUnits);
            }
        }
    }
    private void RemoveSquad()
    {
        SetSquad(null);
    }

}
