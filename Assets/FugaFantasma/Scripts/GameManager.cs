using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FugaFantasma
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Scene")]
        [SerializeField] private bool demoMode;
        [SerializeField] private int demoGoal = 5;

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

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            FixCameraPosition();
            SceneBackdrop.Ensure();
            StartRound();
        }

        public void AddScore()
        {
            if (ended || !started)
            {
                return;
            }

            score++;
            UpdateScore();

            if (demoMode && score >= demoGoal)
            {
                CompleteDemo();
            }
        }

        public void GameOver()
        {
            if (ended || !started)
            {
                return;
            }

            ended = true;
            player.Stop();
            spawner.StopSpawning();
            gameOverPanel.SetActive(true);
            statusText.text = "Fim de jogo";
            AudioManager.Instance?.PlayDeath(); 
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
            if (ended || started)
            {
                return;
            }

            started = true;
            statusText.text = demoMode ? "Faca 5 pontos para concluir a demo" : "Atravesse o cemiterio";
            spawner.StartSpawning();
        }

        private void StartRound()
        {
            score = 0;
            ended = false;
            started = false;
            UpdateScore();
            statusText.text = "Aperte espaco ou clique para comecar";
            gameOverPanel.SetActive(false);
            demoCompletePanel.SetActive(false);
            spawner.StopSpawning();
            player.WaitForStart();
        }

        private void CompleteDemo()
        {
            ended = true;
            player.Stop();
            spawner.StopSpawning();
            demoCompletePanel.SetActive(true);
            statusText.text = "Demo concluida";
        }

        private void UpdateScore()
        {
            scoreText.text = score.ToString();
        }

        private void FixCameraPosition()
        {
            if (Camera.main == null)
            {
                return;
            }

            Transform cameraTransform = Camera.main.transform;
            cameraTransform.position = new Vector3(0f, 0f, -10f);
        }
    }
}
