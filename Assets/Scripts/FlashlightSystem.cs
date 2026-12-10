using UnityEngine;

namespace Gilla
{
    public sealed class FlashlightSystem : MonoBehaviour
    {
        public float battery = 100f;
        private Light spotlight;
        private bool on = true;

        void Awake()
        {
            var lamp = new GameObject("Flashlight"); lamp.transform.SetParent(GetComponentInChildren<Camera>().transform, false);
            spotlight = lamp.AddComponent<Light>();
            spotlight.type = LightType.Spot;
            spotlight.range = 25f; spotlight.spotAngle = 48f; spotlight.intensity = 3f;
            spotlight.color = new Color(1f, 0.92f, 0.72f);
            spotlight.shadows = LightShadows.Soft;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F)) on = !on;
            if (on && battery > 0f) battery = Mathf.Max(0f, battery - 0.35f * Time.deltaTime);
            else on = false;
            spotlight.enabled = on && battery > 0f;
        }

        void OnGUI()
        {
            GUI.Label(new Rect(16, 16, 220, 30), "BATTERY " + Mathf.CeilToInt(battery) + "%");
        }

        public void Recharge(float amount) => battery = Mathf.Min(100f, battery + amount);
    }
}
