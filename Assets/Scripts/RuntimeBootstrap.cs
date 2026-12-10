using UnityEngine;

namespace Gilla
{
    public static class RuntimeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void CreateGame()
        {
            if (Object.FindObjectOfType<GameManager>() != null) return;
            var root = new GameObject("BACKROOMS THE GILLA GAME");
            Object.DontDestroyOnLoad(root);
            root.AddComponent<GameManager>();
            root.AddComponent<MobileControls>();
        }
    }
}
