using UnityEngine;
public class YetiScript : MonoBehaviour
{
    [SerializeField] private float speed = 5f;   // how fast to slide forward
    [SerializeField] private float spin = 90f;  // max deg/sec of random spin

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

    }

    private void Update()
    {
        // 1) move forward a bit each frame (world units/second) – per exercise
        rb.linearVelocity += Vector3.forward * speed * Time.deltaTime;

        // 2) add a small random Y rotation each frame – per exercise
        float dir = Random.Range(-1f, 1f);
        transform.Rotate(Vector3.up, dir * spin * Time.deltaTime, Space.Self);
    }
}