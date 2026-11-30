#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

namespace Bombattle.Editor
{
    // Execute uma vez pelo menu Tools > Bombattle > Configurar Rede.
    // Componentes permanecem visiveis e editaveis na Hierarchy/Inspector.
    public static class BombattleNetworkSetup
    {
        private const string ScenePath = "Assets/Scenes/SampleScene.unity";

        [MenuItem("Tools/Bombattle/Configurar Rede")]
        public static void Configure()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject root = GameObject.Find("NetworkManager");
            if (root == null)
                root = new GameObject("NetworkManager");

            NetworkManager manager = root.GetComponent<NetworkManager>();
            if (manager == null)
                manager = root.AddComponent<NetworkManager>();

            UnityTransport transport = root.GetComponent<UnityTransport>();
            if (transport == null)
                transport = root.AddComponent<UnityTransport>();

            manager.NetworkConfig.NetworkTransport = transport;
            manager.NetworkConfig.ConnectionApproval = true;
            manager.NetworkConfig.EnableSceneManagement = true;
            manager.NetworkConfig.TickRate = 30;
            EditorUtility.SetDirty(root);
            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(transport);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Bombattle] NetworkManager e UnityTransport configurados. PlayerPrefab sera adicionado na etapa de personagens.");
        }
    }
}
#endif
