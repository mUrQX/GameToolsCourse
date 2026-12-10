using UnityEngine;
using System;
public class GameSession : MonoBehaviour
{
    public int maxHealth=100, requiredScore=3;
    public float levelDuration=90;
    public int Health { get; private set; }
    public int Score { get; private set; }
    public float Remaining { get; private set; }
    public bool Ended { get; private set; }
    public bool Won { get; private set; }
    public event Action Changed;
    public event Action Finished;
    void Awake(){Health=maxHealth;Remaining=levelDuration;Time.timeScale=1;}
    void Update(){if(Ended || Time.timeScale==0)return;Remaining=Mathf.Max(0,Remaining-Time.deltaTime);Changed?.Invoke();if(Remaining<=0)Finish(false);}
    public void AddScore(int value){if(Ended)return;Score+=value;Changed?.Invoke();if(Score>=requiredScore)Finish(true);}
    public void ApplyDamage(int value){if(Ended)return;Health=Mathf.Max(0,Health-value);Changed?.Invoke();if(Health==0)Finish(false);}
    void Finish(bool win){Ended=true;Won=win;Changed?.Invoke();Finished?.Invoke();Debug.Log(win?"Victory":"Defeat");}
}
