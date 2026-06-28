using UnityEngine;

public class Move_Fish : MonoBehaviour
{
    public float speed = 5f;
    public Rigidbody rb;

    void Start()
    {
        rb.velocity = new Vector3(0, 0, speed);
    }
}