using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnitUI : MonoBehaviour
{
    [SerializeField] private Image _portrait;
    [SerializeField] private Slider _health;

    [SerializeField] private Sprite _defaultPortrait;

    private BattleUnit _unit;

    public void SetUnit(BattleUnit unit)
    {
        if (_unit == unit) return;

        if (_unit != null)
        {
            _unit.HealthChange -= UpdateHealthBar;
            _unit = null;

            _portrait.sprite = _defaultPortrait;
            _health.gameObject.SetActive(false);
        }

        if (unit != null)
        {
            _unit = unit;

            _health.maxValue = unit.BaseHealth;
            _health.minValue = 0;
            _health.value = unit.Health;

            unit.HealthChange += UpdateHealthBar;

            _portrait.sprite = unit.Portrait;
            _health.gameObject.SetActive(true);
        }
    }

    private void UpdateHealthBar(int current)
    {
        _health.value = current;
    }
}
