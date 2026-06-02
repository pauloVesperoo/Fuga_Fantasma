using UnityEngine;

namespace FugaFantasma
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject obstaclePairPrefab;
        [SerializeField] private float spawnInterval = 1.9f;
        [SerializeField] private float obstacleSpeed = 3f;
        [SerializeField] private float verticalRange = 1.8f;

        private float timer;
        private bool active;

        private void Update()
        {
            if (!active)
            {
                return;
            }

            timer += Time.deltaTime;

            if (timer >= spawnInterval)
            {
                timer = 0f;
                Spawn();
            }
        }

        public void StartSpawning()
        {
            active = true;
            timer = spawnInterval;
        }

        public void StopSpawning()
        {
            active = false;

            foreach (ObstacleMover mover in FindObjectsByType<ObstacleMover>(FindObjectsSortMode.None))
            {
                mover.Stop();
            }
        }

        private void Spawn()
        {
            float y = Random.Range(-verticalRange, verticalRange);
            GameObject pair = Instantiate(obstaclePairPrefab, new Vector3(transform.position.x, y, 0f), Quaternion.identity);
            pair.GetComponent<ObstacleMover>().Configure(obstacleSpeed);
        }
    }
}
