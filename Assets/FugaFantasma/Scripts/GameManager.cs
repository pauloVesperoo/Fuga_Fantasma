using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FugaFantasma
{
    public class GameManager : MonoBehaviour
    {
        [System.Serializable]
        private class PhaseSettings
        {
            public string name;
            public int scoreToUnlock;
            public Color cameraColor;
            public float spawnInterval;
            public float obstacleSpeed;
            public float verticalRange;
            public float minSpawnInterval;
            public float minGapHalfHeight;
            public float maxGapHalfHeight;
            public float obstacleScaleVariance;
            public string statusMessage;
        }

        public static GameManager Instance { get; private set; }

        [Header("Scene")]
        [SerializeField] private bool demoMode;
        [SerializeField] private int demoGoal = 5;
        [SerializeField] private PhaseSettings[] phases;

        [Header("References")]
        [SerializeField] private GhostPlayer player;
        [SerializeField] private ObstacleSpawner spawner;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text statusText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject demoCompletePanel;

        private int score;
        private bool ended;
        private bool started;
        private int currentPhaseIndex = -1;
        private Coroutine slowMotionCoroutine;
        private Vector3 cameraStartPosition = new Vector3(0f, 0f, -10f);

        private void Awake()
        {
            Instance = this;
            EnsureDefaultPhases();
        }

        private void Start()
        {
            FixCameraPosition();
            SceneBackdrop.Ensure();
            StartRound();
        }

        public void AddScore()
        {
            if (ended || !started) return;

            score++;
            UpdateScore();
            bool changedPhase = ApplyPhaseForScore(true);

            if (!changedPhase)
            {
                spawner.IncreaseSpeed();
            }

            TriggerSlowMotion();

            if (demoMode && score >= demoGoal)
                CompleteDemo();
        }

        public void TriggerSlowMotion()
        {
            if (slowMotionCoroutine != null)
                StopCoroutine(slowMotionCoroutine);
            slowMotionCoroutine = StartCoroutine(SlowMotionRoutine());
        }

        private IEnumerator SlowMotionRoutine()
        {
            Time.timeScale = 0.5f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            yield return new WaitForSecondsRealtime(0.5f);
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
            slowMotionCoroutine = null;
        }

        public void GameOver()
        {
            if (ended || !started) return;

            ended = true;
            if (slowMotionCoroutine != null)
            {
                StopCoroutine(slowMotionCoroutine);
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;
            }
            player.Stop();
            spawner.StopSpawning();
            statusText.text = "Fim de jogo";
            AudioManager.Instance?.PlayDeath();
            StartCoroutine(GameOverRoutine());
        }

        public void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void LoadMenu()
        {
            SceneManager.LoadScene("Menu");
        }

        public void LoadDemo()
        {
            SceneManager.LoadScene("Demo");
        }

        public void LoadFase1()
        {
            SceneManager.LoadScene("Fase1");
        }

        public void BeginRun()
        {
            if (ended || started) return;

            started = true;
            statusText.text = demoMode ? "Faca 5 pontos para concluir a demo" : phases[currentPhaseIndex].statusMessage;
            spawner.StartSpawning();
        }

        private void StartRound()
        {
            score = 0;
            ended = false;
            started = false;
            currentPhaseIndex = -1;
            ApplyPhaseForScore(false);
            UpdateScore();
            statusText.text = "Aperte espaco ou clique para comecar";
            ResetPanel(gameOverPanel);
            ResetPanel(demoCompletePanel);
            spawner.StopSpawning();
            player.WaitForStart();
        }

        private void CompleteDemo()
        {
            ended = true;
            player.Stop();
            spawner.StopSpawning();
            ResetSlowMotion();
            statusText.text = "Demo concluida";
            StartCoroutine(ShowPanelAnimated(demoCompletePanel));
        }

        private void UpdateScore()
        {
            scoreText.text = score.ToString();
        }

        private void FixCameraPosition()
        {
            if (Camera.main == null) return;
            Camera.main.transform.position = cameraStartPosition;
        }

        private IEnumerator GameOverRoutine()
        {
            yield return ShakeCamera(0.28f, 0.14f);
            yield return ShowPanelAnimated(gameOverPanel);
        }

        private IEnumerator ShakeCamera(float duration, float strength)
        {
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
            {
                yield break;
            }

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float amount = 1f - Mathf.Clamp01(elapsed / duration);
                Vector2 offset = Random.insideUnitCircle * strength * amount;
                mainCamera.transform.position = cameraStartPosition + new Vector3(offset.x, offset.y, 0f);
                yield return null;
            }

            mainCamera.transform.position = cameraStartPosition;
        }

        private IEnumerator ShowPanelAnimated(GameObject panel)
        {
            if (panel == null)
            {
                yield break;
            }

            CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();

            if (canvasGroup == null)
            {
                canvasGroup = panel.AddComponent<CanvasGroup>();
            }

            panel.SetActive(true);
            panel.transform.localScale = Vector3.one * 0.86f;
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            float elapsed = 0f;
            const float duration = 0.3f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                canvasGroup.alpha = t;
                panel.transform.localScale = Vector3.Lerp(Vector3.one * 0.86f, Vector3.one, t);
                yield return null;
            }

            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            panel.transform.localScale = Vector3.one;
        }

        private void ResetPanel(GameObject panel)
        {
            if (panel == null)
            {
                return;
            }

            CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            }

            panel.transform.localScale = Vector3.one;
            panel.SetActive(false);
        }

        private bool ApplyPhaseForScore(bool announce)
        {
            EnsureDefaultPhases();

            int nextPhaseIndex = 0;

            for (int i = 0; i < phases.Length; i++)
            {
                if (score >= phases[i].scoreToUnlock)
                {
                    nextPhaseIndex = i;
                }
            }

            if (nextPhaseIndex == currentPhaseIndex)
            {
                return false;
            }

            currentPhaseIndex = nextPhaseIndex;
            PhaseSettings phase = phases[currentPhaseIndex];
            spawner.ConfigurePhase(phase.spawnInterval, phase.obstacleSpeed, phase.verticalRange, phase.minSpawnInterval, phase.minGapHalfHeight, phase.maxGapHalfHeight, phase.obstacleScaleVariance);

            if (Camera.main != null)
            {
                Camera.main.backgroundColor = phase.cameraColor;
            }

            SceneBackdrop.ApplyPhase(currentPhaseIndex);

            if (announce && statusText != null)
            {
                statusText.text = phase.statusMessage;
            }

            return true;
        }

        private void ResetSlowMotion()
        {
            if (slowMotionCoroutine != null)
            {
                StopCoroutine(slowMotionCoroutine);
                slowMotionCoroutine = null;
            }

            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }

        private void EnsureDefaultPhases()
        {
            if (phases != null && phases.Length > 0)
            {
                return;
            }

            phases = new[]
            {
                new PhaseSettings
                {
                    name = "Cemiterio calmo",
                    scoreToUnlock = 0,
                    cameraColor = new Color32(19, 24, 51, 255),
                    spawnInterval = 1.65f,
                    obstacleSpeed = 3.4f,
                    verticalRange = 1.6f,
                    minSpawnInterval = 0.95f,
                    minGapHalfHeight = 1.12f,
                    maxGapHalfHeight = 1.36f,
                    obstacleScaleVariance = 0.08f,
                    statusMessage = "Atravesse o cemiterio"
                },
                new PhaseSettings
                {
                    name = "Neblina apertada",
                    scoreToUnlock = 5,
                    cameraColor = new Color32(13, 28, 47, 255),
                    spawnInterval = 1.35f,
                    obstacleSpeed = 4.25f,
                    verticalRange = 2.05f,
                    minSpawnInterval = 0.82f,
                    minGapHalfHeight = 0.98f,
                    maxGapHalfHeight = 1.22f,
                    obstacleScaleVariance = 0.16f,
                    statusMessage = "A neblina fechou o caminho"
                },
                new PhaseSettings
                {
                    name = "Lua assombrada",
                    scoreToUnlock = 12,
                    cameraColor = new Color32(28, 16, 45, 255),
                    spawnInterval = 1.1f,
                    obstacleSpeed = 5.1f,
                    verticalRange = 2.35f,
                    minSpawnInterval = 0.72f,
                    minGapHalfHeight = 0.84f,
                    maxGapHalfHeight = 1.08f,
                    obstacleScaleVariance = 0.24f,
                    statusMessage = "A lua assombrada acordou"
                }
            };
        }
    }
}
