using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gilla
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public int keysRequired = 3;
        private int keys;
        private bool dead;
        private bool menu = true;
        private string lobbyCode = "GILLA";

        void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
        }

        void Start()
        {
            var gen = new GameObject("LevelGenerator").AddComponent<BackroomsGenerator>();
            var player = new GameObject("Player").AddComponent<CharacterController>();
            player.gameObject.AddComponent<PlayerController>();
            player.transform.position = new Vector3(3.5f, 1f, 3.5f);
            RenderSettings.ambientLight = new Color(0.12f, 0.11f, 0.09f);
            RenderSettings.fog = true;
        }

        public void AddKey()
        { keys++; Debug.Log("Key collected: " + keys + "/" + keysRequired); }

        public void TryExit()
        {
            if (keys < keysRequired) { Debug.Log("The exit needs " + (keysRequired - keys) + " more key(s)."); return; }
            ProgressSave.CompleteLevel();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void KillPlayer(PlayerController player)
        {
            if (dead) return;
            dead = true;
            var camera = player.GetComponentInChildren<Camera>();
            if (camera) camera.transform.localPosition = new Vector3(0, 0.2f, -3f);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(16, 46, 300, 28), "DEPTH " + ProgressSave.Depth + "  KEYS " + keys + "/" + keysRequired);
            if (dead)
            {
                GUI.Box(new Rect(Screen.width/2f-220, Screen.height/2f-100, 440, 200), "YOU WERE TAKEN\n\n[Spectating]\nPress R to retry");
                if (GUI.Button(new Rect(Screen.width/2f-90, Screen.height/2f+35, 180, 50), "Retry" ) || Input.GetKeyDown(KeyCode.R))
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            if (menu)
            {
                GUI.Box(new Rect(Screen.width/2f-220, 40, 440, 360), "BACKROOMS: THE GILLA GAME");
                if (GUI.Button(new Rect(Screen.width/2f-150, 120, 300, 48), "SINGLE PLAYER")) menu = false;
                if (GUI.Button(new Rect(Screen.width/2f-150, 180, 300, 48), "HOST PRIVATE (2–8)")) { menu = false; FindObjectOfType<PrivateLobby>()?.Host(lobbyCode); }
                if (GUI.Button(new Rect(Screen.width/2f-150, 240, 300, 48), "JOIN PRIVATE")) { menu = false; FindObjectOfType<PrivateLobby>()?.Join(lobbyCode); }
                lobbyCode = GUI.TextField(new Rect(Screen.width/2f-150, 300, 300, 40), lobbyCode, 8);
            }
        }

        void Update()
        {
            if (!FindObjectOfType<PrivateLobby>()) gameObject.AddComponent<PrivateLobby>();
            foreach (var key in FindObjectsOfType<KeyPickup>())
            {
                var player = FindObjectOfType<PlayerController>();
                if (player && Vector3.Distance(player.transform.position, key.transform.position) < 1.8f && MobileControls.Instance.InteractPressed)
                    key.Collect(this);
            }
        }
    }
}
