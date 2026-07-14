
using UnityEngine;
using System.Collections;

public class NaturalSpeechMotion : MonoBehaviour
{
    public Transform head, head2, left, left2, right, right2, leftw,rightw;
    public Quaternion offsetL, offsetR;
    public int order1,order2,order3;
    public int a, b, c;
    public float o1,o2,o3;

    private void Start()
    {
        head.localPosition = head2.position + new Vector3(0,0.1f,0);
        offsetL = Quaternion.Inverse(left2.rotation);
        offsetR = Quaternion.Inverse(right2.rotation);
    }
    private void Update()
    {
        leftw.localPosition = left2.position;
        rightw.localPosition = right2.position;
        //head.localPosition = head2.position;
        left.localPosition = left2.position;
        Vector3 temp = (left2.rotation * offsetL).eulerAngles;
        left.localRotation = Quaternion.Euler(temp[order1]+a, temp[order2]+b, temp[order3]+c);
        left.localPosition += left.localRotation * new Vector3(o1, o2, o3);
        right.localPosition = right2.position;
        Vector3 temp2 = (right2.rotation * offsetR).eulerAngles;
        right.localRotation = Quaternion.Euler(temp[order1] + a, temp[order2] + b, temp[order3] + c);
        right.localPosition += right.localRotation * new Vector3(-o1, o2, o3);
    }
}