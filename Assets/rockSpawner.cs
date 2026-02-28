using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class rockSpawner : MonoBehaviour
{
    float distanceFromLastRock = 0;
    float lastRockPos = 0;
    public Transform Player;
    public List<GameObject> rockList;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        distanceFromLastRock = -Player.position.y - lastRockPos;
        if(distanceFromLastRock > 300)
        {
            //spawn new rock
            float randomPos = Random.Range(-130f, 130f);
            float randomRot = Random.Range(0, 360);
            float randomScale = Random.Range(1, 4);
            int randomRock = Random.Range(0, 3);

            Vector3 newPos = new Vector3(randomPos, Player.position.y - 500, 0);
            Vector3 newScale = new Vector3(randomScale, randomScale, 1);
            Quaternion newRot = Quaternion.Euler(0,0, randomRot);
            Instantiate(rockList[randomRock], newPos, newRot);
            lastRockPos = -Player.position.y;
        }
    }
}
