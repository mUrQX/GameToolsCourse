using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class FastBodyLaunch : MonoBehaviour
{
    [SerializeField] private float testSpeed=30f;
    private void Start(){GetComponent<Rigidbody>().linearVelocity=transform.forward*testSpeed;}
}
