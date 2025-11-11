using UnityEngine;
using UnityEngine.UI;

public class TicTacToe : MonoBehaviour
{
    [SerializeField] private Button[] buttons;
    [SerializeField] private GameObject[] buttonsX;
    [SerializeField] private GameObject[] buttonsO;
    [SerializeField] private int[] buttonsNumbers;

    private bool _gameActive;
    private bool _firstPlayer;
    private int _movesCount;
    
    private int _1PlayerScore;
    private int _2PlayerScore;
    
    [SerializeField] private Text _1PlayerScoreText;
    [SerializeField] private Text _2PlayerScoreText;

    private readonly int[][] _winConditions = {
        new[] {0, 1, 2}, 
        new[] {3, 4, 5},
        new[] {6, 7, 8},
        new[] {0, 3, 6},
        new[] {1, 4, 7},
        new[] {2, 5, 8},
        new[] {0, 4, 8},
        new[] {2, 4, 6}
    };

    private void Start()
    {
        NewGame();
    }

    private void NewGame()
    {
        _1PlayerScoreText.text = _1PlayerScore.ToString();
        _2PlayerScoreText.text = _2PlayerScore.ToString();
        
        _firstPlayer = true;
        _gameActive = true;
        _movesCount = 0;
        Time.timeScale = 1;
        
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].enabled = true;
            buttonsX[i].SetActive(false);
            buttonsO[i].SetActive(false);
            buttonsNumbers[i] = 0;
        }
    }

    public void ChangeButton(int buttonNumber)
    {
        if (!_gameActive || !buttons[buttonNumber].enabled) return;

        if (_firstPlayer)
        {
            MakeMove(buttonNumber, 1, buttonsX[buttonNumber]);
        
            if (CheckWin(1))
            {
                Debug.Log("Игрок_1 победил!");
                _1PlayerScore++;
                NewGame();
                return;
            }

            if (_movesCount >= 9)
            {
                Debug.Log("Ничья!");
                NewGame();
                return;
            }
            
            _firstPlayer = false;
        }
        else
        {
            MakeMove(buttonNumber, 2, buttonsO[buttonNumber]);
        
            if (CheckWin(2))
            {
                Debug.Log("Игрок_2 победил!");
                _2PlayerScore++;
                NewGame();
                return;
            }

            if (_movesCount >= 9)
            {
                Debug.Log("Ничья!");
                NewGame();
                return;
            }
            
            _firstPlayer = true;
        }
    }

    private void MakeMove(int cell, int player, GameObject symbol)
    {
        buttons[cell].enabled = false;
        symbol.SetActive(true);
        buttonsNumbers[cell] = player;
        _movesCount++;
    }

    private bool CheckWin(int player)
    {
        foreach (var condition in _winConditions)
        {
            if (buttonsNumbers[condition[0]] == player &&
                buttonsNumbers[condition[1]] == player &&
                buttonsNumbers[condition[2]] == player)
            {
                return true;
            }
        }
        return false;
    }
}