using UnityEngine;

public sealed class BuddhaHeadFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private SpriteRenderer head;
    [SerializeField] private Sprite front;
    [SerializeField] private Sprite left;
    [SerializeField] private Sprite right;
    [SerializeField] private Sprite profile;
    [SerializeField] private float turnDelay = .18f;

    private float previousOffset;
    private float followAfter = float.PositiveInfinity;

    private void Start()
    {
        previousOffset = player.position.x - transform.position.x;
    }

    private void LateUpdate()
    {
        float offset = player.position.x - transform.position.x;
        if (float.IsPositiveInfinity(followAfter) &&
            ((previousOffset < 0 && offset >= 0) || (previousOffset > 0 && offset <= 0)))
        {
            followAfter = Time.time + turnDelay;
        }
        previousOffset = offset;

        if (Time.time < followAfter)
        {
            return;
        }

        float distance = Mathf.Abs(offset);
        head.sprite = distance < .25f ? front : distance > 2.5f ? profile : offset < 0 ? left : right;
        head.flipX = head.sprite == profile && offset < 0;
    }
}
