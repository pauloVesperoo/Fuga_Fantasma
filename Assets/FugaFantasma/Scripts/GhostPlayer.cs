using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FugaFantasma
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class GhostPlayer : MonoBehaviour
    {
        [SerializeField] private float flapForce = 7f;
        [SerializeField] private float maxFallRotation = -35f;
        [SerializeField] private float maxRiseRotation = 25f;

        private Rigidbody2D body;
        private bool isAlive = true;
        private bool waitingToStart;
        private float canStartAt;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (!isAlive)
            {
                return;
            }

            if (WasFlapPressed())
            {
                if (waitingToStart)
                {
                    if (Time.time < canStartAt)
                    {
                        return;
                    }

                    waitingToStart = false;
                    body.simulated = true;
                    GameManager.Instance.BeginRun();
                }

                Flap();
            }

            if (waitingToStart)
            {
                return;
            }

            float verticalSpeed = Mathf.Clamp(body.linearVelocity.y, -8f, 8f);
            float targetRotation = Mathf.Lerp(maxFallRotation, maxRiseRotation, Mathf.InverseLerp(-8f, 8f, verticalSpeed));
            transform.rotation = Quaternion.Euler(0f, 0f, targetRotation);
        }

        public void WaitForStart()
        {
            isAlive = true;
            waitingToStart = true;
            canStartAt = Time.time + 0.6f;
            transform.rotation = Quaternion.identity;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
        }

        public void ResetPlayer(Vector2 position)
        {
            isAlive = true;
            waitingToStart = false;
            transform.position = position;
            transform.rotation = Quaternion.identity;
            body.linearVelocity = Vector2.zero;
            body.simulated = true;
        }

        public void Stop()
        {
            isAlive = false;
            waitingToStart = false;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
        }

        private void Flap()
        {
            body.linearVelocity = Vector2.zero;
            body.AddForce(Vector2.up * flapForce, ForceMode2D.Impulse);
            AudioManager.Instance?.PlayFlap();
        }

        private bool WasFlapPressed()
        {
#if ENABLE_INPUT_SYSTEM
            bool keyboardPressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool touchPressed = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
            return keyboardPressed || mousePressed || touchPressed;
#else
            return Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
#endif
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            GameManager.Instance.GameOver();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<SoulOrb>() != null)
            {
                return;
            }

            GameManager.Instance.GameOver();
        }
    }
}
