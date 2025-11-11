using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Timer : MonoBehaviour
{
    [SerializeField] private Text timerText;
    [SerializeField] private Text firstPlayerTimeText;
    [SerializeField] private Text secondPlayerTimeText;
    [SerializeField] private GameObject firstPlayerWinObject;
    [SerializeField] private GameObject secondPlayerWinObject;
    [SerializeField] private GameObject[] uiElements;
    
    private bool _firstPlayerStop;
    private bool _secondPlayerStop;
    private bool _firstPlayerEnded;
    private bool _secondPlayerEnded;
    
    private int _seconds;
    private int _miliSeconds;
    private int _firstSeconds;
    private int _firstMiliSeconds;
    private int _secondSeconds;
    private int _secondMiliSeconds;
    private float _firstPlayerTime;
    private float _secondPlayerTime;
    private int _firstPlayerSeconds;
    private int _firstPlayerMiliSeconds;
    private int _secondPlayerSeconds;
    private int _secondPlayerMiliSeconds;
    
    [SerializeField] private Text timerStart;

    private void Start()
    {
        NewGame();
    }

    private void NewGame()
    {
        StartCoroutine(StartTimer());
        _firstPlayerStop = true;
        _secondPlayerStop = true;
        _firstPlayerEnded = false;
        _secondPlayerEnded = false;
        
        _firstPlayerTime = 0;
        _secondPlayerTime = 0;
        
        _seconds = Random.Range(0, 20);
        _miliSeconds = Random.Range(0, 99);
        timerText.text = $"{_seconds:00}:{_miliSeconds:00}";
        firstPlayerTimeText.text = "";
        secondPlayerTimeText.text = "";
        
        foreach (var ui in uiElements)
        {
            ui.SetActive(false);
        }
        
        firstPlayerWinObject.SetActive(false);
        secondPlayerWinObject.SetActive(false);
        
    }

    public void Return()
    {
        NewGame();
    }

    private void Update()
    {
        if (!_firstPlayerStop)
        {
            _firstPlayerTime += Time.deltaTime;
        }
        if (!_secondPlayerStop)
        {
            _secondPlayerTime += Time.deltaTime;
        }
    }

    private void WinChecker()
    {
        if (_firstPlayerEnded && _secondPlayerEnded)
        {
            if (_firstSeconds < _secondSeconds)
            {
                firstPlayerWinObject.SetActive(true);
                secondPlayerWinObject.SetActive(false);
                foreach (var ui in uiElements)
                {
                    ui.SetActive(true);
                }
            }
            else if (_firstSeconds > _secondSeconds)
            {
                secondPlayerWinObject.SetActive(true);
                firstPlayerWinObject.SetActive(false);
                foreach (var ui in uiElements)
                {
                    ui.SetActive(true);
                }
            }
            else
            {
                if (_firstPlayerSeconds >= _seconds)
                {
                    if (_firstMiliSeconds < _secondMiliSeconds)
                    {
                        firstPlayerWinObject.SetActive(true);
                        secondPlayerWinObject.SetActive(false);
                        foreach (var ui in uiElements)
                        {
                            ui.SetActive(true);
                        }
                    }
                    if (_firstMiliSeconds > _secondMiliSeconds)
                    {
                        secondPlayerWinObject.SetActive(true);
                        firstPlayerWinObject.SetActive(false);
                        foreach (var ui in uiElements)
                        {
                            ui.SetActive(true);
                        }
                    }
                    else
                    {
                        foreach (var ui in uiElements)
                        {
                            ui.SetActive(true);
                        }
                    }
                }
                else
                {
                    if (_firstMiliSeconds > _secondMiliSeconds)
                    {
                        firstPlayerWinObject.SetActive(true);
                        secondPlayerWinObject.SetActive(false);
                        foreach (var ui in uiElements)
                        {
                            ui.SetActive(true);
                        }
                    }
                    if (_firstMiliSeconds < _secondMiliSeconds)
                    {
                        secondPlayerWinObject.SetActive(true);
                        firstPlayerWinObject.SetActive(false);
                        foreach (var ui in uiElements)
                        {
                            ui.SetActive(true);
                        }
                    }
                    else
                    {
                        foreach (var ui in uiElements)
                        {
                            ui.SetActive(true);
                        }
                    }
                }
            }
        }
    }

    public void StopFirst()
    {
        _firstPlayerStop = true;
        
        _firstPlayerSeconds = (int)_firstPlayerTime;
        _firstPlayerMiliSeconds = (int)(_firstPlayerTime * 100) % 100;
        firstPlayerTimeText.text = $"{_firstPlayerSeconds:00}:{_firstPlayerMiliSeconds:00}";
        
        if (_seconds - _firstPlayerSeconds < 0)
        {
            _firstSeconds = (_seconds - _firstPlayerSeconds) * -1;
        }
        else
        {
            _firstSeconds = _seconds - _firstPlayerSeconds;
        }
        
        if (_miliSeconds - _firstPlayerMiliSeconds < 0)
        {
            _firstMiliSeconds = (_miliSeconds - _firstPlayerMiliSeconds) * -1;
            _firstPlayerEnded = true;
        }
        else
        {
            _firstMiliSeconds = _miliSeconds - _firstPlayerMiliSeconds;
            _firstPlayerEnded = true;
        }
        WinChecker();
    }
    
    public void StopSecond()
    {
        _secondPlayerStop = true;
        
        _secondPlayerSeconds = (int)_secondPlayerTime;
        _secondPlayerMiliSeconds = (int)(_secondPlayerTime * 100) % 100;
        secondPlayerTimeText.text = $"{_secondPlayerSeconds:00}:{_secondPlayerMiliSeconds:00}";
        
        if (_seconds - _secondPlayerSeconds < 0)
        {
            _secondSeconds = (_seconds - _secondPlayerSeconds) * -1;
        }
        else
        {
            _secondSeconds = _seconds - _secondPlayerSeconds;
        }
        
        if (_miliSeconds - _secondPlayerMiliSeconds < 0)
        {
            _secondMiliSeconds = (_miliSeconds - _secondPlayerMiliSeconds) * -1;
            _secondPlayerEnded = true;
        }
        else
        {
            _secondMiliSeconds = _miliSeconds - _secondPlayerMiliSeconds;
            _secondPlayerEnded = true;
        }
        WinChecker();
    }

    IEnumerator StartTimer()
    {
        timerStart.text = "3";
        yield return new WaitForSeconds(1);
        timerStart.text = "2";
        yield return new WaitForSeconds(1);
        timerStart.text = "1";
        yield return new WaitForSeconds(1);
        timerStart.text = "";
        _firstPlayerStop = false;
        _secondPlayerStop = false;
    }
}