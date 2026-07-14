using System;
using WebSocketSharp;
using WebSocketSharp.Server;
using UnityEngine;

public class WebSocketServerUnity : MonoBehaviour
{
    private WebSocketServer server;
    public static string latestMessage = "";
    public static int timestamp = 0;
    void Start()
    {
        // Create the WebSocket server at port 8080
        server = new WebSocketServer("ws://localhost:8080");
        // Add a service for client connections
        server.AddWebSocketService<ChatBehavior>("/chat");

        // Start the server
        server.Start();
        Debug.Log("WebSocket server started at ws://localhost:8080/chat");
    }

    void OnApplicationQuit()
    {
        if (server != null)
        {
            server.Stop();
            Debug.Log("WebSocket server stopped.");
        }
    }

    // WebSocket behavior for handling client connections and messages
    private class ChatBehavior : WebSocketBehavior
    {
        protected override void OnMessage(MessageEventArgs e)
        {
            Debug.Log("Received from client: " + e.Data);
            
            Send("Echo: " + e.Data); // Echo the received message
            latestMessage = e.Data;
            timestamp++;
            //receivedMessage(e.Data);
        }

        protected override void OnOpen()
        {
            Debug.Log("Client connected: ...");
        }

        protected override void OnClose(CloseEventArgs e)
        {
            Debug.Log("Client disconnected: " + e.Reason);
        }
    }
}
