using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using Yarn.Unity;

public class GameAudio : MonoBehaviour
{
    private static GameAudio instance;
    private AudioSource music;
    private AudioSource officeMusic;
    private AudioSource effects;
    private AudioSource uiSounds;
    private AudioSource startSound;
    private AudioSource stairsSound;
    private AudioSource glitchSound;
    private readonly List<RaycastResult> hits = new List<RaycastResult>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateAudio()
    {
        if (instance != null)
        {
            return;
        }

        GameObject audioObject = new GameObject("GameAudio");
        DontDestroyOnLoad(audioObject);
        instance = audioObject.AddComponent<GameAudio>();
        instance.music = audioObject.AddComponent<AudioSource>();
        instance.music.loop = true;
        instance.music.volume = 0.4f;
        instance.officeMusic = audioObject.AddComponent<AudioSource>();
        instance.officeMusic.loop = true;
        instance.officeMusic.volume = 0.1f;
        instance.effects = audioObject.AddComponent<AudioSource>();
        instance.uiSounds = audioObject.AddComponent<AudioSource>();
        instance.uiSounds.ignoreListenerPause = true;
        instance.startSound = audioObject.AddComponent<AudioSource>();
        instance.stairsSound = audioObject.AddComponent<AudioSource>();
        instance.glitchSound = audioObject.AddComponent<AudioSource>();
        SceneManager.sceneLoaded += instance.OnSceneLoaded;
        instance.OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var runner in root.GetComponentsInChildren<DialogueRunner>(true))
            {
                runner.onDialogueStart.AddListener(PlayDialogueSound);
            }
        }
        startSound.Stop();
        stairsSound.Stop();
        glitchSound.Stop();
        bool officeScene = scene.name == "Office" || scene.name == "EndingOffice" || scene.name == "EndingKaiSacrifice";
        if (officeScene)
        {
            officeMusic.clip = Resources.Load<AudioClip>("OfficeMusic");
            if (officeMusic.clip != null)
            {
                officeMusic.Play();
            }
        }
        else
        {
            officeMusic.Stop();
        }

        if (scene.name == "ContentWarning")
        {
            startSound.clip = Resources.Load<AudioClip>("Gamestart");
            if (startSound.clip != null)
            {
                startSound.Play();
            }
        }
        string track = scene.name == "StartScene" ? "Temple1BackGround" :
            officeScene ? "OfficeBackground" :
            (scene.name == "Village" || scene.name == "Act2Village" ? "VillageBackground" : null);
        music.volume = officeScene ? 0.6f : 0.4f;
        AudioClip clip = track == null ? null : Resources.Load<AudioClip>(track);
        if (music.clip == clip)
        {
            return;
        }

        music.Stop();
        music.clip = clip;
        if (clip != null)
        {
            music.Play();
        }
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0) || EventSystem.current == null)
        {
            return;
        }

        var pointer = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        hits.Clear();
        EventSystem.current.RaycastAll(pointer, hits);
        if (hits.Count == 0)
        {
            return;
        }

        Button button = hits[0].gameObject.GetComponentInParent<Button>();
        hits.Clear();
        if (button != null && button.IsActive() && button.IsInteractable())
        {
            PlayUI();
        }
    }

    private void PlayDialogueSound()
    {
        PlayEffect("Dialogue");
    }

    public static void PlayUI()
    {
        if (instance == null)
        {
            return;
        }

        var clip = Resources.Load<AudioClip>("UI");
        if (clip != null)
        {
            instance.uiSounds.PlayOneShot(clip);
        }
    }

    public static void PlayGlitch()
    {
        if (instance == null)
        {
            return;
        }

        instance.glitchSound.clip = Resources.Load<AudioClip>("Glitch");
        if (instance.glitchSound.clip != null)
        {
            instance.glitchSound.Play();
        }
    }

    public static void PlayEffect(string clipName)
    {
        if (instance == null)
        {
            return;
        }

        AudioClip clip = Resources.Load<AudioClip>(clipName);
        if (clip == null)
        {
            return;
        }

        if (clipName == "Stairs")
        {
            instance.stairsSound.clip = clip;
            instance.stairsSound.Play();
        }
        else
        {
            instance.effects.PlayOneShot(clip);
        }
    }

    private void OnDestroy()
    {
        if (instance != this)
        {
            return;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
        instance = null;
    }
}
