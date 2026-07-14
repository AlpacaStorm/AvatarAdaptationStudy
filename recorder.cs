using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Oculus.Avatar2;
using Unity.Collections;
using UnityEngine;
using static Oculus.Avatar2.CAPI;
using StreamLOD = Oculus.Avatar2.OvrAvatarEntity.StreamLOD;

public class AvatarInputRecorder : RemoteLoopbackManagerBase
{
    [Serializable]
    private class SerializablePacket
    {
        public byte[] data;
        public uint dataByteCount;
    }

    private class SamplePacketData : PacketData, IDisposable
    {
        public NativeArray<byte> data;
        public UInt32 dataByteCount;

        ~SamplePacketData() => Dispose(false);

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (data.IsCreated)
                data.Dispose();
            data = default;
        }

        public SamplePacketData Clone()
        {
            SamplePacketData copy = new SamplePacketData();
            copy.data = new NativeArray<byte>((int)dataByteCount, Allocator.Persistent);
            NativeArray<byte>.Copy(data, copy.data, (int)dataByteCount);
            copy.dataByteCount = dataByteCount;
            return copy;
        }
    }

    private bool isRecording = false;
    private bool isPlayingBack = false;
    private float playbackTimer = 0f;
    public float playbackInterval = 0.033f; // ~30 FPS

    private List<SamplePacketData> recordedPackets = new();
    private int playbackIndex = 0;

    private const string savePath = "avatar_record.dat";

    public void StartRecording()
    {
        Debug.Log("start recording");
        isRecording = true;
        isPlayingBack = false;
        recordedPackets.Clear();
    }

    public void StopRecording()
    {
        Debug.Log("stop recording");
        isRecording = false;
        //SaveRecordingToFile();
        StartPlayback();
    }

    public void StartPlayback()
    {
        //LoadRecordingFromFile();
        if (recordedPackets.Count == 0) return;
        isPlayingBack = true;
        playbackIndex = 0;
        playbackTimer = 0f;
    }

    public void StopPlayback()
    {
        isPlayingBack = false;
    }

    private void SaveRecordingToFile()
    {
        Debug.Log("start saving...{recordedPackets.Count}");
        var serializableList = new List<SerializablePacket>();
        foreach (var packet in recordedPackets)
        {
            SerializablePacket sp = new SerializablePacket
            {
                data = packet.data.ToArray(),
                dataByteCount = packet.dataByteCount
            };
            serializableList.Add(sp);
        }

        using FileStream fs = new FileStream(savePath, FileMode.Create);
        BinaryFormatter formatter = new BinaryFormatter();
        formatter.Serialize(fs, serializableList);
    }

    private void LoadRecordingFromFile()
    {
        if (!File.Exists(savePath)) return;

        using FileStream fs = new FileStream(savePath, FileMode.Open);
        BinaryFormatter formatter = new BinaryFormatter();
        var serializableList = formatter.Deserialize(fs) as List<SerializablePacket>;

        recordedPackets.Clear();
        foreach (var sp in serializableList)
        {
            var packet = new SamplePacketData();
            packet.data = new NativeArray<byte>(sp.data.Length, Allocator.Persistent);
            packet.data.CopyFrom(sp.data);
            packet.dataByteCount = sp.dataByteCount;
            recordedPackets.Add(packet);
        }
    }

    protected override PacketData GeneratePacketData(OvrAvatarEntity entity, StreamLOD lod)
    {
        SamplePacketData packet = FetchPacketFromPool() as SamplePacketData ?? new SamplePacketData();
        packet.Retain();

        packet.dataByteCount = entity.RecordStreamData_AutoBuffer(lod, ref packet.data);
        Debug.Assert(packet.dataByteCount > 0);

        if (isRecording)
        {
            recordedPackets.Add(packet.Clone()); // store a deep copy for playback
            ProcessPacketData(targetEntity, packet);
        }

        return packet;
    }

    protected override void ProcessPacketData(OvrAvatarEntity entity, PacketData packet)
    {
        var samplePacket = packet as SamplePacketData;
        if (samplePacket != null)
        {
            var dataSlice = samplePacket.data.Slice(0, (int)samplePacket.dataByteCount);
            entity.ApplyStreamData(in dataSlice);
        }
        else
        {
            Debug.LogError("Invalid packet format");
        }
    }

    private void Update()
    {
        if (!isPlayingBack || recordedPackets.Count == 0) return;
        
        //playbackTimer += Time.deltaTime;
        //if (playbackTimer >= playbackInterval)
        //{
            
            Debug.Log("playback..." + playbackIndex.ToString() + "/" + recordedPackets.Count.ToString());
            //playbackTimer -= playbackInterval;
            recordedPackets[playbackIndex].Retain();
            ProcessPacketData(targetEntity, recordedPackets[playbackIndex]);
            playbackIndex++;

            if (playbackIndex >= recordedPackets.Count)
            {
                playbackIndex = 0; // Loop playback
                
            }
        //}
    }


    public OvrAvatarEntity targetEntity; // Assign in Inspector
}
