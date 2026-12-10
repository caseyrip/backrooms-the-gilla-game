using UnityEngine;

namespace Gilla
{
    public sealed class KeyPickup : MonoBehaviour
    {
        private float phase;
        void Awake()
        {
            transform.localScale = Vector3.one * 0.18f;
            var renderer = gameObject.AddComponent<MeshFilter>().mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var mr = gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(1f, 0.7f, 0.1f) };
            gameObject.AddComponent<SphereCollider>().radius = 3f;
        }
        void Update() { transform.Rotate(Vector3.up, 90f * Time.deltaTime); transform.position += Vector3.up * Mathf.Sin(Time.time + phase) * 0.0005f; }
        public void Collect(GameManager game) { game.AddKey(); Destroy(gameObject); }
    }

    public sealed class DoorExit : MonoBehaviour
    {
        void Awake()
        {
            transform.localScale = new Vector3(3f, 3f, 0.25f);
            var mr = gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.25f, 0.45f, 0.18f) };
            gameObject.AddComponent<MeshFilter>().mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            gameObject.AddComponent<BoxCollider>().isTrigger = true;
        }
        void Update()
        {
            if (GameManager.Instance == null) return;
            var players = FindObjectsOfType<PlayerController>();
            foreach (var p in players)
                if (Vector3.Distance(p.transform.position, transform.position) < 2.5f && MobileControls.Instance.InteractPressed)
                    GameManager.Instance.TryExit();
        }
    }
}
