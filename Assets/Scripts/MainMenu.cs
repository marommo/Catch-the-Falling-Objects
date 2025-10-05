using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // כאן תשימי את שם הסצנה של המשחק שלך
        SceneManager.LoadScene("SampleScene");
    }
}
