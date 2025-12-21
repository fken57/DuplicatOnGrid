using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class PlanetMove : MonoBehaviour
{
    public GameObject[] planet;
    public GameObject[] nabula;
    [Tooltip("惑星スピード")]
    public float planet_speed = 0.1f;
    [Tooltip("星雲スピード")]
    public float nabula_speed = 0.05f;
    private Vector3[] planetMovePosition;
    private Vector3[] nabulaMovePosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        planetMovePosition = new Vector3[planet.Length];
        nabulaMovePosition = new Vector3[nabula.Length];
        for(int i = 0; i < planet.Length; i++)
        {
            planetMovePosition[i] = moveRandomPosition();
        }
        nabulaMovePosition = new Vector3[nabula.Length];
        for(int i = 0; i < nabula.Length; i++)
        {
            nabulaMovePosition[i] = moveRandomPosition();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        for(int i = 0; i < planet.Length; i++)
        {
            if(planetMovePosition[i] == planet[i].transform.position)
            {
                planetMovePosition[i] = moveRandomPosition();
            }
            planetMovePosition[i].z = 90;
            planet[i].transform.position = Vector3.MoveTowards(planet[i].transform.position, planetMovePosition[i], planet_speed *     Time.deltaTime);
        }
        for(int i = 0; i < nabula.Length; i++)
        {
            if(nabulaMovePosition[i] == nabula[i].transform.position)
            {
                nabulaMovePosition[i] = moveRandomPosition();
            }
            nabulaMovePosition[i].z = 7120;
            nabula[i].transform.position = Vector3.MoveTowards(nabula[i].transform.position, nabulaMovePosition[i], nabula_speed *     Time.deltaTime);
        }
    }
    private Vector3 moveRandomPosition()  // 目的地を生成、xとyのポジションをランダムに値を取得 
    {
    Vector3 randomPosi = new Vector3(Random.Range(-10, 10), Random.Range(-6, 6), 5);
    return randomPosi;
    }
}
