
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed;
    Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = Vector2.down * speed;
    }
    public void SetActive()
    {
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if( collision != null && collision.CompareTag("SceneTopLimit" ) || collision.CompareTag("Player"))
        {
            gameObject.SetActive(false);
            GameManager.instance.SetOver(true);
            
        }else if (collision != null && collision.CompareTag("Bullet"))
        {
            gameObject.SetActive(false);

        }
    }
}
