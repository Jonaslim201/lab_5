using UnityEngine;

public class PlayerStateController : StateController
{
    [Header("Game Architecture")]
    public RuntimeReferences runtimeReferences;

    [Header("Player States")]
    public PlayerState normalState;
    public PlayerState deadState;

    private SpriteRenderer spriteRenderer;

    public bool IsDead { get; private set; }

    private void Awake()
    {
        if (runtimeReferences != null)
            runtimeReferences.playerStateController = this;

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        ChangeState(normalState);
    }

    public override void ChangeState(ScriptableObject newState)
    {
        if (newState is PlayerState playerState)
        {
            if (currentState is PlayerState currentPlayerState)
            {
                currentPlayerState.OnExit(this);
            }

            currentState = playerState;

            playerState.OnEnter(this);

        }
    }

    public override void UpdateState()
    {
        if (currentState is PlayerState playerState)
        {
            playerState.UpdateState(this);
        }
    }

    public override void FixedUpdateState()
    {
        if (currentState is PlayerState playerState)
        {
            playerState.FixedUpdateState(this);
        }
    }

    public void SyncWithBuffState(PlayerState playerState)
    {
        ChangeState(playerState);
    }

    public void KillPlayer()
    {
        IsDead = true;
        ChangeState(deadState);
    }

    public void ResetPlayer()
    {
        IsDead = false;
        ChangeState(normalState);
    }

    public void SetSprite(Sprite newSprite)
    {
        if (newSprite != null)
            spriteRenderer.sprite = newSprite;
    }

    public void UpdateVisuals(Color color, Sprite stateSprite = null)
    {
        spriteRenderer.color = color;

        if (stateSprite != null)
            SetSprite(stateSprite);
    }
}