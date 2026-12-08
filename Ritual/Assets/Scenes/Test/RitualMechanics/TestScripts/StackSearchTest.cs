using UnityEngine;
using UnityEngine.UI;

namespace Ritual.Tests
{
    public sealed class StackSearchTest : MonoBehaviour
    {
        private RitualTestScene host;
        private RectTransform key;
        private Button keyButton;
        private bool showTestInventory;
        private bool searchingForWallet;
        private System.Action onCollected;
        private RectTransform[] objects;
        private Vector2[] originalPositions;
        public bool Collected { get; private set; }
        public int CoveringCount { get; private set; }
        public RectTransform ItemAt(int index) => objects[index];
        public RectTransform KeyRect => key;
        public bool inputLocked;
        public bool Blocked => host.Blocked || inputLocked;

        public void Initialize(RitualTestScene owner, bool showReset = true, System.Action collected = null)
        {
            host = owner;
            showTestInventory = showReset;
            onCollected = collected;
            var ui = host.UI;
            ui.Label(ui.Root, "Drag the blocks aside with the LEFT mouse button. Uncover and click the KEY.", 32, 140, 1220, 40);
            var board = ui.Panel(ui.Root, "SearchTable", 40, 200, 1200, 420, new Color(.18f, .23f, .28f));
            keyButton = ui.Button(board, "KEY", 540, 185, 120, 65, Collect);
            key = keyButton.GetComponent<RectTransform>();
            keyButton.image.color = new Color(1, .78f, .2f);
            Color[] colors = { new Color(.35f,.42f,.53f), new Color(.64f,.38f,.28f), new Color(.32f,.52f,.43f), new Color(.55f,.4f,.61f), new Color(.4f,.54f,.64f) };
            objects = new RectTransform[colors.Length];
            originalPositions = new Vector2[objects.Length];
            for (int i = 0; i < objects.Length; i++)
            {
                var rect = ui.Panel(board, "MovableBlock_" + (i + 1), 420 - i * 7, 125 - i * 8, 330 + i * 13, 205 + i * 10, colors[i], true);
                ui.Label(rect, "BLOCK " + (i + 1) + " / DRAG", 16, 18, 300, 40, 22);
                RegisterDraggable(i, rect);
            }
            
            if (showReset)
                ui.Button(ui.Root, "Reset stack", 1030, 77, 205, 44, ResetPuzzle);
            ResetPuzzle();
        }

        public void InitializeButcherRoom(RitualTestScene owner, RectTransform board, Sprite bucket,
            Sprite wallet, Sprite[] bodyParts, System.Action collected)
        {
            host = owner;
            searchingForWallet = true;
            onCollected = collected;
            AddArtwork(board, "Bucket", bucket, 666, 133, 544, false);
            key = AddArtwork(board, "Wallet", wallet, 860, 448, 113, true);
            keyButton = key.gameObject.AddComponent<Button>();
            keyButton.targetGraphic = key.GetComponent<Image>();
            keyButton.transition = Selectable.Transition.None;
            keyButton.onClick.AddListener(Collect);

            // Offsets and widths follow the order of the Body Parts array on the ButcherRoom trigger.
            Vector3[] layout =
            {
                new Vector3(830, 446, 78), new Vector3(940, 461, 82),
                new Vector3(868, 383, 49), new Vector3(947, 374, 54),
                new Vector3(895, 405, 44), new Vector3(916, 393, 44),
                new Vector3(832, 392, 62), new Vector3(956, 407, 64),
                new Vector3(862, 428, 60), new Vector3(923, 442, 57)
            };
            objects = new RectTransform[bodyParts.Length];
            originalPositions = new Vector2[objects.Length];
            for (int i = 0; i < objects.Length; i++)
            {
                var placement = layout[i];
                var sprite = bodyParts[i];
                var rect = AddArtwork(board, sprite.name, sprite, placement.x, placement.y, placement.z, true);
                RegisterDraggable(i, rect);
            }
            ResetPuzzle();
        }

        private RectTransform AddArtwork(RectTransform board, string name, Sprite sprite, float x, float y,
            float width, bool raycast)
        {
            float height = width * sprite.rect.height / sprite.rect.width;
            var rect = host.UI.Panel(board, name, x, y, width, height, Color.white, raycast);
            rect.GetComponent<Image>().sprite = sprite;
            return rect;
        }

        private void RegisterDraggable(int index, RectTransform rect)
        {
            objects[index] = rect;
            originalPositions[index] = rect.anchoredPosition;
            rect.gameObject.AddComponent<DraggableTestBlock>().Initialize(this);
        }

        public void ResetPuzzle()
        {
            Collected = false;
            key.gameObject.SetActive(true);
            for (int i = 0; i < objects.Length; i++)
            {
                objects[i].anchoredPosition = originalPositions[i];
                objects[i].SetAsLastSibling();
            }
            Refresh();
        }
        public void Refresh()
        {
            if (Collected) return;
            var keyBounds = new Rect(key.anchoredPosition.x, key.anchoredPosition.y - key.sizeDelta.y, key.sizeDelta.x, key.sizeDelta.y);
            CoveringCount = 0;
            foreach (var item in objects)
            {
                var bounds = new Rect(item.anchoredPosition.x, item.anchoredPosition.y - item.sizeDelta.y, item.sizeDelta.x, item.sizeDelta.y);
                if (bounds.Overlaps(keyBounds)) CoveringCount++;
            }
            keyButton.interactable = CoveringCount == 0 && !Blocked;
            if (searchingForWallet && inputLocked)
            {
                host.Status.text = "Take a photo before searching the bucket.";
            }
            else if (searchingForWallet)
            {
                host.Status.text = CoveringCount == 0 ? "Click the wallet to open it." : "Drag the body parts aside to uncover the wallet.";
            }
            else
            {
                host.Status.text = CoveringCount == 0 ? "Key fully uncovered. Click the yellow KEY to collect it." : $"Objects covering the key: {CoveringCount}. Drag each one away.";
            }
        }
        public void Collect()
        {
            if (Blocked || Collected || CoveringCount != 0) return;
            Collected = true; key.gameObject.SetActive(false);
            host.Status.text = searchingForWallet ? "Wallet found." : showTestInventory ? "SUCCESS / Key collected into your test inventory." : "Key found.";
            onCollected?.Invoke();
        }
    }
}
