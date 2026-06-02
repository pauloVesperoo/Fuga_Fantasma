using UnityEngine;

namespace FugaFantasma
{
    public class ObstacleMover : MonoBehaviour
    {
        [SerializeField] private float speed = 3f;
        [SerializeField] private float destroyX = -12f;

        private Rigidbody2D body;
        private bool active = true;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();

            if (body == null)
            {
                body = gameObject.AddComponent<Rigidbody2D>();
            }

            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.simulated = true;
        }

        private void FixedUpdate()
        {
            if (!active)
            {
                return;
            }

            Vector2 nextPosition = body.position + Vector2.left * speed * Time.fixedDeltaTime;
            body.MovePosition(nextPosition);

            if (nextPosition.x <= destroyX)
            {
                Destroy(gameObject);
            }
        }

        public void Configure(float moveSpeed)
        {
            speed = moveSpeed;
        }

        public void Stop()
        {
            active = false;
            body.linearVelocity = Vector2.zero;
        }
    }
}
