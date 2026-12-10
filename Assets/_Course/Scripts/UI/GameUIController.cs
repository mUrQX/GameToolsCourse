using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
public class GameUIController : MonoBehaviour
{
    public GameSession session;
    public PlayerInput input;
    public TMP_Text scoreText, healthText, timerText, resultTitle, finalScoreText;
    public Slider healthSlider;
    public GameObject pausePanel, endPanel;
    public Button resumeButton, restartButton;
    void OnEnable(){session.Changed+=Refresh;session.Finished+=OnFinished;}
    void OnDisable(){session.Changed-=Refresh;session.Finished-=OnFinished;Time.timeScale=1;}
    void Start(){Refresh();}
    void Refresh(){scoreText.text="Score: "+session.Score+" / "+session.requiredScore;healthSlider.value=session.Health;healthText.text=session.Health+" / "+session.maxHealth;int t=Mathf.CeilToInt(session.Remaining);timerText.text=$"{t/60:00}:{t%60:00}";}
    void Select(Button b){if(EventSystem.current!=null){EventSystem.current.SetSelectedGameObject(null);EventSystem.current.SetSelectedGameObject(b.gameObject);}}
    public void OnPause(InputAction.CallbackContext c){if(c.performed&&!session.Ended){if(pausePanel.activeSelf)ResumeGame();else Pause();}}
    public void OnCancel(InputAction.CallbackContext c){if(c.performed&&pausePanel.activeSelf&&!session.Ended)ResumeGame();}
    public void Pause(){if(session.Ended)return;Time.timeScale=0;pausePanel.SetActive(true);input.SwitchCurrentActionMap("UI");Select(resumeButton);}
    public void ResumeGame(){if(session.Ended)return;pausePanel.SetActive(false);Time.timeScale=1;input.SwitchCurrentActionMap("Gameplay");EventSystem.current.SetSelectedGameObject(null);}
    void OnFinished(){pausePanel.SetActive(false);endPanel.SetActive(true);resultTitle.text=session.Won?"Victory":"Defeat";finalScoreText.text="Final score: "+session.Score;Time.timeScale=0;input.SwitchCurrentActionMap("UI");Select(restartButton);}
}
