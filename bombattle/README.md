# BOMBATTLE

Jogo 2D competitivo (Windows), com arena para tres jogadores em rede.

## Etapa 1 — configuracao inicial

- Projeto preexistente mantido em Unity **6000.5.5f1**, com URP 2D.
- Adicionada a dependencia **Netcode for GameObjects 2.13.3** ao `Packages/manifest.json`.
- O **Unity Transport** e fornecido como pacote principal integrado ao editor Unity 6000.5 e utilizado pelo Netcode.
- Editor automatizado para criar os componentes de rede como GameObjects reais na cena.

### Como concluir a configuracao da cena na Unity

1. Abra a pasta `bombattle` no Unity Hub usando o editor 6000.5.5f1.
2. Aguarde o Package Manager resolver o Netcode for GameObjects.
3. No menu superior, clique em **Tools > Bombattle > Configurar Rede**.
4. Abra `Assets/Scenes/SampleScene.unity` e confirme o objeto **NetworkManager** na Hierarchy.
5. No Inspector, confirme os componentes **NetworkManager** e **Unity Transport**. O transporte deve estar atribuido no NetworkConfig.

O script de configuracao e idempotente: pode ser executado novamente sem duplicar componentes. Ele salva a cena apos a configuracao.

### Proximas etapas

A etapa 1 **nao** inclui um Player Prefab, botoes de host/cliente, conexao de jogadores ou partida funcional. Esses recursos serao desenvolvidos nas etapas seguintes. A meta e tres jogadores no total (um host e dois clientes), com limite aplicado no servidor ao implementar a aprovacao das conexoes.

### Estrutura

```text
bombattle/
  Assets/
    Editor/BombattleNetworkSetup.cs
    Scenes/SampleScene.unity
  Packages/manifest.json
  ProjectSettings/ProjectVersion.txt
```
