using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Resources
{
    public Dictionary<ResourceType, int> Stock = new Dictionary<ResourceType, int>();
    public Action<ResourceType> OnResourceNotEnough;

    public event Action<ResourceType, int> OnResourceChanged;

    public void Set(ResourceType type, int amount)
    {
        if (amount < 0) throw new System.Exception();

        Stock[type] = amount;
        OnResourceChanged?.Invoke(type, amount);
    }

    public void Add(ResourceType type, int amount)
    {
        if (amount < 0) throw new System.Exception();

        int current = 0;
        Stock.TryGetValue(type, out current);
        current += amount;

        Stock[type] = current;
        OnResourceChanged?.Invoke(type, current);
    }
    public int Take(ResourceType type, int amount)
    {
        if(amount < 0) throw new System.Exception();

        int current = 0;
        Stock.TryGetValue(type, out current);

        if(current >= amount)
        {
            current -= amount;
            Stock[type] = current;
            OnResourceChanged?.Invoke(type, current);

            return amount;
        }
        else
        {
            Stock[type] = 0;
            OnResourceChanged?.Invoke(type, 0);
            OnResourceNotEnough?.Invoke(type);

            return current;
        }
    }
    public int GetValue(ResourceType type)
    {
        Stock.TryGetValue(type, out int value);
        return value;
    }

    public static string GetTextIcon(ResourceType type)
    {
        return $"<sprite name={type.ToString().ToLower()}>";
    }

    public static string GetName(ResourceType resType)
    {
        if (GameManager.GameLanguage == "en")
        {
            return GetNameEn(resType);
        }
        else
        {
            return GetNameRu(resType);
        }
    }
    private static string GetNameEn(ResourceType resType)
    {
        switch (resType)
        {
            case ResourceType.Food:
                return "Food";
            case ResourceType.Water:
                return "Water";
            case ResourceType.Components:
                return "Components";
            case ResourceType.Cash:
                return "Cash";
            case ResourceType.Ammo:
                return "Ammo";
            case ResourceType.Medicine:
                return "Medicine";
            case ResourceType.Honor:
                return "Honor";
            default:
                return "Null";
        }
    }
    private static string GetNameRu(ResourceType resType)
    {
        switch (resType)
        {
            case ResourceType.Food:
                return "Еда";
            case ResourceType.Water:
                return "Вода";
            case ResourceType.Components:
                return "Компоненты";
            case ResourceType.Cash:
                return "Деньги";
            case ResourceType.Ammo:
                return "Патроны";
            case ResourceType.Medicine:
                return "Аптечка";
            case ResourceType.Honor:
                return "Слава";
            default:
                return "Null";
        }
    }

}
