# BOMBATTLE

Unity 6000.5.5f1, Netcode 2.13.3, Transport 2.6.0.

Etapa 2: abra SampleScene, Play. Host hospeda; clientes informam IPv4 do host (ipconfig) e conectam. UDP 7777, mesma LAN. Limite 3 incluindo host. NetworkManager, LanLobby e SpawnPoints salvos na cena; Player prefab com NetworkObject e NetworkTransform. Marcadores e menu de teste usam OnGUI temporariamente; interface Canvas e movimento ficam para etapas posteriores. Permita UDP 7777 no firewall privado. Teste em tres instancias/builds; compilacao nao validada no editor.
