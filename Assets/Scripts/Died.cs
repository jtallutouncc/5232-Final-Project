using UnityEngine;
using UnityEngine.SceneManagement;

public class Died : MonoBehaviour
{
    [SerializeField] private GameObject youDied;

    public void ShowYouDied()
    {
        youDied.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
