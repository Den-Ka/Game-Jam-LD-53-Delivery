using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResourcesUI : MonoBehaviour
{
    [SerializeField] private ResourceStock _stock;
    [SerializeField] private ResourceType _type;

    [SerializeField] private TextMeshProUGUI _name;
    [SerializeField] private TextMeshProUGUI _count;

    public int minColor;

    private void Start()
    {
        Resources res;

        if (_stock == ResourceStock.Player)
        {
            res = GameManager.Instance.PlayerResources;
        }
        else
        {
            res = GameManager.Instance.ColonyResources;
        }
        UpdateName();
        GameManager.LanguageChanged += UpdateName;

        _count.text = res.GetValue(_type).ToString() + Resources.GetTextIcon(_type);
        res.OnResourceChanged += UpdateResource;
        res.OnResourceNotEnough += NotEnoughResource;
    }

    private void UpdateName()
    {
        _name.text = Resources.GetName(_type);
    }
    private void UpdateResource(ResourceType type, int count)
    {
        if(type == _type)
        {
            if (count > minColor)
            {

                _count.color = Color.white;
            }
            else
            {
                _count.color = Color.Lerp(Color.red, Color.white, (float)count / minColor);
            }
            _count.text = count.ToString() + Resources.GetTextIcon(_type);
            StartCoroutine(Size(0.2f, 1.8f));
        }
    }
    private void NotEnoughResource(ResourceType type)
    {
        if (type == _type)
        {
            StartCoroutine(Size(0.7f, 2.2f));
        }
    }

    IEnumerator Size(float time, float scaleFactor)
    {
        float timer = 0;
        _count.fontStyle = FontStyles.Bold;
        while (timer < time)
        {
            timer += Time.deltaTime;
            _count.transform.localScale = Vector2.Lerp(Vector2.one * scaleFactor, Vector2.one, timer/time);
            yield return null;
        }
        _count.transform.localScale = Vector2.one;
        _count.fontStyle = FontStyles.Normal;
    }

}
