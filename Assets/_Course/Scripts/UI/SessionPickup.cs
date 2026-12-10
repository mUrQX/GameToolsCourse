using UnityEngine;
public class SessionPickup : MonoBehaviour
{
    public GameSession session;
    public int value=1;
    public AudioSource effect;
    bool collected;
    void OnTriggerEnter(Collider other){if(collected||!other.CompareTag("Player"))return;collected=true;if(effect!=null){effect.transform.position=transform.position;effect.PlayOneShot(effect.clip);}session.AddScore(value);gameObject.SetActive(false);}
}
