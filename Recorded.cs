using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TransformRecording", menuName = "Recording/TransformRecording")]
public class TransformRecording : ScriptableObject
{
    [System.Serializable]
    public class FrameData
    {
        public Vector3[] positions;
        public Quaternion[] rotations;
        public byte[] data;
        public float timestamp; // 幀的時間點
    }

    public List<FrameData> frames = new List<FrameData>();
    public AudioClip recordedAudio; // 錄下來的聲音
}