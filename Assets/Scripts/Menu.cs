using UnityEngine;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject[] gameScreens;

    public void ChooseGameScreen(int gameIndex)
    {
        foreach (var game in gameScreens)
        {
            game.SetActive(false);
        }
        
        gameScreens[gameIndex].SetActive(true);
        gameObject.SetActive(false);
    }
}