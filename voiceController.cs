using Photon.Pun;
using Photon.Realtime;
using Photon.Voice.Unity;
using UnityEngine;

public class VoiceConnectionManager : MonoBehaviourPunCallbacks
{
    [Header("Settings")]
    public string roomName = "VoiceRoom";
    public byte maxPlayers;

    [Header("Voice Components")]
    public VoiceConnection voiceConnection;
    public Recorder recorder;
    void Start()
    {
        ConnectToPhoton();
        voiceConnection.Client.AddCallbackTarget(this);
        voiceConnection.ConnectUsingSettings();
    }
    public void joinVoiceChat()
    {
        var p = new EnterRoomParams();
        p.RoomName = roomName;
        voiceConnection.Client.OpJoinOrCreateRoom(p);
    }
    public void ConnectToPhoton()
    {
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
            Debug.Log("Connecting to Photon...");
        }
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Photon Master");
        PhotonNetwork.JoinOrCreateRoom(roomName, new RoomOptions { MaxPlayers = maxPlayers }, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined Photon Room");

        // Connect Photon Voice (will auto join voice room if setup properly)
        if (!voiceConnection.Client.InRoom)
        {
            if(!voiceConnection.ConnectUsingSettings()) Debug.Log("Voice room connection fail?");
        }

        // ½T«O Recorder ±Ò¥Î
        if (recorder != null)
        {
            recorder.TransmitEnabled = true;
            recorder.DebugEchoMode = false;
            Debug.Log("Recorder started");
        }
        else
        {
            Debug.LogWarning("Recorder is not assigned");
        }
    }
    void Update()
    {
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning("Disconnected from Photon: " + cause);
    }
}