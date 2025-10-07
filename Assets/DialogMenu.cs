using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogMenu : MonoBehaviour
{
    private const int _maxOptions = 4;

    public TextMeshProUGUI Message;
    public GameObject OptionsContainer;
    public Button[] OptionButtons = new Button[_maxOptions];

    private readonly Option _defaultCloseOption = new Option { TextEn = "Ok.", TextRu = "Îê." };

    private GameEvent _currentEvent;

    private void Start()
    {
        GameManager.LanguageChanged += () => { SetEvent(_currentEvent); };
    }

    public void SetEvent(GameEvent gameEvent)
    {
        _currentEvent = gameEvent;
        SetMessage(gameEvent.Message);
        SetOptions(gameEvent.Options);
    }

    private void SetMessage(string msg)
    {
        Message.text = msg;
    }

    private void SetOptions(List<Option> options)
    {
        if(options == null || options.Count == 0)
        {
            options.Add(_defaultCloseOption);
        }

        for (int i = 0; i < _maxOptions; i++)
        {
            if (i < options.Count)
            {
                Option option = options[i];
                Debug.Log($"{OptionButtons[i]} - {i}" );
                OptionButtons[i].gameObject.SetActive(true);
                OptionButtons[i].GetComponentInChildren<TextMeshProUGUI>(true).text = option.GetText();

                OptionButtons[i].onClick.RemoveAllListeners();
                
                OptionButtons[i].onClick.AddListener(() => {
                    GameManager.Instance.CloseDialog();
                    option.Activate();
                });

                OptionButtons[i].interactable = option.CheckForRequiredResources();
            }
            else
            {
                OptionButtons[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnEnable()
    {
        GameManager.Instance.BlockControl(this);
    }
    private void OnDisable()
    {
        GameManager.Instance.ReleaseControl(this);
    }
}
