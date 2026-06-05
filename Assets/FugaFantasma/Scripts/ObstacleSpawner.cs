using UnityEngine;

namespace FugaFantasma
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject obstaclePairPrefab;
        [SerializeField] private float spawnInterval = 1.9f;
        [SerializeField] private float obstacleSpeed = 3f;
        [SerializeField] private float verticalRange = 1.8f;
        [SerializeField] private float speedIncreasePerOrb = 0.2f;
        [SerializeField] private float minSpawnInterval = 0.8f;
        [SerializeField] private float minGapHalfHeight = 0.9f;
        [SerializeField] private float maxGapHalfHeight = 1.25f;
        [SerializeField] private float obstacleScaleVariance = 0.1f;
        [SerializeField] private bool variedObstacleTypes = true;

        private float timer;
        private bool active;

        private void Update()
        {
            if (!active) return;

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
                mover.Stop();
        }

        public void IncreaseSpeed()
        {
            obstacleSpeed += speedIncreasePerOrb;
            spawnInterval = Mathf.Max(spawnInterval - 0.05f, minSpawnInterval);
        }

        public void ConfigurePhase(float newSpawnInterval, float newObstacleSpeed, float newVerticalRange, float newMinSpawnInterval, float newMinGapHalfHeight, float newMaxGapHalfHeight, float newObstacleScaleVariance)
        {
            spawnInterval = newSpawnInterval;
            obstacleSpeed = newObstacleSpeed;
            verticalRange = newVerticalRange;
            minSpawnInterval = newMinSpawnInterval;
            minGapHalfHeight = newMinGapHalfHeight;
            maxGapHalfHeight = Mathf.Max(newMinGapHalfHeight, newMaxGapHalfHeight);
            obstacleScaleVariance = Mathf.Max(0f, newObstacleScaleVariance);
        }

        private void Spawn()
        {
            float y = Random.Range(-verticalRange, verticalRange);
            GameObject pair = Instantiate(obstaclePairPrefab, new Vector3(transform.position.x, y, 0f), Quaternion.identity);
            ApplyObstacleVariation(pair);
            pair.GetComponent<ObstacleMover>().Configure(obstacleSpeed);
        }

        private void ApplyObstacleVariation(GameObject pair)
        {
            if (!variedObstacleTypes)
            {
                return;
            }

            float clearGapHalfHeight = Random.Range(minGapHalfHeight, maxGapHalfHeight);
            int obstacleType = Random.Range(0, 3);
            Transform top = pair.transform.Find("Galho");
            Transform bottom = pair.transform.Find("Lapide");
            Transform orb = pair.transform.Find("LuzPontuacao");

            if (orb != null)
            {
                orb.localPosition = Vector3.zero;
            }

            if (top != null)
            {
                float topScale = 1f + Random.Range(-obstacleScaleVariance, obstacleScaleVariance);
                float typeHeight = obstacleType == 1 ? 1.12f : obstacleType == 2 ? 0.94f : 1f;
                top.localScale = new Vector3(1.2f * topScale, 2.35f * Random.Range(0.92f, 1.08f) * typeHeight, 1f);
                top.localPosition = new Vector3(0f, clearGapHalfHeight + GetLocalSpriteHalfHeight(top), 0f);
                top.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-4f, 4f));
                ApplyObstacleColor(top, obstacleType);
            }

            if (bottom != null)
            {
                float bottomScale = 1f + Random.Range(-obstacleScaleVariance, obstacleScaleVariance);
                float typeHeight = obstacleType == 1 ? 0.94f : obstacleType == 2 ? 1.14f : 1f;
                bottom.localScale = new Vector3(1.25f * bottomScale, 2.35f * Random.Range(0.92f, 1.1f) * typeHeight, 1f);
                bottom.localPosition = new Vector3(0f, -clearGapHalfHeight - GetLocalSpriteHalfHeight(bottom), 0f);
                bottom.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-3f, 3f));
                ApplyObstacleColor(bottom, obstacleType);
            }
        }

        private static float GetLocalSpriteHalfHeight(Transform obstacle)
        {
            SpriteRenderer renderer = obstacle.GetComponent<SpriteRenderer>();

            if (renderer == null || renderer.sprite == null)
            {
                return 0f;
            }

            return renderer.sprite.bounds.extents.y * Mathf.Abs(obstacle.localScale.y);
        }

        private static void ApplyObstacleColor(Transform obstacle, int obstacleType)
        {
            SpriteRenderer renderer = obstacle.GetComponent<SpriteRenderer>();

            if (renderer == null)
            {
                return;
            }

            if (obstacleType == 1)
            {
                renderer.color = new Color32(150, 235, 255, 255);
            }
            else if (obstacleType == 2)
            {
                renderer.color = new Color32(205, 150, 255, 255);
            }
            else
            {
                renderer.color = Color.white;
            }
        }
    }
}
