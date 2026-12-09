using UnityEngine;

public sealed class BuddhaEyeTracking : MonoBehaviour
{
    [System.Serializable]
    private struct Statue
    {
        public SpriteRenderer artwork;
        public Vector2 leftSocket;
        public Vector2 rightSocket;
        public Vector2 eyeSize;
    }

    private struct Eye
    {
        public Transform socket;
        public Transform pupil;
        public Vector2 size;
    }

    [SerializeField] private Transform player;
    [SerializeField] private Statue[] statues;

    private Eye[] eyes;
    private Sprite eyeball;
    private Sprite iris;

    private void Awake()
    {
        eyeball = CreateEyeSprite(false);
        iris = CreateEyeSprite(true);
        eyes = new Eye[statues.Length * 2];
        for (int i = 0; i < statues.Length; i++)
        {
            var statue = statues[i];
            eyes[i * 2] = AttachEye(statue, statue.leftSocket, "Left");
            eyes[i * 2 + 1] = AttachEye(statue, statue.rightSocket, "Right");
        }
        AimEyes(1f);
    }

    private void LateUpdate()
    {
        AimEyes(1f - Mathf.Exp(-16f * Time.deltaTime));
    }

    private void AimEyes(float blend)
    {
        Vector3 target = player.position + Vector3.up * 1.7f;
        foreach (var eye in eyes)
        {
            Vector3 relative = eye.socket.parent.InverseTransformPoint(target) - eye.socket.localPosition;
            var aim = new Vector2(relative.x, relative.y * .5f) / Mathf.Max(7f, relative.magnitude);
            Vector2 offset = Vector2.Scale(aim, eye.size * .26f);
            eye.pupil.localPosition = Vector2.Lerp(eye.pupil.localPosition, offset, blend);
        }
    }

    private Eye AttachEye(Statue statue, Vector2 position, string side)
    {
        var socket = new GameObject(side + " Eyeball").transform;
        socket.SetParent(statue.artwork.transform, false);
        socket.localPosition = position;
        var ball = AddSprite("Sclera", socket, eyeball, statue.artwork, 1);
        ball.localScale = new Vector3(statue.eyeSize.x, statue.eyeSize.y, 1f);
        var pupil = AddSprite("Iris", socket, iris, statue.artwork, 2);
        pupil.localScale = new Vector3(statue.eyeSize.x * .49f, statue.eyeSize.y * .83f, 1f);
        return new Eye { socket = socket, pupil = pupil, size = statue.eyeSize };
    }

    private static Transform AddSprite(string objectName, Transform parent, Sprite sprite, SpriteRenderer source, int layerOffset)
    {
        var display = new GameObject(objectName, typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
        display.transform.SetParent(parent, false);
        display.sprite = sprite;
        display.sharedMaterial = source.sharedMaterial;
        display.sortingLayerID = source.sortingLayerID;
        display.sortingOrder = source.sortingOrder + layerOffset;
        return display.transform;
    }

    private static Sprite CreateEyeSprite(bool pupil)
    {
        const int size = 48;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        var rim = new Color(.15f, .088f, .065f);
        var cream = new Color(.65f, .54f, .37f);
        var amber = new Color(.45f, .21f, .09f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                var position = new Vector2((x + .5f) / size - .5f, (y + .5f) / size - .5f) * 2f;
                float radius = position.magnitude;
                float shade = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f - radius * .82f + position.y * .12f));
                Color color = Color.Lerp(rim, cream, shade);
                if (pupil)
                {
                    color = Color.Lerp(amber, new Color(.055f, .028f, .023f), 1f - Feather(.39f, .68f, radius));
                    float glint = 1f - Feather(.10f, .29f, Vector2.Distance(position, new Vector2(-.29f, .34f)));
                    color = Color.Lerp(color, cream, glint * .75f);
                }
                color.a = 1f - Feather(.82f, 1f, radius);
                pixels[y * size + x] = color;
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(.5f, .5f), size);
    }

    private static float Feather(float start, float end, float radius)
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, radius));
    }

    private void OnDestroy()
    {
        if (eyeball != null)
        {
            Destroy(eyeball.texture);
            Destroy(eyeball);
        }
        if (iris != null)
        {
            Destroy(iris.texture);
            Destroy(iris);
        }
    }
}
