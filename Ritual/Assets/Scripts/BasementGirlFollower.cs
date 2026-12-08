using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public sealed class BasementGirlFollower : MonoBehaviour
{
    [SerializeField] private SpriteRenderer character;
    [SerializeField] private Sprite[] riseFrames;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField, Min(.1f)] private float followDistance = 1.55f;
    [SerializeField, Min(.1f)] private float riseDuration = .85f;
    [SerializeField, Min(.1f)] private float strideLength = 2.1f;

    private const float PositionTolerance = .001f;
    private const string CompanionPrefab = "BasementGirl";
    private readonly Queue<float> trail = new Queue<float>();
    private PlayerMovement player;
    private PlayerMovement arrivingPlayer;
    private SpriteRenderer playerSprite;
    private Animator playerAnimator;
    private float lastPlayerX;
    private float trailLength;
    private float riseTime;
    private float strideProgress;

    public static bool HasStayedBehind { get; set; }

    [YarnCommand("girl_stay_behind")]
    public static void StayBehind()
    {
        HasStayedBehind = true;
        foreach (var girl in FindObjectsByType<BasementGirlFollower>(FindObjectsInactive.Include))
        {
            girl.player = null;
            girl.arrivingPlayer = null;
            girl.trail.Clear();
            girl.trailLength = 0f;
            girl.ShowStanding();
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneArrival()
    {
        SceneManager.sceneLoaded -= AddCompanionToScene;
        SceneManager.sceneLoaded += AddCompanionToScene;
    }

    private static void AddCompanionToScene(Scene scene, LoadSceneMode mode)
    {
        // Basement owns the girl before her conversation. Other rooms only need her after she joins.
        if (!ClueBoardUI.eleventhClueUnlocked || HasStayedBehind || scene.name == "Basement")
        {
            return;
        }

        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject == null || playerObject.scene != scene ||
            !playerObject.TryGetComponent(out PlayerMovement leader))
        {
            return;
        }

        var prefab = Resources.Load<GameObject>(CompanionPrefab);
        if (prefab == null || !prefab.TryGetComponent(out BasementGirlFollower followerPrefab))
        {
            Debug.LogError("The BasementGirl companion prefab is missing or has no follower.");
            return;
        }

        var companion = Instantiate(followerPrefab);
        if (companion.gameObject.scene != scene)
        {
            SceneManager.MoveGameObjectToScene(companion.gameObject, scene);
        }
        companion.arrivingPlayer = leader;
    }

    private void Start()
    {
        // The save system applies the player's position in sceneLoaded before Start runs.
        if (arrivingPlayer != null)
        {
            RestoreFollowing(arrivingPlayer);
            arrivingPlayer = null;
        }
        else
        {
            var leader = FindFirstObjectByType<PlayerMovement>();
            if (leader != null)
            {
                MatchPlayer(leader);
            }
        }
    }

    public void BeginFollowing(PlayerMovement leader)
    {
        if (player != null || leader == null || HasStayedBehind)
        {
            return;
        }

        player = leader;
        MatchPlayer(leader);
        lastPlayerX = transform.position.x;
        RecordPlayerPosition();
        character.flipX = lastPlayerX < transform.position.x;
    }

    public void RestoreFollowing(PlayerMovement leader)
    {
        if (leader == null || HasStayedBehind)
        {
            return;
        }

        MatchPlayer(leader);
        var leaderPosition = leader.transform.position;
        float behind = leaderPosition.x + (leader.FacesLeft ? followDistance : -followDistance);
        var camera = Camera.main;
        if (camera != null && camera.TryGetComponent(out PlayerCamera followCamera) &&
            followCamera.player == leader.transform && followCamera.background != null)
        {
            var background = followCamera.background.bounds;
            float edgeClearance = character.bounds.extents.x;
            behind = Mathf.Clamp(behind, background.min.x + edgeClearance, background.max.x - edgeClearance);
        }

        transform.position = new Vector3(behind, transform.position.y, leaderPosition.z + .1f);
        trail.Clear();
        trailLength = 0f;
        player = null;
        BeginFollowing(leader);
        character.flipX = leader.FacesLeft;
        riseTime = riseDuration;
        ShowStanding();
    }

    private void LateUpdate()
    {
        if (player == null || Time.deltaTime == 0f)
        {
            return;
        }

        RecordPlayerPosition();
        if (playerSprite != null)
        {
            character.sortingLayerID = playerSprite.sortingLayerID;
            character.sortingOrder = playerSprite.sortingOrder;
        }
        if (playerAnimator != null && playerAnimator.GetBool("IsCrouching"))
        {
            character.sprite = riseFrames[0];
            riseTime = 0f;
            strideProgress = 0f;
            return;
        }
        if (riseTime < riseDuration)
        {
            riseTime = Mathf.Min(riseTime + Time.deltaTime, riseDuration);
            int frame = Mathf.Min((int)(riseTime / riseDuration * riseFrames.Length), riseFrames.Length - 1);
            character.sprite = riseFrames[frame];
            return;
        }

        Vector3 position = transform.position;
        float previousX = position.x;
        if (player.canMove)
        {
            position.x = AdvanceAlongTrail(position.x, (player.moveSpeed + 1.5f) * Time.deltaTime);
            transform.position = position;
        }

        float movement = position.x - previousX;
        if (Mathf.Abs(movement) <= PositionTolerance)
        {
            ShowStanding();
            return;
        }

        character.flipX = movement < 0f;
        strideProgress = Mathf.Repeat(strideProgress + Mathf.Abs(movement) / strideLength, 1f);
        character.sprite = walkFrames[(int)(strideProgress * walkFrames.Length)];
    }

    private void RecordPlayerPosition()
    {
        float playerX = player.transform.position.x;
        float distance = Mathf.Abs(playerX - lastPlayerX);
        if (distance > PositionTolerance)
        {
            trail.Enqueue(playerX);
            trailLength += distance;
            lastPlayerX = playerX;
        }
    }

    private void MatchPlayer(PlayerMovement leader)
    {
        playerSprite = leader.GetComponent<SpriteRenderer>();
        playerAnimator = leader.GetComponent<Animator>();
        if (playerSprite == null || playerSprite.sprite == null)
        {
            return;
        }

        Bounds leaderBounds = VisibleBounds(playerSprite.sprite);
        Bounds standingBounds = VisibleBounds(riseFrames[riseFrames.Length - 1]);
        float height = leaderBounds.size.y * Mathf.Abs(playerSprite.transform.lossyScale.y);
        float currentHeight = standingBounds.size.y * Mathf.Abs(character.transform.lossyScale.y);
        if (currentHeight > PositionTolerance)
        {
            transform.localScale *= height / currentHeight;
        }

        Vector3 position = transform.position;
        position.y = playerSprite.transform.TransformPoint(leaderBounds.min).y -
            standingBounds.min.y * character.transform.lossyScale.y;
        transform.position = position;
        character.sortingLayerID = playerSprite.sortingLayerID;
        character.sortingOrder = playerSprite.sortingOrder;
    }

    private static Bounds VisibleBounds(Sprite sprite)
    {
        var points = new List<Vector2>();
        Bounds bounds = sprite.bounds;
        bool first = true;
        for (int i = 0; i < sprite.GetPhysicsShapeCount(); i++)
        {
            sprite.GetPhysicsShape(i, points);
            foreach (Vector2 point in points)
            {
                if (first)
                {
                    bounds = new Bounds(point, Vector3.zero);
                    first = false;
                }
                else
                {
                    bounds.Encapsulate(point);
                }
            }
        }
        return bounds;
    }

    private float AdvanceAlongTrail(float currentX, float maxDistance)
    {
        // Follow the recorded turns while leaving the final stretch of the route between the two characters.
        float remaining = Mathf.Min(maxDistance, trailLength - followDistance);
        while (remaining > PositionTolerance && trail.Count > 0)
        {
            float nextX = trail.Peek();
            float newX = Mathf.MoveTowards(currentX, nextX, remaining);
            float distance = Mathf.Abs(newX - currentX);
            trailLength -= distance;
            remaining -= distance;
            currentX = newX;
            if (currentX == nextX)
            {
                trail.Dequeue();
            }
        }
        return currentX;
    }

    private void ShowStanding()
    {
        character.sprite = riseFrames[riseFrames.Length - 1];
        strideProgress = 0f;
    }
}
