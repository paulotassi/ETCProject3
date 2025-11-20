using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Range(0f, 1f)]
    public float minDownThreshold = 0.5f;

    [SerializeField]
    float p1_ReadyValue = 0f;

    [SerializeField]
    float p2_ReadyValue = 0f;

    InputSystem_Actions playerInput;

    void Awake()
    {
        playerInput = new InputSystem_Actions();

        playerInput.PlayerActions.Enable();

        playerInput.PlayerActions.P1_Slap.performed += ctx => P1_Slap();
        playerInput.PlayerActions.P2_Slap.performed += ctx => P2_Slap();
    }

    void Update()
    {
        switch (GameManager.Instance.currentState)
        {
            case GameManager.RoundState.PRE_ROUND:
                
            case GameManager.RoundState.IN_ROUND:
                SetP1Ready(playerInput.PlayerActions.P1_Ready.ReadValue<float>());
                SetP2Ready(playerInput.PlayerActions.P2_Ready.ReadValue<float>());
                break;
            case GameManager.RoundState.POST_ROUND:
                SetP1Ready(0f);
                SetP2Ready(0f);
                break;
        }
    }

    void OnDisable()
    {
        playerInput.Disable();
    }

    public bool IsP1Ready()
    {
        return p1_ReadyValue >= minDownThreshold;
    }

    public bool IsP2Ready()
    {
        return p2_ReadyValue >= minDownThreshold;
    }

    void SetP1Ready(float value)
    {
        p1_ReadyValue = value;
    }

    void SetP2Ready(float value)
    {
        p2_ReadyValue = value;
    }

    void P1_Slap()
    {
        // print("P1 Slap!");
        if (IsP1Ready() || !GameManager.Instance.canSlap) return;
        GameManager.Instance.canSlap = false;
        GameManager.Instance.p1SlapTime = Time.time;
        EventManager.Slapped(1);
    }

    void P2_Slap()
    {
        // print("P2 Slap!");
        if (IsP2Ready() || !GameManager.Instance.canSlap) return;
        GameManager.Instance.canSlap = false;
        GameManager.Instance.p2SlapTime = Time.time;
        EventManager.Slapped(2);
    }
}
