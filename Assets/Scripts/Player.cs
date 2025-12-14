
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed;
    private float horizontalInput;

    // Update is called once per frame
    void Update()
    {

        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.right * speed * horizontalInput * Time.deltaTime);

        // gioi han player khong cho ra khoi man hinh
        float clampedX = Mathf.Clamp(transform.position.x, -9.5f, 9.5f);
        transform.position = new Vector2(clampedX, transform.position.y);
    }

}
