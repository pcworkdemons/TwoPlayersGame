using UnityEngine;
using Random = UnityEngine.Random;

public class GenerateMemory : MonoBehaviour
{
    public bool[] placeChange;
    [SerializeField] private GameObject[] cards;
    [SerializeField] private GameObject[] cardsCheck;
    [SerializeField] private GameObject[] places;
    public int currentPlace;
    
    private void Start()
    {
        currentPlace = 0;
        Generate();
    }
    
    public void Generate()
    {
        if (currentPlace != places.Length)
        {
            var random = Random.Range(0, placeChange.Length);

            if (placeChange[random])
            {
                Generate();
            }
            else
            {
                cards[currentPlace].transform.position = places[random].transform.position;
                cardsCheck[currentPlace].transform.position = places[random].transform.position;
                placeChange[random] = true;
                currentPlace++;
                Generate();
            }
        }
    }
}