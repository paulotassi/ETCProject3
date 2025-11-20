using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("UI Elements")]
    public TMP_Text p1_ReadyText;
    public TMP_Text p2_ReadyText;
    public TMP_Text goText;
    public TMP_Text p1_WinStreakText;
    public TMP_Text p2_WinStreakText;
    public Sprite[] _hatImage;
    public GameObject[] _p1Hats;
    public GameObject[] _p2Hats;
    public GameObject OnReadyTimelineObject;
    public GameObject SlapDrawUIObject;
    public GameObject SlapUIObject;
    public VideoPlayer backGroundVideoHolder;
    public VideoClip preRoundClip;
    public VideoClip inRoundClip;
    public VideoClip postRoundP2WinRoundClip;
    public VideoClip postRoundP1WinRoundClip;

    private void OnEnable()
    {
        EventManager.OnSlap += RandomizeHatSprites;
        EventManager.OnSlap += DisableAllHats;
        EventManager.OnFault += FaultRandomizeHatSprites;
        EventManager.OnFault += FaultDisableAllHats;
        EventManager.OnInRoundStart += TensionTimelineStart;
        EventManager.OnInRoundStart += BackGroundHandler;
        EventManager.OnPreRoundStart += BackGroundHandler;
        EventManager.OnSlap += TensionTimelineStop;
        EventManager.OnSlap += WinVideoHandler;
        EventManager.OnFakeTrigger += TensionTimelineStart;
        EventManager.OnSlap += ToggleSlapUI;
        EventManager.OnCanSlap += ToggleSlapDrawUI;
    }

    private void OnDisable()
    {
        EventManager.OnSlap -= RandomizeHatSprites;
        EventManager.OnSlap -= DisableAllHats;
        EventManager.OnFault -= FaultRandomizeHatSprites;
        EventManager.OnFault -= FaultDisableAllHats;
        EventManager.OnInRoundStart -= TensionTimelineStart;
        EventManager.OnInRoundStart -= BackGroundHandler;
        EventManager.OnPreRoundStart -= BackGroundHandler;
        EventManager.OnSlap -= TensionTimelineStop;
        EventManager.OnSlap -= WinVideoHandler;
        EventManager.OnFakeTrigger -= TensionTimelineStart;
        EventManager.OnSlap -= ToggleSlapUI;
        EventManager.OnCanSlap -= ToggleSlapDrawUI;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        RandomizeHatSprites(1);
        RandomizeHatSprites(2);
        DisableAllHats(1);
        DisableAllHats(2);
    }

    private void BackGroundHandler()
    {
        if (GameManager.Instance.currentState == GameManager.RoundState.PRE_ROUND)
        {
            backGroundVideoHolder.clip = preRoundClip;
        }
        else if (GameManager.Instance.currentState == GameManager.RoundState.IN_ROUND)
        {
            backGroundVideoHolder.clip = inRoundClip;
        }
    }

    private void WinVideoHandler(int player)
    {
        if (player == 1)
        {
            backGroundVideoHolder.clip = postRoundP1WinRoundClip;
        }
        if (player == 2)
        {
            backGroundVideoHolder.clip = postRoundP2WinRoundClip;
        }
    }

    private void FaultDisableAllHats(int player)
    {
        if (player == 1)
        {
            for (int i = 0; i < _p1Hats.Length; i++)
            {
                _p1Hats[i].gameObject.SetActive(false);
            }
        }
        else if (player == 2)
        {
            for (int i = 0; i < _p2Hats.Length; i++)
            {
                _p2Hats[i].gameObject.SetActive(false);
            }
        }
    }

    private void DisableAllHats(int player)
    {
        if (player == 2)
        {
            for (int i = 0; i < _p1Hats.Length; i++)
            {
                _p1Hats[i].gameObject.SetActive(false);
            }
        }
        else if (player == 1)
        {
            for (int i = 0; i < _p2Hats.Length; i++)
            {
                _p2Hats[i].gameObject.SetActive(false);
            }
        }
    }

    private void FaultRandomizeHatSprites(int player)
    {
        if (player == 1)
        {
            int randomP2Hat = UnityEngine.Random.Range(0, _hatImage.Length - 1);
            for (int i = 0; i < _p1Hats.Length; i++)
            {
                _p1Hats[i].gameObject.GetComponent<Image>().sprite = _hatImage[randomP2Hat];
            }
        }
        else if (player == 2)
        {
            int randomP1Hat = UnityEngine.Random.Range(0, _hatImage.Length - 1);
            for (int i = 0; i < _p2Hats.Length; i++)
            {
                _p2Hats[i].gameObject.GetComponent<Image>().sprite = _hatImage[randomP1Hat];
            }
        }
    }

    private void RandomizeHatSprites(int player)
    {
        if (player == 2)
        {
            int randomP2Hat = UnityEngine.Random.Range(0, _hatImage.Length - 1);
            for (int i = 0; i < _p1Hats.Length; i++)
            {
                _p1Hats[i].gameObject.GetComponent<Image>().sprite = _hatImage[randomP2Hat];
            }
        }
        else if (player == 1)
        {
            int randomP1Hat = UnityEngine.Random.Range(0, _hatImage.Length - 1);
            for (int i = 0; i < _p2Hats.Length; i++)
            {
                _p2Hats[i].gameObject.GetComponent<Image>().sprite = _hatImage[randomP1Hat];
            }
        }
    }

    void Update()
    {
        switch (GameManager.Instance.currentState)
        {
            case GameManager.RoundState.PRE_ROUND:
                OnReadyTimelineObject.SetActive(false);
                UpdateReadyUI(true);
                UpdateGoUI(false);
                ResetSlapUI();
                break;
            case GameManager.RoundState.IN_ROUND:
                //OnReadyTimelineObject.SetActive(true);
                UpdateReadyUI(false);
                UpdateGoUI(true);
                break;
            case GameManager.RoundState.POST_ROUND:
                OnReadyTimelineObject.SetActive(false);
                UpdateWinStreakUI();
                UpdateGoUI(false);
                break;
        }
    }

    void UpdateReadyUI(bool visible)
    {
        if (!visible)
        {
            p1_ReadyText.gameObject.SetActive(false);
            p2_ReadyText.gameObject.SetActive(false);
            return;
        }

        p1_ReadyText.gameObject.SetActive(true);
        p2_ReadyText.gameObject.SetActive(true);

        p1_ReadyText.text = GameManager.Instance.playerController.IsP1Ready()
            ? "Ready!"
            : "Waiting...";
        p2_ReadyText.text = GameManager.Instance.playerController.IsP2Ready()
            ? "Ready!"
            : "Waiting...";
    }

    void UpdateGoUI(bool visible)
    {
        if (!visible)
        {
            goText.gameObject.SetActive(false);
            return;
        }

        goText.gameObject.SetActive(true);

        if (GameManager.Instance.isFakeOut)
        {
            goText.text = "FAKEOUT!";
        }
        else
        {
            goText.text = "";
        }
    }

    private void ResetSlapUI()
    {
        SlapDrawUIObject.SetActive(false);

        SlapUIObject.transform.localScale = Vector3.zero;

        SlapUIObject.SetActive(false);
    }

    private void ToggleSlapUI(int player)
    {
        SlapDrawUIObject.SetActive(false);
        SlapUIObject.SetActive(true);
        StartCoroutine(SlapScaleIncreaser());
    }

    private IEnumerator SlapScaleIncreaser()
    {
        float timeToIncrease = 0.2f; // total duration
        float elapsedTime = 0f; // track how long we've been scaling

        // start scale at 0
        SlapUIObject.transform.localScale = Vector3.zero;

        while (elapsedTime < timeToIncrease)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / timeToIncrease;

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            SlapUIObject.transform.localScale = new Vector3(smoothT, smoothT, smoothT);

            yield return null; // wait one frame
        }

        SlapUIObject.transform.localScale = Vector3.one;
    }

    private void ToggleSlapDrawUI()
    {
        SlapDrawUIObject.SetActive(true);
    }

    private void TensionTimelineStart()
    {
        if (OnReadyTimelineObject.activeSelf)
        {
            OnReadyTimelineObject.SetActive(false);
        }

        OnReadyTimelineObject.SetActive(true);
    }

    private void TensionTimelineStop(int player)
    {
        OnReadyTimelineObject.SetActive(false);
    }

    void UpdateWinStreakUI()
    {
        p1_WinStreakText.text = $"P1 Wins: {GameManager.Instance.p1WinStreak}";
        p2_WinStreakText.text = $"P2 Wins: {GameManager.Instance.p2WinStreak}";

        if (GameManager.Instance.p1WinStreak > 0)
        {
            for (int i = 0; i < GameManager.Instance.p1WinStreak; i++)
            {
                _p1Hats[i].SetActive(true);
            }
        }
        if (GameManager.Instance.p2WinStreak > 0)
        {
            for (int i = 0; i < GameManager.Instance.p2WinStreak; i++)
            {
                _p2Hats[i].SetActive(true);
            }
        }

        if (GameManager.Instance.p1WinStreak > 4)
        {
            _p1Hats[16].SetActive(true);
        }
        if (GameManager.Instance.p2WinStreak > 4)
        {
            _p2Hats[16].SetActive(true);
        }
    }
}
