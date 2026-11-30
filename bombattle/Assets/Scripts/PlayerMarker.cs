using UnityEngine;
using Unity.Netcode;
namespace Bombattle
{
    public sealed class PlayerMarker : NetworkBehaviour
    {
        [SerializeField] float markerSize = 40;
        void OnGUI()
        {
            if (!IsSpawned || Camera.main == null) return;
            Vector3 p = Camera.main.WorldToScreenPoint(transform.position);
            if (p.z <= 0) return;
            Color previous = GUI.color;
            GUI.color = IsOwner ? Color.green : Color.yellow;
            GUI.Box(new Rect(p.x-markerSize/2, Screen.height-p.y-markerSize/2, markerSize, markerSize), "P"+OwnerClientId);
            GUI.color = previous;
        }
    }
}
