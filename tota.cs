using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tota : MonoBehaviour
{
    public float interval = 0.25f;      // 每次旋轉的間隔時間
    public float angle = 30f;           // 每次旋轉的角度
    public Vector3 axis = Vector3.up;   // 旋轉軸向，預設為Y軸

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            transform.Rotate(axis, angle);
            timer = 0f;
        }
    }
}
