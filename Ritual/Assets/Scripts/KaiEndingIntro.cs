using System.Collections;
using UnityEngine;

public sealed class KaiEndingIntro : MonoBehaviour
{
    [SerializeField] private SpriteRenderer monitor;
    [SerializeField] private Texture2D[] loadingFrames;
    [SerializeField] private Texture2D eyesClosed;
    [SerializeField] private Texture2D eyesOpen;
    [SerializeField] private AudioClip footsteps;

    private static readonly int ScreenTexture = Shader.PropertyToID("_ScreenTex");
    private static readonly int PortraitTexture = Shader.PropertyToID("_PortraitTex");
    private static readonly int PortraitReveal = Shader.PropertyToID("_PortraitReveal");

    public IEnumerator Play()
    {
        const float approachSeconds = 6f;
        const float frameSeconds = .27f;
        var screen = new MaterialPropertyBlock();
        monitor.GetPropertyBlock(screen);
        screen.SetTexture(PortraitTexture, eyesClosed);

        var audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = footsteps;
        audioSource.loop = true;
        audioSource.volume = .06f;
        var lowPass = gameObject.AddComponent<AudioLowPassFilter>();
        lowPass.cutoffFrequency = 650f;
        audioSource.Play();

        for (float elapsed = 0f; elapsed < approachSeconds; elapsed += Time.unscaledDeltaTime)
        {
            float approach = Mathf.SmoothStep(0f, 1f, elapsed / approachSeconds);
            float reveal = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.65f, approachSeconds, elapsed));
            int frame = Mathf.FloorToInt(elapsed / frameSeconds) % loadingFrames.Length;
            screen.SetTexture(ScreenTexture, loadingFrames[frame]);
            screen.SetFloat(PortraitReveal, reveal);
            monitor.SetPropertyBlock(screen);

            float stop = Mathf.InverseLerp(approachSeconds, approachSeconds - .24f, elapsed);
            audioSource.volume = Mathf.Lerp(.06f, .72f, approach) * stop;
            lowPass.cutoffFrequency = Mathf.Lerp(650f, 6800f, approach);
            yield return null;
        }

        audioSource.Stop();
        screen.SetFloat(PortraitReveal, 1f);
        screen.SetTexture(PortraitTexture, eyesOpen);
        monitor.SetPropertyBlock(screen);
        yield return new WaitForSecondsRealtime(.8f);
    }
}
