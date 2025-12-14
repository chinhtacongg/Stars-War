
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private GameObject[] bullet;
    [SerializeField] private Transform shootingPoint;
    [SerializeField] private AudioClip fireAudio;

    // Update is called once per frame
    void Update()
    {
        //counter -=  Time.deltaTime;
        if (Input.GetMouseButtonDown(0))
        {
            Shoting();            
        }
    }

    private void Shoting()
    {
        int index = FindBullet();
        GameObject obj = bullet[index];
        obj.transform.position = shootingPoint.position;
        obj.GetComponent<Bullet>().SetAct();
        SoundManager.instance.PlayAudio(fireAudio);
        
    }
    private int FindBullet()
    {
        for (int i = 0; i < bullet.Length; i++)
        {
            if (!bullet[i].activeInHierarchy)
            {
                return i;
            }
        }
        return 0;
    }

}
