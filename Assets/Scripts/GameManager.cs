using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Space]
    public WorldMap Map;
    public Vector2Int StartPoint;
    [Space]
    public DialogMenu dialog;
    public TextMeshProUGUI DaysLeftTextCount;
    public TextMeshProUGUI DaysLeftTextName;
    public SquadUI PlayerSquadUI;
    public SquadUI EnemySquadUI;
    public Button LanguageButtonRu;
    public Button LanguageButtonEn;
    public Slider MusicSlider;
    public Slider SoundsSlider;
    public AudioMixer Mixer;
    public AudioSource UIButtonSound;
    [Space]
    private int DaysPast = 0;
    private int DaysLeft = 111;
    [Space]
    public Resources PlayerResources = new Resources();
    public Resources ColonyResources = new Resources();
    [Space]
    public PlayerSquad PlayerSquad;
    public MapCell CurrentCell;
    [Space]
    public static string GameLanguage = "en";
    public static event Action LanguageChanged;
    
    public bool PlayerCanControl { get; private set; } = true;
    private List<object> _blockControl = new List<object>();

    public float time = 5;
    private void Awake()
    {
        Time.timeScale = time;
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            throw new System.Exception();
        }

        LanguageButtonRu.onClick.AddListener(() => { SwitchLanguage("ru"); });
        LanguageButtonEn.onClick.AddListener(() => { SwitchLanguage("en"); });
    }

    private void ChangeSoundsVolume(float volume)
    {
        Mixer.SetFloat("SoundsVolume", Mathf.Log10(volume) * 20);
    }
    private void ChangeMusicVolume(float volume)
    {
        Mixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
    }

    public void PlayButtonSound()
    {
        UIButtonSound.PlayOneShot(UIButtonSound.clip);
    }

    private void Start()
    {
        MusicSlider.onValueChanged.AddListener((volume) => { ChangeMusicVolume(volume); });
        SoundsSlider.onValueChanged.AddListener((volume) => { ChangeSoundsVolume(volume); });

        MusicSlider.minValue = 0.000001f;
        SoundsSlider.minValue = 0.000001f;

        MusicSlider.maxValue = 1f;
        SoundsSlider.maxValue = 0.8f;

        MusicSlider.value = 0.5f;
        SoundsSlider.value = 0.4f;

        OpenDialog(false);

        Map.SetCurrentCell(StartPoint.x, StartPoint.y);
        CurrentCell = Map.GetCellAt(StartPoint.x, StartPoint.y);
        PlayerSquad.SetToCell(CurrentCell);

        ColonyResources.Add(ResourceType.Food, 250);
        ColonyResources.Add(ResourceType.Water, 250);

        PlayerResources.Add(ResourceType.Food, 10);
        PlayerResources.Add(ResourceType.Water, 10);
        PlayerResources.Add(ResourceType.Ammo, 10);
        PlayerResources.Add(ResourceType.Medicine, 5);
        PlayerResources.Add(ResourceType.Components, 20);
        PlayerResources.Add(ResourceType.Cash, 400);

        PlayerSquadUI.SetSquad(PlayerSquad);

        LanguageChanged += SetDaysName;
        SetDaysName();
        DaysLeftTextCount.text = $"{DaysLeft} <sprite name=time>";

        GameEvent start = new GameEvent()
        {
            MessageEn = "Our scientific colony has made a historic breakthrough and developed the world's first antidote for the zombie virus." +
            " The fate of humanity now rests in your hands. You must make your way to the largest surviving city, but time is of the essence" +
            $" - you have only {DaysLeft} days. Additionally, you need to find a way to deliver additional resources to our colony so that we can" +
            " continue our work. Remember that your safety on the road is also of utmost importance.",

            MessageRu = "Наша научная колония совершила исторический прорыв и разработала первый в мире образец противоядия от зомби-вируса." +
            " Судьба всего человечества теперь в ваших руках. Вам предстоит добраться до крупнейшего города, который остался в живых, но не " +
            $"теряйте времени - у вас всего {DaysLeft} дней. Также требуется найти способ доставки дополнительных ресурсов в нашу колонию, чтобы мы " +
            "могли продолжить работу. Помните, что ваша безопасность в дороге также крайне важна.",

            Options =
            {
                new Option()
                {
                    TextEn = "Accept the mission.",
                    TextRu = "Принять миссию.",
                }
            }
        };
        ShowDialog(start);
    }

    public static void SwitchLanguage(string lang)
    {
        GameLanguage = lang;
        LanguageChanged?.Invoke();
    }

    private void SetDaysName()
    {
        if (GameLanguage == "en")
        {
            DaysLeftTextName.text = "Days left";
        }
        else
        {
            DaysLeftTextName.text = "Осталось дней";
        }
    }

    public void BlockControl(object obj)
    {
        if (_blockControl.Contains(obj)) return;

        _blockControl.Add(obj);
        AllowPlayerControl(false);
    }
    public void ReleaseControl(object obj)
    {
        _blockControl.Remove(obj);
        if(_blockControl.Count == 0)
        {
            AllowPlayerControl(true);
        }
    }
    private void AllowPlayerControl(bool allow)
    {
        PlayerCanControl = allow;
    }

    public void ShowDialog(GameEvent gameEvent)
    {
        OpenDialog(true);
        dialog.SetEvent(gameEvent);

    }
    public void CloseDialog()
    {
        OpenDialog(false);
    }
    public void OpenDialog(bool open)
    {
        dialog.gameObject.SetActive(open);
    }

    public void PlayerMoveToCell(MapCell cell)
    {
        if (cell == null || cell == CurrentCell) return;

        CurrentCell = cell;
        PlayerSquad.MoveTo(cell);
        Map.SetCurrentCell(cell.X, cell.Y);
    }

    public void PassDay()
    {
        DaysLeft--;
        DaysPast++;

        if( DaysLeft > 15 )
        {
            DaysLeftTextCount.color = Color.white;
        }
        else
        {
            DaysLeftTextCount.color = Color.Lerp(Color.red, Color.white, DaysLeft / 15f);
        }

        DaysLeftTextCount.text = $"{DaysLeft} <sprite name=time>";

        if (ColonyResources.Take(ResourceType.Food, 5) == 0
        || ColonyResources.Take(ResourceType.Water, 5) == 0
        || DaysLeft < 0)
        {
            string gameOverTextEn = "Your scientific base has depleted its resources and couldn't withstand the zombie attack.\nIt's over...";
            string gameOverTextRu = "Запасы вашей научной базы иссякли, и она не смогла устоять перед нападением зомби.\nЭто конец...";

            GameOver(gameOverTextEn, gameOverTextRu);
        }

        if (PlayerResources.Take(ResourceType.Food, 1) == 0
         || PlayerResources.Take(ResourceType.Water, 1) == 0)
        {
            string gameOverTextEn = "Your survival supplies have run out, and you have become an unprotected victim of the zombies.\nIt's over...";
            string gameOverTextRu = "Ваши запасы на выживание иссякли, и вы стали беззащитной жертвой зомби..\nЭто конец...";

            GameOver(gameOverTextEn, gameOverTextRu);
        }
    }

    public void GameOver(string textEn, string textRu)
    {
        GameEvent gameOverDialog = new GameEvent()
        {
            MessageEn = textEn,
            MessageRu = textRu,
            Options =
            {
                new Option
                {
                    TextEn = "Restart",
                    TextRu = "С начала",
                    Action = () =>
                    {
                        SceneManager.LoadScene(0);
                    }
                }
            }
        };

        ShowDialog(gameOverDialog);
    }
}
