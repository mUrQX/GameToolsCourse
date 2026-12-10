using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneNavigation : MonoBehaviour
{
    public string gameplayScene="Lab08_UI";
    public void StartGame(){Time.timeScale=1;SceneManager.LoadScene(gameplayScene);}
    public void RestartCurrent(){Time.timeScale=1;SceneManager.LoadScene(SceneManager.GetActiveScene().name);}
    public void OpenMainMenu(){Time.timeScale=1;SceneManager.LoadScene("Lab08_MainMenu");}
    public void QuitGame(){Time.timeScale=1;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
#else
        Application.Quit();
#endif
    }
}
