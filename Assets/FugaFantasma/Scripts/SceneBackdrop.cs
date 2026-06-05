using UnityEngine;

namespace FugaFantasma
{
    public static class SceneBackdrop
    {
        private const string MarkerName = "CenarioGerado";

        public static void Ensure()
        {
            if (GameObject.Find(MarkerName) != null)
            {
                return;
            }

            GameObject root = new GameObject(MarkerName);
            Sprite tree = CreateSprite(96, 160, DrawTree);
            Sprite grave = CreateSprite(72, 90, DrawSmallGrave);
            Sprite fog = CreateSprite(128, 32, DrawFog);

            Create("ArvoreFundoA", tree, new Vector3(-7.4f, -2.35f, 2f), new Vector3(1.35f, 1.35f, 1f), -7, root.transform);
            Create("ArvoreFundoB", tree, new Vector3(7.6f, -2.45f, 2f), new Vector3(-1.15f, 1.15f, 1f), -7, root.transform);

            for (int i = 0; i < 7; i++)
            {
                float x = -6.5f + i * 2.15f;
                float y = -3.62f + (i % 2) * 0.15f;
                Create("LapideFundo", grave, new Vector3(x, y, 2f), Vector3.one * 0.62f, -6, root.transform);
            }

            for (int i = 0; i < 3; i++)
            {
                Create("Neblina", fog, new Vector3(-5.5f + i * 5.2f, -3.18f + i * 0.12f, 2f), new Vector3(2.2f, 0.55f, 1f), -5, root.transform);
            }
        }

        public static void ApplyPhase(int phaseIndex)
        {
            Ensure();

            GameObject root = GameObject.Find(MarkerName);

            if (root == null)
            {
                return;
            }

            Color treeColor = new Color32(9, 12, 22, 210);
            Color graveColor = new Color32(18, 23, 35, 190);
            Color fogColor = new Color32(130, 213, 235, 70);
            float fogScale = 1f;

            if (phaseIndex == 1)
            {
                treeColor = new Color32(5, 19, 31, 230);
                graveColor = new Color32(15, 36, 47, 210);
                fogColor = new Color32(111, 238, 230, 115);
                fogScale = 1.18f;
            }
            else if (phaseIndex >= 2)
            {
                treeColor = new Color32(20, 8, 31, 235);
                graveColor = new Color32(38, 18, 54, 220);
                fogColor = new Color32(196, 120, 255, 125);
                fogScale = 1.32f;
            }

            foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>())
            {
                if (renderer.name.StartsWith("ArvoreFundo"))
                {
                    renderer.color = treeColor;
                }
                else if (renderer.name.StartsWith("LapideFundo"))
                {
                    renderer.color = graveColor;
                }
                else if (renderer.name.StartsWith("Neblina"))
                {
                    renderer.color = fogColor;
                    renderer.transform.localScale = new Vector3(2.2f * fogScale, 0.55f * fogScale, 1f);
                }
            }
        }

        private static void Create(string name, Sprite sprite, Vector3 position, Vector3 scale, int sortingOrder, Transform parent)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            obj.transform.position = position;
            obj.transform.localScale = scale;
            SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
        }

        private static Sprite CreateSprite(int width, int height, System.Func<int, int, int, int, Color32> painter)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, painter(x, y, width, height));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 64f);
        }

        private static Color32 DrawTree(int x, int y, int w, int h)
        {
            bool trunk = x > w * 0.43f && x < w * 0.57f && y < h * 0.82f;
            bool crown = InEllipse(x, y, w * 0.5f, h * 0.75f, w * 0.38f, h * 0.2f);
            bool branchA = Mathf.Abs((y - h * 0.52f) - (x - w * 0.5f) * 0.9f) < 5f && x < w * 0.5f;
            bool branchB = Mathf.Abs((y - h * 0.58f) + (x - w * 0.5f) * 0.75f) < 5f && x > w * 0.5f;
            return trunk || crown || branchA || branchB ? new Color32(9, 12, 22, 210) : new Color32(0, 0, 0, 0);
        }

        private static Color32 DrawSmallGrave(int x, int y, int w, int h)
        {
            bool top = InEllipse(x, y, w * 0.5f, h * 0.58f, w * 0.32f, h * 0.27f);
            bool body = x > w * 0.18f && x < w * 0.82f && y > h * 0.08f && y < h * 0.6f;
            return top || body ? new Color32(18, 23, 35, 190) : new Color32(0, 0, 0, 0);
        }

        private static Color32 DrawFog(int x, int y, int w, int h)
        {
            float center = h * 0.5f + Mathf.Sin(x * 0.08f) * 4f;
            float distance = Mathf.Abs(y - center);
            byte alpha = distance < 7f ? (byte)70 : distance < 12f ? (byte)28 : (byte)0;
            return new Color32(130, 213, 235, alpha);
        }

        private static bool InEllipse(int x, int y, float cx, float cy, float rx, float ry)
        {
            float dx = (x - cx) / rx;
            float dy = (y - cy) / ry;
            return dx * dx + dy * dy <= 1f;
        }
    }
}
