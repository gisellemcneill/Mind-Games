using UnityEngine;
using TMPro;

public class Typewriter : MonoBehaviour
{
    [SerializeField] float charsPerSecond = 40f; 
    [SerializeField] float punctuationPause = 0.12f; 

    [Header("Typing Sound")]
    [SerializeField] AudioSource audioSource; 
    [SerializeField] AudioClip[] typingSounds; 
    [SerializeField] float typingSfxVolume = 0.5f; 
    [SerializeField] int typingSfxInterval = 2; 

    private TMP_Text dialogueText; 
    private int totalLetters; 
    private int visibleLetters; 
    private float letterTimer;

    public bool IsTyping { get; private set; } 

    void Awake()
    {
        dialogueText = GetComponent<TMP_Text>();
    }

  
    public void Play(string text)
    {
        dialogueText.text = text;
        dialogueText.ForceMeshUpdate(); 
        totalLetters = dialogueText.textInfo.characterCount;

        visibleLetters = 0;
        dialogueText.maxVisibleCharacters = 0; 
        letterTimer = 1f / charsPerSecond;

        IsTyping = totalLetters > 0; 
    }

    public void Complete()
    {
        visibleLetters = totalLetters;
        dialogueText.maxVisibleCharacters = totalLetters;
        IsTyping = false;
    }

    void Update()
    {

        if (!IsTyping)
        {
            return;
        }

        letterTimer -= Time.unscaledDeltaTime;

        if (letterTimer <= 0)
        {
            visibleLetters++;
            dialogueText.maxVisibleCharacters = visibleLetters;

            char letter = dialogueText.textInfo.characterInfo[visibleLetters - 1].character;
            PlayTypingSound(letter);

            letterTimer = 1f / charsPerSecond;
            if (letter == '.' || letter == ',' || letter == '!' || letter == '?')
            {
                letterTimer += punctuationPause;
            }

            if (visibleLetters >= totalLetters)
            {
                IsTyping = false;
            }
        }
    }

    void PlayTypingSound(char letter)
    {

        if (audioSource == null || typingSounds == null || typingSounds.Length == 0)
        {
            return;
        }
        if (char.IsWhiteSpace(letter) || visibleLetters % typingSfxInterval != 0)
        {
            return;
        }

        AudioClip clip = typingSounds[Random.Range(0, typingSounds.Length)];
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip, typingSfxVolume);
    }
}