using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Memory : MonoBehaviour
{
    private int _itemOne;
    private int _itemTwo;
    private int _indexOne;
    private int _indexTwo;
    
    private int _firstPlayerPoints;
    private int _secondPlayerPoints;
    
    private bool _firstItem;
    private bool _secondItem;
    private bool _firstPlayer;
    private bool _canTurn;
    
    [SerializeField] private int[] itemsInt;
    [SerializeField] private GameObject[] item;
    [SerializeField] private GameObject[] itemCheck;
    
    [SerializeField] private Text fistPlayerPointsText;
    [SerializeField] private Text secondPlayerPointsText;
    
    [SerializeField] private GameObject firstPlayerWin;
    [SerializeField] private GameObject secondPlayerWin;
    [SerializeField] private GameObject firstPlayerTurn;
    [SerializeField] private GameObject secondPlayerTurn;
    
    [SerializeField] private GenerateMemory generateMemory;

    private void Start()
    {
        _firstItem = true;
        _firstPlayer = true;
        _canTurn = true;
    }

    public void NewGame()
    {
        for (int i = 0; i < item.Length; i++)
        {
            item[i].SetActive(true);
            itemCheck[i].SetActive(false);
            
            generateMemory.placeChange[i] = false;
        }

        firstPlayerWin.SetActive(false);
        secondPlayerWin.SetActive(false);
        _firstPlayerPoints = 0;
        _secondPlayerPoints = 0;
        
        generateMemory.currentPlace = 0;
        generateMemory.Generate();
    }

    public void Home()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
 
    public void Update()
    {
        fistPlayerPointsText.text = _firstPlayerPoints.ToString();
        secondPlayerPointsText.text = _secondPlayerPoints.ToString();

        if (_firstPlayerPoints + _secondPlayerPoints == 9)
        {
            if (_firstPlayerPoints > _secondPlayerPoints)
            {
                firstPlayerWin.SetActive(true);
            }
            else
            {
                secondPlayerWin.SetActive(true);
            }
        }

        if (_firstPlayer)
        {
            firstPlayerTurn.SetActive(true);
            secondPlayerTurn.SetActive(false);
        }
        else
        {
            firstPlayerTurn.SetActive(false);
            secondPlayerTurn.SetActive(true);
        }
    }

    public void CheckItem(int itemIndex)
    {
        StartCoroutine(CheckItems(itemIndex));
    }

    IEnumerator CheckItems(int itemIndex)
    {
        if (_firstPlayer)
        {
            if (_firstItem && _canTurn)
            {
                item[itemIndex].SetActive(false);
                itemCheck[itemIndex].SetActive(true);
                _itemOne = itemsInt[itemIndex];
                _indexOne = itemIndex;
                _firstItem = false;
                _secondItem = true;
            }
            else if (_secondItem && _canTurn)
            {
                _itemTwo = itemsInt[itemIndex];
                _indexTwo = itemIndex;
                item[itemIndex].SetActive(false);
                itemCheck[itemIndex].SetActive(true);
                if (_itemOne == _itemTwo)
                {
                    _firstPlayerPoints++;
                }
                else
                {
                    _canTurn = false;
                    yield return new WaitForSeconds(0.5f);
                    item[_indexOne].SetActive(true);
                    itemCheck[_indexOne].SetActive(false);
                    item[_indexTwo].SetActive(true);
                    itemCheck[_indexTwo].SetActive(false);
                    _itemOne = 0;
                    _itemTwo = 0;
                    _firstPlayer = false;
                    _canTurn = true;
                }

                _firstItem = true;
                _secondItem = false;
            }
        }
        else
        {
            if (_firstItem && _canTurn)
            {
                item[itemIndex].SetActive(false);
                itemCheck[itemIndex].SetActive(true);
                _itemOne = itemsInt[itemIndex];
                _indexOne = itemIndex;
                _firstItem = false;
                _secondItem = true;
            }
            else if (_secondItem && _canTurn)
            {
                _itemTwo = itemsInt[itemIndex];
                _indexTwo = itemIndex;
                item[itemIndex].SetActive(false);
                itemCheck[itemIndex].SetActive(true);
                if (_itemOne == _itemTwo)
                {
                    _secondPlayerPoints++;
                }
                else
                {
                    _canTurn = false;
                    yield return new WaitForSeconds(0.5f);
                    item[_indexOne].SetActive(true);
                    itemCheck[_indexOne].SetActive(false);
                    item[_indexTwo].SetActive(true);
                    itemCheck[_indexTwo].SetActive(false);
                    _itemOne = 0;
                    _itemTwo = 0;
                    _firstPlayer = true;
                    _canTurn = true;
                }
                _firstItem = true;
                _secondItem = false;
            }
        }
    }
}