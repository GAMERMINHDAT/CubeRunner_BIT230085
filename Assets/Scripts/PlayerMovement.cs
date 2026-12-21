using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

#if UNITY_ANDROID
        // Nghieng may trai/phai dieu khien truc X, nghieng truoc/sau dieu khien truc Y
        h += Input.acceleration.x;
        v += Input.acceleration.y;
#endif

        Vector2 move = new Vector2(h, v) * speed * Time.deltaTime;
        rb.MovePosition(rb.position + move);

        if (h != 0 || v != 0)
            Debug.Log("Player dang di chuyen: " + move);
    }
}
