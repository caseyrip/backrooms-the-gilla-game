using UnityEngine;

namespace Gilla
{
    public sealed class HideSpot : MonoBehaviour
    {
        private PlayerController occupant;
        void Awake() { gameObject.AddComponent<BoxCollider>().isTrigger = true; }
        void Update()
        {
            if (MobileControls.Instance == null) return;
            if (MobileControls.Instance.InteractPressed)
            {
                var player = FindObjectOfType<PlayerController>();
                if (player && Vector3.Distance(player.transform.position, transform.position) < 2f)
                {
                    occupant = occupant == null ? player : null;
                    player.SetHidden(occupant != null);
                }
            }
        }
    }
}
