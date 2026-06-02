using UnityEngine;

namespace FugaFantasma
{
    public class ScoreTrigger : MonoBehaviour
    {
        private bool scored;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (scored || !other.TryGetComponent(out GhostPlayer _))
            {
                return;
            }

            scored = true;
            GameManager.Instance.AddScore();
            gameObject.SetActive(false);
        }
    }
}
