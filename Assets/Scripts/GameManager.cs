
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    [SerializeField] private float spawnTime = 2;
    public static GameManager instance { get; private set; }

    private bool isGameOver = false;
    private bool isOver = false;
    private float timer;
    private int Score = 0;

    private void Awake()    // Remember thisssss
    {
        if (instance == null)
        {
            instance = this; 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        enemies[FindEnemy()].SetActive(true);
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if(timer < 0)
        {
            int index = FindEnemy();

            GameObject obj = enemies[index];
            obj.transform.position = new Vector2(Random.Range(-9, 9), 10);
            obj.GetComponent<Enemy>().SetActive();
            timer = spawnTime;
        }          
    }

    private int FindEnemy()
    {
        for (int i = 0; i < enemies.Length ; i++)
        {
            if (!enemies[i].activeInHierarchy)
            {

                return i;
            }
           
        }
        return 0;
    }

    public int GetScore()
    {
        return Score;
    }

    public void SetScore(int point)
    {
        Score += point;
    }

    public void SetOver(bool value)
    {
        isOver = value;
    }

    public bool IsOver()
    {
        return isOver ;
    }


}
