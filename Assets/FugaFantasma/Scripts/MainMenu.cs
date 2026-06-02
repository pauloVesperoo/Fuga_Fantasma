using UnityEngine;
using UnityEngine.SceneManagement;

namespace FugaFantasma
{
    public class MainMenu : MonoBehaviour
    {
        private void Start()
        {
            if (Camera.main == null)
            {
                return;
            }

            Camera.main.transform.position = new Vector3(0f, 0f, -10f);
            SceneBackdrop.Ensure();
        }

        public void PlayDemo()
        {
            SceneManager.LoadScene("Demo");
        }

        public void PlayFase1()
        {
            SceneManager.LoadScene("Fase1");
        }

        public void Quit()
        {
            Application.Quit();
        }
    }
}
