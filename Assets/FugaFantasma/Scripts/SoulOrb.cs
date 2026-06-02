using UnityEngine;

namespace FugaFantasma
{
    [RequireComponent(typeof(Collider2D))]
    public class SoulOrb : MonoBehaviour
    {
        private bool collected;

        private void Awake()
        {
            Collider2D orbCollider = GetComponent<Collider2D>();
            orbCollider.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || !other.TryGetComponent(out GhostPlayer _))
            {
                return;
            }

            collected = true;
            GameManager.Instance.AddScore();
            AudioManager.Instance?.PlayCollect();
            gameObject.SetActive(false);
        }
    }
}
