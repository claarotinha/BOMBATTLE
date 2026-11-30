using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

namespace Bombattle
{
    public sealed class LanLobby : MonoBehaviour
    {
        [SerializeField] NetworkManager manager;
        [SerializeField] UnityTransport transport;
        [SerializeField, Range(1,3)] int maxPlayers = 3;
        [SerializeField] string address = "127.0.0.1";
        [SerializeField] ushort port = 7777;
        [SerializeField] Transform[] spawnPoints;
        readonly Dictionary<ulong,int> slots = new();
        string status = "Aguardando conexao";
        void Awake()
        {
            manager.NetworkConfig.ConnectionApproval = true;
            manager.ConnectionApprovalCallback += Approve;
            manager.OnClientDisconnectCallback += Disconnected;
            manager.OnClientConnectedCallback += Connected;
        }
        void OnDestroy()
        {
            if (!manager) return;
            manager.ConnectionApprovalCallback -= Approve;
            manager.OnClientDisconnectCallback -= Disconnected;
            manager.OnClientConnectedCallback -= Connected;
        }
        void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            int slot = -1;
            for (int i = 0; i < Mathf.Min(maxPlayers, spawnPoints.Length); i++)
                if (!slots.ContainsValue(i)) { slot = i; break; }
            response.Approved = slot >= 0;
            response.CreatePlayerObject = response.Approved;
            response.Pending = false;
            if (slot < 0) { response.Reason = "Sala cheia"; return; }
            slots[request.ClientNetworkId] = slot;
            response.Position = spawnPoints[slot].position;
            response.Rotation = Quaternion.identity;
        }
        void Connected(ulong id) { if (id == manager.LocalClientId) status = "Conectado"; }
        void Disconnected(ulong id)
        {
            slots.Remove(id);
            if (id == manager.LocalClientId) status = string.IsNullOrEmpty(manager.DisconnectReason) ? "Desconectado" : manager.DisconnectReason;
        }
        public void Host()
        {
            if (manager.IsListening) return;
            slots.Clear();
            transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");
            status = manager.StartHost() ? "Host iniciado" : "Falha ao iniciar host";
        }
        public void Join()
        {
            if (manager.IsListening) return;
            if (!System.Net.IPAddress.TryParse(address.Trim(), out var ip) || ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork) { status = "Informe um IPv4 valido"; return; }
            transport.SetConnectionData(address.Trim(), port);
            status = manager.StartClient() ? "Conectando..." : "Falha ao conectar";
        }
        public void Leave() { manager.Shutdown(); slots.Clear(); status = "Desconectado"; }
        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(12,12,280,230), GUI.skin.box);
            GUILayout.Label("BOMBATTLE | LAN");
            GUILayout.Label(status);
            if (!manager.IsListening)
            {
                GUILayout.Label("IPv4 do host");
                address = GUILayout.TextField(address, 45);
                if (GUILayout.Button("Hospedar")) Host();
                if (GUILayout.Button("Conectar")) Join();
            }
            else
            {
                GUILayout.Label(manager.IsHost ? "Host | " + manager.ConnectedClients.Count + "/" + maxPlayers : "Cliente");
                if (GUILayout.Button("Sair")) Leave();
            }
            GUILayout.EndArea();
        }
    }
}
