using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

/// <summary>
/// Reveals a TMP_Text one character at a time. Put it on the same object as the text.
///
/// It uses maxVisibleCharacters, so rich-text tags like &lt;i&gt; or &lt;color&gt; are never
/// shown half-typed. It runs on unscaled time, so it still types while the game is paused.
///
/// Usage: Play(text) to start, Complete() to skip to the end, Finished fires when it's done
/// (whether it finished typing or Complete() was called).
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class Typewriter : MonoBehaviour
{
    [SerializeField, Min(1)] float charsPerSecond = 40f;
    [Tooltip("Extra pause after . , ! ? : ; (seconds). 0 = no pause.")]
    [SerializeField, Min(0)] float punctuationPause = 0.12f;

    [Header("Sound (optional)")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] typingSounds;
    [SerializeField, Range(0f, 1f)] float typingSfxVolume = 0.5f;
    [SerializeField] Vector2 typingSfxPitchRange = new Vector2(0.9f, 1.1f);
    [Tooltip("Play the blip on every Nth visible character.")]
    [SerializeField, Min(1)] int typingSfxInterval = 2;

    TMP_Text label;
    Coroutine routine;
    bool typing;

    /// <summary>Fires when the text is fully shown, by typing or by Complete().</summary>
    public event Action Finished;

    // Queries

    public bool IsTyping => typing;

    TMP_Text Label => label != null ? label : (label = GetComponent<TMP_Text>());

    // Unity lifecycle

    void OnDisable()
    {
        // Coroutines die with the object. Don't leave text half-hidden or IsTyping stuck on.
        if (!typing) return;
        typing = false;
        routine = null;
        Label.maxVisibleCharacters = int.MaxValue;
    }

    private void Start()
    {
        if (audioSource != null)
        {
            audioSource.volume = typingSfxVolume;
        }
    }

    // Commands

    /// <summary>Start typing <paramref name="text"/>. The object must be active.</summary>
    public void Play(string text, float charsPerSecondOverride = 0f)
    {
        StopTyping();
        Label.text = text ?? string.Empty;
        Label.maxVisibleCharacters = 0;

        float cps = charsPerSecondOverride > 0f ? charsPerSecondOverride : charsPerSecond;
        typing = true; // set before starting: empty text finishes inside StartCoroutine
        routine = StartCoroutine(TypeOut(cps));
    }

    /// <summary>Show the rest of the text right away.</summary>
    public void Complete()
    {
        if (!typing) return;
        StopTyping();
        Label.maxVisibleCharacters = int.MaxValue;
        Finished?.Invoke();
    }

    /// <summary>Stop typing and empty the text. Does not fire Finished.</summary>
    public void Clear()
    {
        StopTyping();
        Label.text = string.Empty;
        Label.maxVisibleCharacters = int.MaxValue;
    }

    void StopTyping()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        typing = false;
    }

    IEnumerator TypeOut(float cps)
    {
        Label.ForceMeshUpdate();
        TMP_TextInfo info = Label.textInfo;
        int total = info.characterCount; // visible characters only, tags excluded

        float progress = 0f;
        int visible = 0;

        while (visible < total)
        {
            progress += cps * Time.unscaledDeltaTime;
            int target = Mathf.Min((int)progress, total);
            bool blippedThisFrame = false;
            bool pause = false;

            while (visible < target)
            {
                char c = info.characterInfo[visible].character;
                visible++;

                if (!blippedThisFrame && !char.IsWhiteSpace(c) && visible % typingSfxInterval == 0)
                    blippedThisFrame = TryBlip();

                if (punctuationPause > 0f && visible < total && IsPausePunctuation(c))
                {
                    pause = true;
                    break;
                }
            }

            Label.maxVisibleCharacters = visible;

            if (pause)
            {
                yield return new WaitForSecondsRealtime(punctuationPause);
                progress = visible; // don't make up the paused time in a burst
            }
            else
            {
                yield return null;
            }
        }

        Label.maxVisibleCharacters = int.MaxValue;
        typing = false;
        routine = null;
        Finished?.Invoke();
    }

    bool TryBlip()
    {
        if (audioSource == null || typingSounds == null || typingSounds.Count() == 0) return false;

        audioSource.pitch = UnityEngine.Random.Range(
            typingSfxPitchRange.x,
            typingSfxPitchRange.y
        );

        audioSource.PlayOneShot(
            typingSounds.ElementAt(UnityEngine.Random.Range(0, typingSounds.Count()))
        );

        return true;
    }

    static bool IsPausePunctuation(char c) =>
        c == '.' || c == ',' || c == '!' || c == '?' || c == ':' || c == ';';
}
