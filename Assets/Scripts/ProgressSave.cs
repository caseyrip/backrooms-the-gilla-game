using UnityEngine;

namespace Gilla
{
    public sealed class ProgressSave
    {
        const string DepthKey = "Gilla_Depth";
        public static int Depth { get { return PlayerPrefs.GetInt(DepthKey, 1); } }
        public static void CompleteLevel() { PlayerPrefs.SetInt(DepthKey, Depth + 1); PlayerPrefs.Save(); }
    }
}
