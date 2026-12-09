using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Ritual.Tests
{
    public sealed class MorsePuzzleTest : MonoBehaviour
    {
        public static readonly string[] Codes = { "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----." };
        private RitualTestScene host;
        private AudioSource source;
        private AudioClip dot, dash;
        private TextMeshProUGUI entryLabel, playbackLabel;
        private TextMeshProUGUI[] telephoneDigits;
        private string entered = "", answer;
        private Coroutine playback;
        private bool wasPaused;
        private const float Unit = .2f;
        private const int CodeLength = 4;
        private const float ArtworkWidth = 1920f;
        private const float ArtworkHeight = 1080f;
        private float digitGap = Unit * 3f;

        private static readonly Rect[] KeyBounds =
        {
            new Rect(572, 302, 87, 78), new Rect(444, 567, 91, 78),
            new Rect(578, 566, 87, 78), new Rect(708, 567, 91, 79),
            new Rect(433, 480, 91, 78), new Rect(575, 478, 87, 78),
            new Rect(715, 478, 91, 79), new Rect(423, 391, 91, 78),
            new Rect(573, 390, 87, 78), new Rect(721, 391, 91, 79)
        };
        public string Answer => answer;
        public string Entered => entered;
        public bool Solved
        {
            get;
            private set;
        }
        public bool Playing => playback != null;

        private void InitializeAudio(RitualTestScene owner)
        {
            host = owner;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            dot = Tone(Unit);
            dash = Tone(Unit * 3);
        }

        public void Initialize(RitualTestScene owner)
        {
            InitializeAudio(owner);
            var ui = host.UI;
            ui.Label(ui.Root, "Listen to the signal and enter the four-digit code.", 32, 140, 1200, 40);
            ui.Panel(ui.Root, "Codebook", 850, 195, 360, 435, new Color(.17f, .23f, .3f));
            ui.Label(ui.Root, "MORSE CODE BOOK", 875, 210, 310, 42, 25);
            string book = "";
            for (int i = 0; i < 10; i++)
            {
                book += $"{i}     {Codes[i]}\n";
            }

            var bookLabel = ui.Label(ui.Root, book, 900, 262, 280, 335, 24);
            bookLabel.fontStyle = FontStyles.Bold;
            ui.Label(ui.Root, "DOT = 1 beat / DASH = 3 beats", 865, 597, 330, 30, 17);
            ui.Button(ui.Root, "Play / Replay signal", 70, 200, 350, 55, PlaySignal);
            ui.Button(ui.Root, "Stop", 440, 200, 180, 55, StopSignal);
            playbackLabel = ui.Label(ui.Root, "", 70, 270, 700, 55, 23);
            entryLabel = ui.Label(ui.Root, "", 70, 330, 700, 60, 32);
            for (int i = 0; i < 10; i++)
            {
                int digit = i;
                ui.Button(ui.Root, i.ToString(), 70 + i % 5 * 130, 405 + i / 5 * 65, 115, 55, () => EnterDigit(digit));
            }
            ui.Button(ui.Root, "Backspace", 70, 550, 200, 55, Backspace);
            ui.Button(ui.Root, "Submit", 290, 550, 200, 55, Submit);
            ui.Button(ui.Root, "New code", 510, 550, 200, 55, ResetPuzzle);
            ResetPuzzle();
        }

        public void InitializeTelephone(RitualTestScene owner, Texture2D telephone, Texture2D[] numberKeys,
            Texture2D playKey, Texture2D stopKey, Texture2D submitKey)
        {
            InitializeAudio(owner);
            digitGap = Unit * 8f;

            var ui = host.UI;
            ui.Root.GetComponent<CanvasScaler>().referenceResolution = new Vector2(ArtworkWidth, ArtworkHeight);
            ui.Root.gameObject.AddComponent<Image>().color = Color.black;
            var phone = ui.Rect("Telephone", ui.Root, 0, 0, ArtworkWidth, ArtworkHeight);
            phone.anchorMin = phone.anchorMax = phone.pivot = new Vector2(.5f, .5f);
            phone.anchoredPosition = Vector2.zero;
            phone.gameObject.AddComponent<RawImage>().texture = telephone;

            for (int i = 0; i < KeyBounds.Length; i++)
            {
                int digit = i;
                AddArtworkButton(phone, digit.ToString(), numberKeys[i], KeyBounds[i], () => EnterDigit(digit));
            }
            AddArtworkButton(phone, "Play", playKey, new Rect(1305, 609, 165, 81), PlaySignal);
            AddArtworkButton(phone, "Stop", stopKey, new Rect(1529, 615, 165, 81), StopSignal);
            AddArtworkButton(phone, "#", submitKey, new Rect(724, 304, 91, 79), Submit);

            telephoneDigits = new TextMeshProUGUI[CodeLength];
            var digitSlots = new[] { new Vector2(481, 356), new Vector2(585, 354),
                new Vector2(690, 351), new Vector2(791, 352) };
            for (int i = 0; i < CodeLength; i++)
            {
                var slot = digitSlots[i];
                var label = ui.Label(phone, "", slot.x - 36f, slot.y - 64f, 72f, 60f, 52);
                label.alignment = TextAlignmentOptions.Bottom;
                label.color = new Color(.95f, .85f, .67f);
                telephoneDigits[i] = label;
            }
            ResetPuzzle();
        }

        private void AddArtworkButton(RectTransform phone, string name, Texture2D artwork, Rect bounds, Action click)
        {
            var hitArea = host.UI.Panel(phone, name, bounds.x, ArtworkHeight - bounds.yMax,
                bounds.width, bounds.height, Color.clear, true);
            var uv = new Rect(bounds.x / ArtworkWidth, bounds.y / ArtworkHeight,
                bounds.width / ArtworkWidth, bounds.height / ArtworkHeight);
            var shadow = CreateKeyLayer(hitArea, "Shadow", artwork, uv, new Vector2(2f, -4f));
            var face = CreateKeyLayer(hitArea, "Face", artwork, uv, Vector2.zero);
            var button = hitArea.gameObject.AddComponent<TelephoneKeyButton>();
            button.SetArtwork(face, shadow);
            button.onClick.AddListener(() => click());
        }

        private RawImage CreateKeyLayer(RectTransform key, string name, Texture2D artwork, Rect uv, Vector2 offset)
        {
            var rect = host.UI.Rect(name, key, 0f, 0f, key.sizeDelta.x, key.sizeDelta.y);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = offset;
            var layer = rect.gameObject.AddComponent<RawImage>();
            layer.texture = artwork;
            layer.uvRect = uv;
            layer.raycastTarget = false;
            return layer;
        }

        public void ResetPuzzle()
        {
            StopSignal();
            Solved = false;
            entered = "";
            answer = "";
            for (int i = 0; i < CodeLength; i++)
            {
                answer += Random.Range(0, 10).ToString();
            }

            RefreshEntry();
            if (host.Status != null)
            {
                host.Status.text = "";
            }
        }

        public void EnterDigit(int digit)
        {
            if (host.Blocked || Solved || entered.Length >= CodeLength || digit < 0 || digit > 9)
            {
                return;
            }

            entered += digit.ToString();
            RefreshEntry();
        }
        public void Backspace()
        {
            if (host.Blocked || Solved || entered.Length == 0)
            {
                return;
            }

            entered = entered.Substring(0, entered.Length - 1);
            RefreshEntry();
        }
        private void RefreshEntry()
        {
            if (telephoneDigits != null)
            {
                for (int i = 0; i < telephoneDigits.Length; i++)
                {
                    telephoneDigits[i].text = i < entered.Length ? entered[i].ToString() : "";
                }
            }
            else
            {
                entryLabel.text = "CODE:  " + entered.PadRight(CodeLength, '_');
            }
        }

        public void Submit()
        {
            if (host.Blocked || Solved)
            {
                return;
            }

            Solved = entered == answer;
            if (Solved)
            {
                StopSignal();
            }
            else if (telephoneDigits != null)
            {
                entered = "";
                RefreshEntry();
            }
            if (host.Status != null)
            {
                host.Status.text = Solved ? "Correct code." : "Incorrect code. Try again.";
            }
        }
        public void PlaySignal()
        {
            if (host.Blocked || Solved)
            {
                return;
            }

            StopSignal();
            playback = StartCoroutine(Transmit());
        }
        public void StopSignal()
        {
            if (playback != null)
            {
                StopCoroutine(playback);
            }

            playback = null;
            if (source != null)
            {
                source.Stop();
            }

            if (playbackLabel != null)
            {
                playbackLabel.text = "";
            }
        }
        private IEnumerator Transmit()
        {
            if (playbackLabel != null)
            {
                playbackLabel.text = "Get ready...";
            }

            yield return Wait(Unit * 5);
            for (int i = 0; i < answer.Length; i++)
            {
                if (playbackLabel != null)
                {
                    playbackLabel.text = $"Listening: digit {i + 1} / {CodeLength}";
                }

                string code = Codes[answer[i] - '0'];
                for (int j = 0; j < code.Length; j++)
                {
                    source.clip = code[j] == '.' ? dot : dash;
                    source.volume = host.Volume;
                    source.Play();
                    yield return Wait(code[j] == '.' ? Unit : Unit * 3);
                    source.Stop();
                    if (j < code.Length - 1)
                    {
                        yield return Wait(Unit);
                    }
                }
                if (i < answer.Length - 1)
                {
                    yield return Wait(digitGap);
                }
            }
            if (playbackLabel != null)
            {
                playbackLabel.text = "Signal complete.";
            }

            playback = null;
        }
        private IEnumerator Wait(float seconds)
        {
            float elapsed = 0;
            while (elapsed < seconds)
            {
                yield return null;
                if (!host.Paused)
                {
                    elapsed += Time.deltaTime;
                }
            }
        }
        private void Update()
        {
            if (host == null)
            {
                return;
            }

            source.volume = host.Volume;
            if (host.Paused && !wasPaused)
            {
                source.Pause();
            }
            else if (!host.Paused && wasPaused)
            {
                source.UnPause();
            }

            wasPaused = host.Paused;
        }
        private static AudioClip Tone(float duration)
        {
            const int rate = 44100;
            var clip = AudioClip.Create("Morse_Tone", Mathf.RoundToInt(duration * rate), 1, rate, false);
            var samples = new float[clip.samples];
            for (int i = 0; i < samples.Length; i++)
            {
                float fade = Mathf.Min(1, Mathf.Min(i, samples.Length - 1 - i) / (rate * .008f));
                samples[i] = Mathf.Sin(2 * Mathf.PI * 650 * i / rate) * .35f * fade;
            }
            clip.SetData(samples, 0);
            return clip;
        }
        private void OnDisable()
        {
            StopSignal();
        }
        private void OnDestroy()
        {
            if (dot != null)
            {
                Destroy(dot);
            }

            if (dash != null)
            {
                Destroy(dash);
            }
        }
    }
}
