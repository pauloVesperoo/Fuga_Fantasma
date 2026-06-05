using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FugaFantasma
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class GhostPlayer : MonoBehaviour
    {
        [SerializeField] private float flapForce = 7f;
        [SerializeField] private float maxFallRotation = -35f;
        [SerializeField] private float maxRiseRotation = 25f;
        [SerializeField] private Color movementShadowColor = new Color(0.06f, 0.42f, 0.52f, 0.5f);

        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private SpriteRenderer movementShadow;
        private bool isAlive = true;
        private bool waitingToStart;
        private float canStartAt;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            CreateMovementShadow();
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
            UpdateMovementShadow(verticalSpeed);
        }

        public void WaitForStart()
        {
            isAlive = true;
            waitingToStart = true;
            canStartAt = Time.time + 0.6f;
            transform.rotation = Quaternion.identity;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
            SetMovementShadowVisible(false);
        }

        public void ResetPlayer(Vector2 position)
        {
            isAlive = true;
            waitingToStart = false;
            transform.position = position;
            transform.rotation = Quaternion.identity;
            body.linearVelocity = Vector2.zero;
            body.simulated = true;
            SetMovementShadowVisible(false);
        }

        public void Stop()
        {
            isAlive = false;
            waitingToStart = false;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
            SetMovementShadowVisible(false);
        }

        private void Flap()
        {
            body.linearVelocity = Vector2.zero;
            body.AddForce(Vector2.up * flapForce, ForceMode2D.Impulse);
            AudioManager.Instance?.PlayFlap();
        }

        private void CreateMovementShadow()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            GameObject shadowObject = new GameObject("SombraMovimento");
            shadowObject.transform.position = transform.position;
            shadowObject.transform.rotation = transform.rotation;
            shadowObject.transform.localScale = transform.lossyScale;

            movementShadow = shadowObject.AddComponent<SpriteRenderer>();
            movementShadow.sprite = spriteRenderer.sprite;
            movementShadow.sortingLayerID = spriteRenderer.sortingLayerID;
            movementShadow.sortingOrder = spriteRenderer.sortingOrder - 1;
            movementShadow.color = Color.clear;
            movementShadow.enabled = false;
        }

        private void UpdateMovementShadow(float verticalSpeed)
        {
            if (movementShadow == null)
            {
                return;
            }

            float movementAmount = Mathf.InverseLerp(0.8f, 8f, Mathf.Abs(verticalSpeed));
            movementShadow.enabled = movementAmount > 0.01f;

            if (!movementShadow.enabled)
            {
                return;
            }

            float verticalOffset = verticalSpeed > 0f ? -0.32f : 0.32f;
            float horizontalOffset = verticalSpeed > 0f ? -0.18f : 0.18f;
            Vector3 shadowScale = Vector3.Lerp(new Vector3(1.08f, 0.95f, 1f), new Vector3(1.3f, 0.78f, 1f), movementAmount);

            movementShadow.transform.position = transform.position + new Vector3(horizontalOffset * movementAmount, verticalOffset * movementAmount, 0.08f);
            movementShadow.transform.rotation = transform.rotation;
            movementShadow.transform.localScale = Vector3.Scale(transform.lossyScale, shadowScale);

            Color shadowColor = movementShadowColor;
            shadowColor.a *= movementAmount;
            movementShadow.color = shadowColor;
        }

        private void OnDestroy()
        {
            if (movementShadow != null)
            {
                Destroy(movementShadow.gameObject);
            }
        }

        private void SetMovementShadowVisible(bool visible)
        {
            if (movementShadow != null)
            {
                movementShadow.enabled = visible;
            }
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
