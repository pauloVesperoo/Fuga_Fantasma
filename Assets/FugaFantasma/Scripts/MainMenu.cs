using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FugaFantasma
{
    public class MainMenu : MonoBehaviour
    {
        private const string AboutButtonObjectName = "SobreButton";
        private const string AboutPanelObjectName = "SobrePanel";
        private const string AboutObjectName = "SobreJogoText";
        private const string AboutTitleObjectName = "SobreTitleText";
        private const string AboutText =
            "Fuga Fantasma e um jogo de reflexo em que um fantasminha precisa atravessar o cemiterio, coletar orbes e desviar dos obstaculos.\n\n" +
            "Alunos:\n" +
            "Paulo Vespero: 23.00607-2\n" +
            "Fernanda Beatriz: 22.00368-0\n" +
            "Rodrigo Toffoli: 23.00068-6";

        private GameObject aboutPanel;

        private void Start()
        {
            if (Camera.main == null)
            {
                return;
            }

            Camera.main.transform.position = new Vector3(0f, 0f, -10f);
            SceneBackdrop.Ensure();
            EnsureAboutInterface();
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

        public void OpenAbout()
        {
            if (aboutPanel != null)
            {
                aboutPanel.SetActive(true);
            }
        }

        public void CloseAbout()
        {
            if (aboutPanel != null)
            {
                aboutPanel.SetActive(false);
            }
        }

        private void EnsureAboutInterface()
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();

            if (canvas == null)
            {
                return;
            }

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            Button aboutButton = GameObject.Find(AboutButtonObjectName)?.GetComponent<Button>();

            if (aboutButton == null)
            {
                aboutButton = CreateMenuButton(canvas.transform, AboutButtonObjectName, "Sobre", new Vector2(0f, -100f), font);
            }

            MoveMenuButton("SairButton", new Vector2(0f, -165f));
            aboutButton.onClick.RemoveListener(OpenAbout);
            aboutButton.onClick.AddListener(OpenAbout);

            aboutPanel = GameObject.Find(AboutPanelObjectName);

            if (aboutPanel == null)
            {
                aboutPanel = CreateAboutPanel(canvas.transform, font);
            }

            aboutPanel.SetActive(false);
        }

        private static void CreateMenuText(Transform parent, string name, string text, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Color color, Font font)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text uiText = textObject.AddComponent<Text>();
            uiText.font = font;
            uiText.text = text;
            uiText.fontSize = fontSize;
            uiText.alignment = alignment;
            uiText.color = color;
            uiText.resizeTextForBestFit = true;
            uiText.resizeTextMinSize = 10;
            uiText.resizeTextMaxSize = fontSize;

            RectTransform rect = uiText.rectTransform;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void MoveMenuButton(string name, Vector2 position)
        {
            RectTransform rect = GameObject.Find(name)?.GetComponent<RectTransform>();

            if (rect != null)
            {
                rect.anchoredPosition = position;
            }
        }

        private static Button CreateMenuButton(Transform parent, string name, string label, Vector2 position, Font font)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);

            Image image = buttonObject.AddComponent<Image>();
            image.color = new Color32(56, 79, 110, 245);

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color32(56, 79, 110, 245);
            colors.highlightedColor = new Color32(87, 123, 166, 255);
            colors.pressedColor = new Color32(39, 58, 86, 255);
            button.colors = colors;

            RectTransform rect = button.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(260f, 48f);
            rect.anchoredPosition = position;

            CreateMenuText(buttonObject.transform, label + "Text", label, Vector2.zero, rect.sizeDelta, 22, TextAnchor.MiddleCenter, Color.white, font);
            return button;
        }

        private GameObject CreateAboutPanel(Transform parent, Font font)
        {
            GameObject panel = new GameObject(AboutPanelObjectName);
            panel.transform.SetParent(parent, false);

            Image image = panel.AddComponent<Image>();
            image.color = new Color32(9, 12, 24, 235);

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(620f, 310f);
            rect.anchoredPosition = Vector2.zero;

            CreateMenuText(panel.transform, AboutTitleObjectName, "Sobre", new Vector2(0f, 112f), new Vector2(560f, 42f), 28, TextAnchor.MiddleCenter, Color.white, font);
            CreateMenuText(panel.transform, AboutObjectName, AboutText, new Vector2(0f, 18f), new Vector2(540f, 155f), 18, TextAnchor.UpperCenter, new Color32(190, 232, 245, 255), font);

            Button closeButton = CreateMenuButton(panel.transform, "FecharSobreButton", "Fechar", new Vector2(0f, -112f), font);
            closeButton.onClick.AddListener(CloseAbout);
            return panel;
        }
    }
}
