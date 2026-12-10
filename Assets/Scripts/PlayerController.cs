using UnityEngine;

namespace Gilla
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        public float walkSpeed = 4f, sprintSpeed = 7f, crouchSpeed = 2f;
        public float jumpHeight = 1.4f, gravity = 24f, lookSensitivity = 3f;
        public float Stamina = 100f;

        private CharacterController controller;
        private Transform cameraPivot;
        private Vector3 velocity;
        private float pitch;
        private bool hidden;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            cameraPivot = new GameObject("CameraPivot").transform;
            cameraPivot.SetParent(transform, false); cameraPivot.localPosition = new Vector3(0, 1.55f, 0);
            var cam = new GameObject("PlayerCamera").AddComponent<Camera>();
            cam.transform.SetParent(cameraPivot, false); cam.tag = "MainCamera";
            cam.nearClipPlane = 0.05f; cam.farClipPlane = 180f;
            cam.fieldOfView = 72f;
            cam.gameObject.AddComponent<AudioListener>();
            gameObject.AddComponent<FlashlightSystem>();
        }

        void Update()
        {
            if (MobileControls.Instance == null) return;
            var look = MobileControls.Instance.Look;
            transform.Rotate(Vector3.up, look.x * lookSensitivity);
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -85f, 85f);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);

            var input = MobileControls.Instance.Move;
            bool sprint = MobileControls.Instance.SprintHeld && !hidden && Stamina > 5f;
            float speed = MobileControls.Instance.CrouchHeld ? crouchSpeed : (sprint ? sprintSpeed : walkSpeed);
            if (sprint) Stamina = Mathf.Max(0, Stamina - 18f * Time.deltaTime);
            else Stamina = Mathf.Min(100f, Stamina + 10f * Time.deltaTime);

            Vector3 move = transform.right * input.x + transform.forward * input.y;
            if (controller.isGrounded)
            {
                if (MobileControls.Instance.JumpPressed && !hidden)
                    velocity.y = Mathf.Sqrt(jumpHeight * 2f * gravity);
            }
            velocity.y -= gravity * Time.deltaTime;
            controller.Move((move * speed + Vector3.up * velocity.y) * Time.deltaTime);
        }

        public void SetHidden(bool value)
        {
            hidden = value;
            var cam = GetComponentInChildren<Camera>();
            if (cam) cam.fieldOfView = value ? 58f : 72f;
        }
    }
}
