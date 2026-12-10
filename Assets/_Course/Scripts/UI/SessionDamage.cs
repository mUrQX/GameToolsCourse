using UnityEngine;
public class SessionDamage : MonoBehaviour
{
    public GameSession session;
    public int damage=10;
    public float cooldown=.5f;
    float nextHit;
    void OnTriggerEnter(Collider other)=>Hit(other);
    void OnTriggerStay(Collider other)=>Hit(other);
    void Hit(Collider other){if(!other.CompareTag("Player")||Time.time<nextHit)return;nextHit=Time.time+cooldown;session.ApplyDamage(damage);}
}
