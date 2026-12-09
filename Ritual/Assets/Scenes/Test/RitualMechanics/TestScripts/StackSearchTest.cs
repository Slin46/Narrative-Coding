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
        private RectTransform bucketRim;
        private ButcherBloodTrail bloodTrail;
        private RectTransform fallingBlood;
        private Material floorFinish;
        private Material bodyPartFinish;
        public bool Collected
        {
            get;
            private set;
        }
        public int CoveringCount
        {
            get;
            private set;
        }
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
            Color[] colors = { new Color(.35f, .42f, .53f), new Color(.64f, .38f, .28f), new Color(.32f, .52f, .43f), new Color(.55f, .4f, .61f), new Color(.4f, .54f, .64f) };
            objects = new RectTransform[colors.Length];
            originalPositions = new Vector2[objects.Length];
            for (int i = 0; i < objects.Length; i++)
            {
                var rect = ui.Panel(board, "MovableBlock_" + (i + 1), 420 - i * 7, 125 - i * 8, 330 + i * 13, 205 + i * 10, colors[i], true);
                ui.Label(rect, "BLOCK " + (i + 1) + " / DRAG", 16, 18, 300, 40, 22);
                RegisterDraggable(i, rect);
            }

            if (showReset)
            {
                ui.Button(ui.Root, "Reset stack", 1030, 77, 205, 44, ResetPuzzle);
            }

            ResetPuzzle();
        }

        public void InitializeButcherRoom(RitualTestScene owner, RectTransform board, Sprite bucket,
            Sprite wallet, Sprite[] bodyParts, Shader artworkShader, System.Action collected)
        {
            host = owner;
            searchingForWallet = true;
            onCollected = collected;
            if (artworkShader != null)
            {
                floorFinish = new Material(artworkShader);
                board.GetComponent<Image>().material = floorFinish;
                bodyPartFinish = new Material(artworkShader);
                bodyPartFinish.SetFloat("_PaintedParts", 1f);
            }

            var woodTint = new Color(.84f, .81f, .8f);
            var bucketArt = AddArtwork(board, "Bucket", bucket, 666, 133, 544, false);
            bucketArt.GetComponent<Image>().color = woodTint;
            var blood = host.UI.Rect("Blood Trails", board, 0, 0, board.sizeDelta.x, board.sizeDelta.y);
            bloodTrail = blood.gameObject.AddComponent<ButcherBloodTrail>();
            bloodTrail.raycastTarget = false;
            key = AddArtwork(board, "Wallet", wallet, 891, 373, 113, true);
            keyButton = key.gameObject.AddComponent<Button>();
            keyButton.targetGraphic = key.GetComponent<Image>();
            keyButton.transition = Selectable.Transition.None;
            keyButton.onClick.AddListener(Collect);

            Vector4[] layout =
            {
                new Vector4(878, 266, 113, -23), new Vector4(1000, 275, 119, 21),
                new Vector4(828, 339, 71, 30), new Vector4(1045, 353, 78, -27),
                new Vector4(900, 315, 64, -66), new Vector4(1005, 338, 64, 71),
                new Vector4(866, 423, 90, -47), new Vector4(1001, 442, 93, 61),
                new Vector4(885, 492, 87, 72), new Vector4(1003, 510, 83, -35)
            };
            objects = new RectTransform[bodyParts.Length];
            originalPositions = new Vector2[objects.Length];
            for (int i = 0; i < objects.Length; i++)
            {
                var placement = layout[i];
                var sprite = bodyParts[i];
                var rect = AddArtwork(board, sprite.name, sprite, placement.x, placement.y, placement.z, true);
                rect.pivot = new Vector2(.5f, .5f);
                rect.anchoredPosition = new Vector2(placement.x, -placement.y);
                rect.localRotation = Quaternion.Euler(0f, 0f, placement.w);
                var partImage = rect.GetComponent<Image>();
                if (bodyPartFinish != null)
                {
                    partImage.material = bodyPartFinish;
                }

                partImage.color = new Color(.89f, .85f, .83f);
                var shadow = rect.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(.13f, .035f, .025f, .78f);
                shadow.effectDistance = new Vector2(5f, -7f);
                RegisterDraggable(i, rect);
            }

            bucketRim = host.UI.Rect("Bucket Foreground Rim", board, bucketArt.anchoredPosition.x,
                -bucketArt.anchoredPosition.y, bucketArt.sizeDelta.x, bucketArt.sizeDelta.y);
            var rimImage = bucketRim.gameObject.AddComponent<ButcherBucketRim>();
            rimImage.sprite = bucket;
            rimImage.color = woodTint;
            rimImage.raycastTarget = false;
            fallingBlood = host.UI.Rect("Falling Blood", board, 0, 0, board.sizeDelta.x, board.sizeDelta.y);
            var drops = fallingBlood.gameObject.AddComponent<ButcherBloodTrail>();
            drops.raycastTarget = false;
            bloodTrail.SetFallingLayer(drops);
            ResetPuzzle();
        }

        public void BeginDrag(RectTransform part)
        {
            part.SetAsLastSibling();
            if (bloodTrail != null)
            {
                fallingBlood.SetAsLastSibling();
                bloodTrail.BeginStroke(CutPosition(part));
            }
        }

        public void MoveDraggedPart(RectTransform part)
        {
            if (bloodTrail != null)
            {
                bloodTrail.ExtendStroke(CutPosition(part));
            }

            Refresh();
        }

        public void EndDrag(RectTransform part)
        {
            if (bucketRim != null && part.GetSiblingIndex() > bucketRim.GetSiblingIndex())
            {
                part.SetSiblingIndex(bucketRim.GetSiblingIndex());
            }

            if (bloodTrail != null)
            {
                bloodTrail.EndStroke();
            }

            Refresh();
        }

        private static Vector2 CutPosition(RectTransform part)
        {
            Rect shape = part.rect;
            var cut = new Vector2(shape.xMin + shape.width * .52f, shape.yMax - shape.height * .10f);
            return part.anchoredPosition + (Vector2)(part.localRotation * cut);
        }

        internal static Rect RotatedBounds(RectTransform part)
        {
            Vector2 center = part.localRotation * part.rect.center;
            Vector2 axis = part.localRotation * Vector3.right;
            Vector2 half = part.rect.size * .5f;
            var extent = new Vector2(Mathf.Abs(axis.x) * half.x + Mathf.Abs(axis.y) * half.y,
                Mathf.Abs(axis.y) * half.x + Mathf.Abs(axis.x) * half.y);
            return Rect.MinMaxRect(center.x - extent.x, center.y - extent.y,
                center.x + extent.x, center.y + extent.y);
        }

        private static bool CoversKey(RectTransform item, Rect keyBounds)
        {
            Rect bounds = RotatedBounds(item);
            bounds.position += item.anchoredPosition;
            if (!bounds.Overlaps(keyBounds))
            {
                return false;
            }

            Vector2 horizontal = item.localRotation * Vector3.right;
            var vertical = new Vector2(-horizontal.y, horizontal.x);
            Vector2 center = item.anchoredPosition + (Vector2)(item.localRotation * item.rect.center);
            Vector2 delta = keyBounds.center - center;
            Vector2 half = keyBounds.size * .5f;
            return Mathf.Abs(Vector2.Dot(delta, horizontal)) <
                       item.rect.width * .5f + Mathf.Abs(horizontal.x) * half.x + Mathf.Abs(horizontal.y) * half.y &&
                   Mathf.Abs(Vector2.Dot(delta, vertical)) <
                       item.rect.height * .5f + Mathf.Abs(vertical.x) * half.x + Mathf.Abs(vertical.y) * half.y;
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
            if (bucketRim != null)
            {
                bucketRim.SetAsLastSibling();
            }

            if (bloodTrail != null)
            {
                bloodTrail.Clear();
            }

            if (fallingBlood != null)
            {
                fallingBlood.SetAsLastSibling();
            }

            Refresh();
        }
        public void Refresh()
        {
            if (Collected)
            {
                return;
            }

            var keyBounds = new Rect(key.anchoredPosition.x, key.anchoredPosition.y - key.sizeDelta.y, key.sizeDelta.x, key.sizeDelta.y);
            CoveringCount = 0;
            foreach (var item in objects)
            {
                if (CoversKey(item, keyBounds))
                {
                    CoveringCount++;
                }
            }
            keyButton.interactable = CoveringCount == 0 && !Blocked;
            if (searchingForWallet)
            {
                Transform hint = host.Status.transform.parent.Find("Search Hint Background");
                if (hint != null)
                {
                    hint.gameObject.SetActive(!inputLocked);
                }
            }
            if (searchingForWallet && inputLocked)
            {
                host.Status.text = "";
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
            if (Blocked || Collected || CoveringCount != 0)
            {
                return;
            }

            Collected = true;
            key.gameObject.SetActive(false);
            host.Status.text = searchingForWallet ? "Wallet found." : showTestInventory ? "SUCCESS / Key collected into your test inventory." : "Key found.";
            onCollected?.Invoke();
        }

        private void OnDestroy()
        {
            if (floorFinish != null)
            {
                Destroy(floorFinish);
            }

            if (bodyPartFinish != null)
            {
                Destroy(bodyPartFinish);
            }
        }
    }
}
