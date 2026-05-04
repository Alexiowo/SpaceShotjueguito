using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;

    void Start()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Record: " + highScore;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene"); // 👈 cambia si tu escena tiene otro nombre
    }

    public void ExitGame()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}