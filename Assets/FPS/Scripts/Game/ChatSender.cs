using System.Net;
using UnityEngine;

namespace Unity.FPS.Game
{
    public class ChatSender : MonoBehaviour
    {
        private CustomOnlineConnector m_NetworkConnector;

        private void Awake()
        {
            m_NetworkConnector = FindObjectOfType<CustomOnlineConnector>();
            
            if (m_NetworkConnector == null)
            {
                Debug.LogError("ChatSender requires CustomOnlineConnector in the scene");
                enabled = false;
                return;
            }
        }

        private void OnEnable()
        {
            if (m_NetworkConnector == null) return;
            
            // Subscribe to network events
            m_NetworkConnector.OnMessageReceivedHost += HandleHostMessage;
            m_NetworkConnector.OnMessageReceivedClient += HandleClientMessage;
        }

        private void OnDisable()
        {
            if (m_NetworkConnector == null) return;
            
            // Unsubscribe from network events
            m_NetworkConnector.OnMessageReceivedHost -= HandleHostMessage;
            m_NetworkConnector.OnMessageReceivedClient -= HandleClientMessage;
        }

        /// <summary>
        /// Client sends a chat message to the host
        /// </summary>
        public void SendChatToHost(string message)
        {
            if (m_NetworkConnector == null || m_NetworkConnector.IsHost)
            {
                Debug.LogWarning("Only clients can send chat to host");
                return;
            }

            m_NetworkConnector.SendToServer($"CHAT:{message}");
        }

        /// <summary>
        /// Host broadcasts a chat message to all clients
        /// </summary>
        public void BroadcastChat(string message)
        {
            if (m_NetworkConnector == null || !m_NetworkConnector.IsHost)
            {
                Debug.LogWarning("Only host can broadcast chat");
                return;
            }

            m_NetworkConnector.BroadcastToClients($"CHAT_FROM_HOST:{message}");
        }

        private void HandleHostMessage(string message, IPEndPoint sender)
        {
            if (message.StartsWith("CHAT:"))
            {
                string chatMessage = message.Substring(5);
                Debug.Log($"[CHAT - HOST] {sender}: {chatMessage}");
                
                // Host broadcasts to all clients
                BroadcastChat(chatMessage);
            }
        }

        private void HandleClientMessage(string message, IPEndPoint sender)
        {
            if (message.StartsWith("CHAT_FROM_HOST:"))
            {
                string chatMessage = message.Substring(15);
                Debug.Log($"[CHAT - CLIENT] Host: {chatMessage}");
            }
        }
    }
}
