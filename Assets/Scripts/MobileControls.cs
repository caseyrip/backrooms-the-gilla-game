using UnityEngine;

namespace Gilla
{
    public sealed class MobileControls : MonoBehaviour
    {
        public static MobileControls Instance { get; private set; }
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool InteractPressed { get; private set; }

        private Vector2 moveOrigin, lookOrigin;
        private int moveFinger = -1, lookFinger = -1;
        private Rect movePad = new Rect(20, 20, 220, 220);
        private Rect lookPad = new Rect(Screen.width * 0.5f, 0, Screen.width * 0.5f, Screen.height);

        void Awake() => Instance = this;
        void Update()
        {
            JumpPressed = false; InteractPressed = false;
            Move = Vector2.zero; Look = Vector2.zero;
            SprintHeld = CrouchHeld = false;

            foreach (var t in Input.touches)
            {
                if (t.phase == TouchPhase.Began)
                {
                    if (movePad.Contains(t.position)) { moveFinger = t.fingerId; moveOrigin = t.position; }
                    else if (lookPad.Contains(t.position)) { lookFinger = t.fingerId; lookOrigin = t.position; }

                    if (t.position.x > Screen.width * 0.62f)
                    {
                        if (t.position.y < Screen.height * 0.30f) JumpPressed = true;
                        if (t.position.y > Screen.height * 0.68f) InteractPressed = true;
                    }
                }

                if (t.fingerId == moveFinger)
                    Move = Vector2.ClampMagnitude((t.position - moveOrigin) / 80f, 1f);
                if (t.fingerId == lookFinger)
                    Look = (t.position - lookOrigin) * 0.012f;
            }

            #if UNITY_EDITOR
            Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            JumpPressed |= Input.GetKeyDown(KeyCode.Space);
            InteractPressed |= Input.GetKeyDown(KeyCode.E);
            #endif

            if (Input.touchCount == 0)
            {
                SprintHeld = Input.GetKey(KeyCode.LeftShift);
                CrouchHeld = Input.GetKey(KeyCode.C);
            }
            else
            {
                foreach (var t in Input.touches)
                    if (t.position.x > Screen.width * 0.72f && t.position.y > Screen.height * 0.30f && t.position.y < Screen.height * 0.68f)
                        SprintHeld = true;
            }
        }

        void OnGUI()
        {
            if (!Application.isMobilePlatform && !Debug.isDebugBuild) return;
            GUI.depth = 0;
            GUI.DrawTexture(movePad, Texture2D.whiteTexture);
            Rect btn = new Rect(Screen.width - 180, 40, 150, 150);
            GUI.Box(btn, "SPRINT");
            btn.y = Screen.height - 190;
            GUI.Box(btn, "INTERACT");
            btn = new Rect(Screen.width - 360, 40, 150, 150);
            GUI.Box(btn, "CROUCH");
            btn = new Rect(Screen.width - 360, Screen.height - 190, 150, 150);
            GUI.Box(btn, "JUMP");
        }
    }
}
