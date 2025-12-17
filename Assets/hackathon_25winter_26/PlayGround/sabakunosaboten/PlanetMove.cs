using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class PlanetMove : MonoBehaviour
{
    public GameObject earth;
    public GameObject jupiter_fake;
    public GameObject mars;
    [Tooltip("スピード")]
    public float planet_speed = 0.1f;
    Vector3 movePosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movePosition = moveRandomPosition();
        
    }

    // Update is called once per frame
    void Update()
    {
        if(movePosition == earth.transform.position)
        {
            movePosition = moveRandomPosition();
        }
        this.earth.transform.position = Vector3.MoveTowards(earth.transform.position, movePosition, planet_speed *     Time.deltaTime);
         if(movePosition == jupiter_fake.transform.position)
        {
            movePosition = moveRandomPosition();
        }
        this.jupiter_fake.transform.position = Vector3.MoveTowards(jupiter_fake.transform.position, movePosition, planet_speed *     Time.deltaTime);
         if(movePosition == mars.transform.position)
        {
            movePosition = moveRandomPosition();
        }
        this.mars.transform.position = Vector3.MoveTowards(mars.transform.position, movePosition, planet_speed *     Time.deltaTime);
    }
    private Vector3 moveRandomPosition()  // 目的地を生成、xとyのポジションをランダムに値を取得 
    {
    Vector3 randomPosi = new Vector3(Random.Range(-10, 10), Random.Range(-6, 6), 5);
    return randomPosi;
    }
}
