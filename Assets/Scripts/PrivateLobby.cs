using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

namespace Gilla
{
    public sealed class PrivateLobby : MonoBehaviour
    {
        public const int MaxPlayers = 8;
        private UnityTransport transport;

        void Awake()
        {
            transport = gameObject.AddComponent<UnityTransport>();
            transport.SetConnectionData("127.0.0.1", 7777);
            if (NetworkManager.Singleton == null)
            {
                var net = new GameObject("NetworkManager").AddComponent<NetworkManager>();
                net.NetworkConfig = new NetworkConfig { MaxReceiveEventsPerTickRate = 128 }; 
                net.NetworkConfig.NetworkTransport = transport;
            }
        }

        public void Host(string code)
        {
            transport.SetConnectionData("0.0.0.0", 7777);
            if (NetworkManager.Singleton.StartHost()) Debug.Log("Hosted lobby " + code);
        }

        public void Join(string code)
        {
            transport.SetConnectionData("127.0.0.1", 7777);
            if (NetworkManager.Singleton.StartClient()) Debug.Log("Joining lobby " + code);
        }
    }
}
