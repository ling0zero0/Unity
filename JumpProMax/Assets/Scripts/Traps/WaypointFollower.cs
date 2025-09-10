using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//移动平台，路径设置
public class WaypointFollower : MonoBehaviour
{
    [SerializeField] private GameObject[] waypoints;//路径点
    private int currentWaypointInsex = 0;//当前路径点索引
    [SerializeField] private float speed = 2f;

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(waypoints[currentWaypointInsex].transform.position, transform.position) < 0.1f)
        {
            currentWaypointInsex++;
            if (currentWaypointInsex >= waypoints.Length)
            {
                currentWaypointInsex = 0;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, waypoints[currentWaypointInsex].transform.position, speed * Time.deltaTime);
    }



}

