using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public AudioSource _SFXNoiseSource;
    public AudioSource _audioSource;
    public AudioSource _musicAudioSource;
    public AudioClip[] _slapDrawAudioClips;
    public AudioClip[] _slapP1WinsClips;
    public AudioClip[] _slapP2WinsClips;
    public AudioClip[] _preRoundClips;
    public AudioClip[] _inRoundDrawClips;
    public AudioClip[] _fakeOutClips;
    public AudioClip[] _falseStartClips;
    public AudioClip preRoundMusicClip;
    public AudioClip postRoundMusicClip;
    public AudioClip inRoundReadyStinger;
    public AudioClip slappedStinger;
    public AudioClip clip;
    public float clipLength = 0;

    private void OnEnable()
    {
        EventManager.OnSlap += SlapSFXAudioSequence;
        EventManager.OnCanSlap += SlapDrawDialogAudioSequence;
        EventManager.OnSlap += SlappedDialogAudioSequence;
        EventManager.OnFault += FaultDialogAudioSequence;
        EventManager.OnPreRoundStart += PreRoundDialogAudioSequence;
        EventManager.OnPreRoundStart += musicHandler;
        EventManager.OnInRoundStart += InRoundDialogAudioSequence;
        EventManager.OnInRoundStart += readySFXAudioSequence;
        EventManager.OnInRoundStart += musicHandler;
        EventManager.OnFakeTrigger += FakeOutDialogAudioSequence;
        EventManager.OnPostRoundStart += musicHandler;
    }

    private void OnDisable()
    {
        EventManager.OnSlap -= SlapSFXAudioSequence;
        EventManager.OnSlap -= SlappedDialogAudioSequence;
        EventManager.OnCanSlap -= SlapDrawDialogAudioSequence;
        EventManager.OnPreRoundStart -= PreRoundDialogAudioSequence;
        EventManager.OnPreRoundStart -= musicHandler;
        EventManager.OnInRoundStart -= InRoundDialogAudioSequence;
        EventManager.OnInRoundStart -= readySFXAudioSequence;
        EventManager.OnInRoundStart -= musicHandler;
        EventManager.OnFakeTrigger -= FakeOutDialogAudioSequence;
        EventManager.OnPostRoundStart -= musicHandler;
    }

    private void musicHandler()
    {
        if (GameManager.Instance.currentState == GameManager.RoundState.PRE_ROUND)
        {
            if (_musicAudioSource.isPlaying)
            {
                _musicAudioSource.Stop();
            }
            _musicAudioSource.clip = preRoundMusicClip;
            _musicAudioSource.loop = true;
            _musicAudioSource.Play();
        }
        else if (GameManager.Instance.currentState == GameManager.RoundState.POST_ROUND)
        {
            Debug.Log(
                "AUDIOMANAGER heard that I entered Post round and am trying to change the music"
            );
            if (_musicAudioSource.isPlaying)
            {
                _musicAudioSource.Stop();
            }
            _musicAudioSource.clip = postRoundMusicClip;
            _musicAudioSource.loop = false;
            _musicAudioSource.PlayDelayed(clipLength);
        }
        else
        {
            if (_musicAudioSource.isPlaying)
            {
                _musicAudioSource.Stop();
            }
        }
    }

    private void SlapSFXAudioSequence(int player)
    {
        if (!_SFXNoiseSource.isPlaying)
            _SFXNoiseSource.volume = 1;
        _SFXNoiseSource.pitch = Random.Range(0.9f, 1.1f);
        _SFXNoiseSource.PlayOneShot(slappedStinger);
    }

    private void readySFXAudioSequence()
    {
        readySFXFunction();
    }

    private void readySFXFunction()
    {
        if (!_SFXNoiseSource.isPlaying)
            _SFXNoiseSource.volume = 0.4f;
        _SFXNoiseSource.pitch = 1;
        _SFXNoiseSource.PlayOneShot(inRoundReadyStinger);
    }

    private void SlappedDialogAudioSequence(int player)
    {
        if (player == 1)
            PlayRandomClipWithDelay(_slapP1WinsClips);
        if (player == 2)
            PlayRandomClipWithDelay(_slapP2WinsClips);
    }

    private void FaultDialogAudioSequence(int player)
    {
        StartCoroutine(FaultSequence(_falseStartClips, player));
    }

    private IEnumerator FaultSequence(AudioClip[] playerFaultClip, int player)
    {
        if (player == 1)
        {
            PlayRandomClip(playerFaultClip);
            yield return new WaitForSeconds(clipLength);
            if (GameManager.Instance.p1FalseStartCount >= GameManager.Instance.maxFalseStarts)
            {
                PlayRandomClipWithDelay(_slapP2WinsClips);
            }
        }

        if (player == 2)
        {
            PlayRandomClip(playerFaultClip);
            yield return new WaitForSeconds(clipLength);
            if (GameManager.Instance.p2FalseStartCount >= GameManager.Instance.maxFalseStarts)
            {
                PlayRandomClipWithDelay(_slapP1WinsClips);
            }
        }
    }

    private void PreRoundDialogAudioSequence()
    {
        Debug.Log("I heard pre round so I want to play a sound");
        if (GameManager.Instance.isWinReset)
            PlayRandomClipWithDelay(_preRoundClips);
    }

    private void SlapDrawDialogAudioSequence()
    {
        PlayRandomClip(_slapDrawAudioClips);
    }

    private void FakeOutDialogAudioSequence()
    {
        PlayRandomClip(_fakeOutClips);
    }

    private void InRoundDialogAudioSequence()
    {
        Debug.Log("Playing a Ready Sound");
        PlayRandomClip(_inRoundDrawClips);
    }

    void PlayRandomClip(AudioClip[] audioArrays)
    {
        if (audioArrays == null || audioArrays.Length == 0)
            return;

        clip = audioArrays[Random.Range(0, audioArrays.Length)];

        _audioSource.PlayOneShot(clip);

        clipLength = _audioSource.clip.length;
    }

    public void PlayRandomClipWithDelay(AudioClip[] audioArrays)
    {
        if (audioArrays == null || audioArrays.Length == 0)
            return;

        float delay = 2;

        if (GameManager.Instance.currentState == GameManager.RoundState.PRE_ROUND)
            delay = 0.5f;

        StartCoroutine(PlayClipAfterDelayCoroutine(audioArrays, delay));
    }

    private IEnumerator PlayClipAfterDelayCoroutine(AudioClip[] audioArrays, float delay)
    {
        //Debug.Log("Delay amount is " + delay);

        yield return new WaitForSeconds(delay);

        clip = audioArrays[Random.Range(0, audioArrays.Length)];
        clipLength = _audioSource.clip.length;
        //Debug.Log("Delay is done and clip is assigned as " + clip);
        _audioSource.PlayOneShot(clip);
    }
}
