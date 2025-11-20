//Heavily commented by CHATGPT. AI assitance in writing the PreRoundRoutine, InRoundRoutine, and PostRoundRoutine corooutines.

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // ===========================================================
    //  ENUMS & SINGLETON
    // ===========================================================
    public enum RoundState
    {
        PRE_ROUND,
        IN_ROUND,
        POST_ROUND,
    }

    public static GameManager Instance;

    // ===========================================================
    //  SETTINGS
    // ===========================================================
    [Header("General Settings")]
    public int targetFrameRate = 60;

    [Header("Round Settings")]
    public RoundState currentState = RoundState.PRE_ROUND;
    public float preRoundDelay = 3f; // delay before round starts (for audio)
    public float inRoundDelay = 0f; // can add mid-round pauses
    public float postRoundDelay = 3f; // delay before next round (for audio)

    [Header("Timing Settings")]
    [Range(1, 10)]
    public int minStartTime = 3;

    [Range(1, 10)]
    public int maxStartTime = 7;

    [Header("Fake Out Settings")]
    [Range(0f, 1f)]
    public float chanceForFakeOut = 0.25f;

    [Range(1, 3)]
    public int maxFakeOuts = 2;
    public bool isFakeOut = false;

    [Header("False Start Settings")]
    public int maxFalseStarts = 2;
    public int p1FalseStartCount = 0;
    public int p2FalseStartCount = 0;
    public bool isWinReset = true;

    [Header("Player Stats")]
    public int p1WinStreak = 0;
    public int p2WinStreak = 0;

    [Header("State Flags")]
    public bool canSlap = false;
    public float p1SlapTime = float.PositiveInfinity;
    public float p2SlapTime = float.PositiveInfinity;

    // Internal references
    public PlayerController playerController;
    private Coroutine stateCoroutine;

    // ===========================================================
    //  UNITY METHODS
    // ===========================================================
    private void Awake()
    {
        // Enforce singleton pattern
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
        Application.targetFrameRate = targetFrameRate;
        playerController = GetComponent<PlayerController>();

        // Start first state
        ChangeState(RoundState.PRE_ROUND);
    }

    private void Update()
    {
        // Manual restart for testing
        if (Input.GetKeyDown(KeyCode.R))
            ResetGame();
    }

    // ===========================================================
    //  STATE MACHINE SYSTEM
    // ===========================================================

    /// <summary>
    /// Changes the game state and triggers a coroutine for the new phase.
    /// </summary>
    public void ChangeState(RoundState newState, float delay = 0f)
    {
        // Prevent overlapping state coroutines
        if (stateCoroutine != null)
            StopCoroutine(stateCoroutine);

        // Start delayed transition
        stateCoroutine = StartCoroutine(StateTransition(newState, delay));
    }

    private IEnumerator StateTransition(RoundState newState, float delay)
    {
        yield return new WaitForSeconds(delay);
        currentState = newState;

        switch (newState)
        {
            case RoundState.PRE_ROUND:
                yield return StartCoroutine(PreRoundRoutine());
                break;

            case RoundState.IN_ROUND:
                yield return StartCoroutine(InRoundRoutine());
                break;

            case RoundState.POST_ROUND:
                yield return StartCoroutine(PostRoundRoutine());
                break;
        }
    }

    // ===========================================================
    //  STATE ROUTINES
    // ===========================================================

    private IEnumerator PreRoundRoutine()
    {
        Debug.Log("PRE ROUND started");

        EventManager.PreRoundStart();

        // Delay for voice lines or UI
        yield return new WaitForSeconds(preRoundDelay);

        // Wait until both players ready
        yield return new WaitUntil(() =>
            playerController.IsP1Ready() && playerController.IsP2Ready()
        );

        // Once both ready, move to IN_ROUND
        ChangeState(RoundState.IN_ROUND);
    }

    private IEnumerator InRoundRoutine()
    {
        Debug.Log("IN ROUND started");
        EventManager.InRoundStart();

        // Handle fake starts
        for (int i = 1; i < maxFakeOuts; i++)
        {
            if (Random.value < (chanceForFakeOut / i))
            {
                float fakeStartDelay = Random.Range(minStartTime, maxStartTime);
                float currentFakeoutTime = Time.time;

                while (Time.time < currentFakeoutTime + fakeStartDelay)
                {
                    if (HandleInvalidSlap())
                        yield break;
                    yield return null;
                }

                isFakeOut = true;
                EventManager.FakeStartTrigger();

                while (Time.time < currentFakeoutTime + 1f)
                {
                    if (HandleInvalidSlap())
                        yield break;
                    yield return null;
                }

                isFakeOut = false;
            }
            else
            {
                break;
            }
        }

        // Random delay before slap
        float startDelay = Random.Range(minStartTime, maxStartTime);
        float currentTime = Time.time;

        while (Time.time < currentTime + startDelay)
        {
            if (HandleInvalidSlap())
                yield break;
            yield return null;
        }

        canSlap = true;
        EventManager.CanSlap();

        // Wait until someone slaps
        yield return new WaitUntil(() => HasAnyPlayerSlapped());

        // Determine winner
        HandleValidSlap();
    }

    private IEnumerator PostRoundRoutine()
    {
        Debug.Log("POST ROUND started");
        EventManager.PostRoundStart();
        yield return new WaitForSeconds(isWinReset ? postRoundDelay : 0);

        EventManager.RoundEnd();
        // Reset and go again
        ResetRound();
        ChangeState(RoundState.PRE_ROUND);
    }

    // ===========================================================
    //  HELPER METHODS
    // ===========================================================

    private bool HasAnyPlayerSlapped()
    {
        return p1SlapTime != float.PositiveInfinity || p2SlapTime != float.PositiveInfinity;
    }

    private void HandleValidSlap()
    {
        if (p1SlapTime < p2SlapTime)
            AddWin(1);
        else if (p2SlapTime < p1SlapTime)
            AddWin(2);
        else
            Debug.Log("It's a tie!");

        ChangeState(RoundState.POST_ROUND);
        isWinReset = true;
    }

    private bool HandleInvalidSlap()
    {
        if (p1SlapTime != float.PositiveInfinity || !playerController.IsP1Ready())
        {
            p1FalseStartCount++;
            EventManager.Faulted(1);

            if (p1FalseStartCount >= maxFalseStarts)
            {
                Debug.Log("p2 Should get a win from faults");
                AddWin(2);
                ChangeState(RoundState.POST_ROUND);
                isWinReset = true;
            }
            else
            {
                ChangeState(RoundState.POST_ROUND);
                isWinReset = false;
            }

            return true;
        }
        else if (p2SlapTime != float.PositiveInfinity || !playerController.IsP2Ready())
        {
            p2FalseStartCount++;
            EventManager.Faulted(2);

            if (p2FalseStartCount >= maxFalseStarts)
            {
                Debug.Log("P! should gain a win");
                AddWin(1);
                ChangeState(RoundState.POST_ROUND);
                isWinReset = true;
            }
            else
            {
                ChangeState(RoundState.POST_ROUND);
                isWinReset = false;
            }

            return true;
        }

        return false;
    }

    public void AddWin(int player)
    {
        if (player == 1)
        {
            p1WinStreak++;
            p2WinStreak = 0;
        }
        else
        {
            p2WinStreak++;
            p1WinStreak = 0;
        }

        Debug.Log($"Player {player} wins!");
    }

    private void ResetRound()
    {
        canSlap = false;
        p1SlapTime = float.PositiveInfinity;
        p2SlapTime = float.PositiveInfinity;

        if (isWinReset)
        {
            // Reset false start counts if there's a winner
            p1FalseStartCount = 0;
            p2FalseStartCount = 0;
        }
    }

    private void ResetGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        ResetRound();
        ChangeState(RoundState.PRE_ROUND);
        isWinReset = true;
        p1WinStreak = 0;
        p2WinStreak = 0;
    }
}
