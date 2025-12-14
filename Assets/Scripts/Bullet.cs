
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private AudioClip destroyAudio;

    private Rigidbody2D rb;
    private bool hit;
    private float lifeTime;

    // Start is called before the first frame update
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
  
    // Update is called once per frame
    void Update()
    {
        if (hit) return;
        else
        {
            rb.velocity = Vector2.up * speed;         

            lifeTime += Time.deltaTime;
            if (lifeTime > 2) gameObject.SetActive(false);
        }             
    }

    public void SetAct()
    {
        hit = false;
        lifeTime = 0;
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Enemies") && collision != null)
        {
            hit = true;
            SoundManager.instance.PlayAudio(destroyAudio);
            gameObject.SetActive(false);
            GameManager.instance.SetScore(1);
        }
    }
  
}
