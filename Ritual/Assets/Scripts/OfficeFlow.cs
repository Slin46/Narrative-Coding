using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public sealed class OfficeFlow : MonoBehaviour
{
    [SerializeField] private DialogueTrigger employeeId;
    [SerializeField] private DialogueTrigger groupPicture;
    [SerializeField] private GameObject email;
    [SerializeField] private SpriteRenderer emailImageLink;
    [SerializeField] private GameObject fixer;
    [SerializeField] private Texture2D puzzleBoardArt;
    [SerializeField] private Texture2D puzzleBackingArt;
    [SerializeField] private Texture2D villageImage;

    private const int GridSize = 3;
    private const int TileCount = GridSize * GridSize;
    private const string PuzzleSolvedNode = "OfficePuzzleSolved";
    private static readonly Vector2 ArtworkSize = new Vector2(1920f, 1080f);
    private readonly int[] tileOrder = new int[TileCount];
    private readonly RawImage[] tileImages = new RawImage[TileCount];
    private readonly Image[] tileFrames = new Image[TileCount];

    private Canvas canvas;
    private Collider2D emailLinkCollider;
    private SceneManagerScript sceneManager;
    private RectTransform tileGrid;
    private RawImage restoredPicture;
    private TextMeshProUGUI puzzleHint;
    private int selectedTile = -1;
    private bool mailUnlocked;
    private bool puzzleOpened;
    private bool puzzleSolved;
    private bool transitioning;

    private async void Start()
    {
        sceneManager = GetComponent<SceneManagerScript>();
        if (sceneManager == null || employeeId == null || groupPicture == null || email == null ||
            emailImageLink == null || fixer == null || puzzleBoardArt == null ||
            puzzleBackingArt == null || villageImage == null)
        {
            Debug.LogError("OfficeFlow needs SceneManagerScript and all Office scene references.", this);
            enabled = false;
            return;
        }

        BuildCanvas();
        var opening = CreateFullScreenPanel("Office opening", Color.black, true);
        canvas.sortingOrder = -1;

        employeeId.enabled = false;
        groupPicture.enabled = false;
        email.SetActive(false);
        fixer.SetActive(false);

        var runner = employeeId.dialogueRunner;
        if (runner != null && runner.YarnProject != null && runner.Dialogue.NodeExists("OfficeOpening"))
        {
            await runner.StartDialogue("OfficeOpening");
            await runner.DialogueTask;
        }

        if (this == null)
        {
            return;
        }

        opening.gameObject.SetActive(false);
        emailLinkCollider = emailImageLink.GetComponent<Collider2D>();
        if (emailLinkCollider == null)
        {
            var box = emailImageLink.gameObject.AddComponent<BoxCollider2D>();
            if (emailImageLink.sprite != null)
            {
                box.size = emailImageLink.sprite.bounds.size;
            }

            emailLinkCollider = box;
        }

        employeeId.enabled = true;
        groupPicture.enabled = true;
    }

    private void Update()
    {
        if (!mailUnlocked && employeeId != null && groupPicture != null &&
            employeeId.HasCompleted && groupPicture.HasCompleted)
        {
            mailUnlocked = true;
            email.SetActive(true);
            GameAudio.PlayEffect("Email");
        }

        if (!mailUnlocked || puzzleOpened || transitioning || !Input.GetMouseButtonDown(0))
        {
            return;
        }

        Camera camera = Camera.main;
        if (camera == null || emailLinkCollider == null || !emailLinkCollider.enabled)
        {
            return;
        }

        Vector2 mouseWorld = camera.ScreenToWorldPoint(Input.mousePosition);
        if (emailLinkCollider.OverlapPoint(mouseWorld))
        {
            GameAudio.PlayUI();
            OpenFixerPuzzle();
        }
    }

    private void BuildCanvas()
    {
        var canvasObject = new GameObject("Office Flow UI", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ArtworkSize;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    }

    private void OpenFixerPuzzle()
    {
        puzzleOpened = true;
        email.SetActive(false);
        canvas.sortingOrder = 20;

        CreateFullScreenPanel("Fixer puzzle dim", new Color(.025f, .04f, .065f, .98f), true);
        var backing = CreateArtwork("officeP2", canvas.transform, puzzleBackingArt, Vector2.zero, ArtworkSize);
        var board = CreateArtwork("officeP1", backing.rectTransform, puzzleBoardArt, Vector2.zero, ArtworkSize);

        var boardCenter = new Vector2(-.5f, -3.5f);
        float imageScale = Mathf.Min(774f / villageImage.width, 704f / villageImage.height);
        var imageSize = new Vector2(villageImage.width, villageImage.height) * imageScale;
        tileGrid = CreateRect("Puzzle tiles", board.rectTransform, boardCenter, imageSize);
        BuildTileGrid(imageSize);
        restoredPicture = CreateArtwork("Restored village photo", board.rectTransform, villageImage, boardCenter, imageSize);
        restoredPicture.gameObject.SetActive(false);
        puzzleHint = CreateLabel(board.rectTransform, "Click two pieces to swap them.", new Vector2(0f, -366f),
            new Vector2(760f, 46f), 30f, TextAlignmentOptions.Center, new Color(.16f, .19f, .23f));
    }

    private void BuildTileGrid(Vector2 imageSize)
    {
        Vector2 slotSize = imageSize / GridSize;
        Vector2 tileSize = slotSize - Vector2.one * 4f;
        float artworkScale = Mathf.Min((tileSize.x - 6f) / slotSize.x, (tileSize.y - 6f) / slotSize.y);
        Vector2 artworkSize = slotSize * artworkScale;
        for (int i = 0; i < TileCount; i++)
        {
            tileOrder[i] = i;
            int row = i / GridSize;
            int column = i % GridSize;
            float x = (column - 1) * slotSize.x;
            float y = (1 - row) * slotSize.y;
            int slot = i;

            var buttonRect = CreateRect("Fixer fragment " + (i + 1), tileGrid, new Vector2(x, y), tileSize);
            var background = buttonRect.gameObject.AddComponent<Image>();
            background.color = new Color(.25f, .33f, .39f, 1f);
            var button = buttonRect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.transition = Selectable.Transition.ColorTint;
            button.onClick.AddListener(() => SelectTile(slot));
            tileFrames[i] = background;

            tileImages[i] = CreateArtwork("Fragment image", buttonRect, villageImage, Vector2.zero, artworkSize);
        }

        ShuffleTiles();
        RefreshTiles();
    }

    private static Rect GetTileUv(int tile)
    {
        int row = tile / GridSize;
        int column = tile % GridSize;
        const float cell = 1f / GridSize;
        return new Rect(column * cell, (GridSize - 1 - row) * cell, cell, cell);
    }

    private void ShuffleTiles()
    {
        for (int i = 0; i < TileCount; i++)
        {
            tileOrder[i] = i;
        }

        for (int i = 0; i < 32; i++)
        {
            int first = Random.Range(0, TileCount);
            int second = Random.Range(0, TileCount);
            int old = tileOrder[first];
            tileOrder[first] = tileOrder[second];
            tileOrder[second] = old;
        }

        if (IsSolved())
        {
            tileOrder[0] = 1;
            tileOrder[1] = 0;
        }
    }

    private void SelectTile(int index)
    {
        if (puzzleSolved || transitioning)
        {
            return;
        }

        if (selectedTile < 0)
        {
            selectedTile = index;
        }
        else if (selectedTile == index)
        {
            selectedTile = -1;
        }
        else
        {
            int old = tileOrder[selectedTile];
            tileOrder[selectedTile] = tileOrder[index];
            tileOrder[index] = old;
            selectedTile = -1;
            puzzleSolved = IsSolved();
        }

        RefreshTiles();
        if (puzzleSolved)
        {
            CompletePuzzle().Forget();
        }
    }

    private bool IsSolved()
    {
        for (int i = 0; i < TileCount; i++)
        {
            if (tileOrder[i] != i)
            {
                return false;
            }
        }

        return true;
    }

    private void RefreshTiles()
    {
        for (int i = 0; i < TileCount; i++)
        {
            tileImages[i].uvRect = GetTileUv(tileOrder[i]);
            tileFrames[i].color = selectedTile == i
                ? new Color(.93f, .72f, .32f, 1f)
                : new Color(.25f, .33f, .39f, 1f);
        }
    }

    private async YarnTask CompletePuzzle()
    {
        transitioning = true;
        tileGrid.gameObject.SetActive(false);
        puzzleHint.gameObject.SetActive(false);
        restoredPicture.gameObject.SetActive(true);

        canvas.sortingOrder = 5;
        var runner = employeeId.dialogueRunner;
        if (runner != null && runner.YarnProject != null && runner.Dialogue.NodeExists(PuzzleSolvedNode))
        {
            await runner.StartDialogue(PuzzleSolvedNode);
            await runner.DialogueTask;
        }
        else
        {
            Debug.LogError("The Office Yarn project is missing " + PuzzleSolvedNode + ".", this);
        }

        if (this != null)
        {
            StartCoroutine(PlayLightningFlash());
        }
    }

    private IEnumerator PlayLightningFlash()
    {
        canvas.sortingOrder = 20;
        GameAudio.PlayGlitch();
        var flashRect = CreateFullScreenPanel("Lightning flash", new Color(.82f, .92f, 1f, .96f), true);
        var image = flashRect.GetComponent<Image>();

        yield return new WaitForSecondsRealtime(.08f);
        image.color = new Color(.82f, .92f, 1f, .06f);
        yield return new WaitForSecondsRealtime(.07f);
        image.color = new Color(.92f, .97f, 1f, .82f);
        yield return new WaitForSecondsRealtime(.09f);
        image.color = new Color(.82f, .92f, 1f, .18f);
        yield return new WaitForSecondsRealtime(.06f);
        image.color = Color.white;
        yield return new WaitForSecondsRealtime(.2f);

        sceneManager.NextScene();
    }

    private RectTransform CreateFullScreenPanel(string name, Color color, bool blocksRaycasts)
    {
        var rect = CreateRect(name, canvas.transform, Vector2.zero, Vector2.zero);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = blocksRaycasts;
        return rect;
    }

    private RawImage CreateArtwork(string name, Transform parent, Texture texture, Vector2 position, Vector2 size)
    {
        var rect = CreateRect(name, parent, position, size);
        var image = rect.gameObject.AddComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;
        return image;
    }

    private TextMeshProUGUI CreateLabel(Transform parent, string text, Vector2 position,
        Vector2 size, float fontSize, TextAlignmentOptions alignment, Color color)
    {
        var rect = CreateRect("Puzzle label", parent, position, size);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        return label;
    }

    private RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }
}
