using System.Collections;
using UnityEngine;

public class BuffStateController : StateController
{
    [Header("Buff States")]
    public BuffState normalBuffState;
    public BuffState fireBuffState;
    public BuffState iceBuffState;
    public BuffState smallBuffState;
    public BuffState largeBuffState;

    [Header("Components")]
    private PlayerStateController playerController;
    private PlayerMovement playerMovement;
    public PlayerData playerStatusData;

    [Header("Persistence")]
    public BuffPersistenceData buffPersistenceData;

    // Buff properties
    public Vector3 CurrentSizeMultiplier { get; private set; } = Vector3.one;
    public float CurrentSpeedModifier { get; private set; } = 1f;
    public float CurrentJumpModifier { get; private set; } = 1f;
    public bool HasFireballAbility { get; private set; } = false;
    public bool IsInvincible { get; private set; } = false;

    // Buff timer
    private float buffTimer = 0f;
    private bool hasActiveBuff = false;
    private Vector3 originalScale;

    [Header("Events")]
    public GameEvent powerUpCollectedEvent;

    private void Awake()
    {
        playerController = GetComponent<PlayerStateController>();
        playerMovement = GetComponent<PlayerMovement>();
        originalScale = transform.localScale;

        if (powerUpCollectedEvent != null)
        {
            powerUpCollectedEvent.OnPowerUpDataEvent += OnPowerUpCollected;
        }
    }

    private void OnDestroy()
    {
        if (powerUpCollectedEvent != null)
        {
            powerUpCollectedEvent.OnPowerUpDataEvent -= OnPowerUpCollected;
        }
    }

    private void Start()
    {
        if (buffPersistenceData != null && buffPersistenceData.hasActiveBuff)
        {
            RestoreBuffState();
        }
        else
        {
            ChangeState(normalBuffState);
        }
    }

    private void Update()
    {
        if (hasActiveBuff && currentState != normalBuffState)
        {
            buffTimer -= Time.deltaTime;

            if (buffPersistenceData != null && currentState is BuffState currentBuff)
            {
                buffPersistenceData.UpdateBuffState(
                    currentBuff,
                    buffTimer,
                    hasActiveBuff
                );
            }

            if (buffTimer <= 0f)
            {
                hasActiveBuff = false;
                ChangeState(normalBuffState);

                if (buffPersistenceData != null)
                {
                    buffPersistenceData.ResetBuffState();
                }
            }
        }

        UpdateState();
    }

    private void FixedUpdate()
    {
        FixedUpdateState();
    }

    public override void ChangeState(ScriptableObject newState)
    {
        if (newState is BuffState buffState)
        {
            if (currentState is BuffState currentBuffState)
            {
                currentBuffState.OnExit(this);
            }

            currentState = buffState;

            buffState.OnEnter(this);

            if (playerController != null)
            {
                playerController.SyncWithBuffState(buffState.playerState);
            }
        }
    }

    public override void UpdateState()
    {
        if (currentState is BuffState buffState)
        {
            buffState.UpdateState(this);
        }
    }

    public override void FixedUpdateState()
    {
        if (currentState is BuffState buffState)
        {
            buffState.FixedUpdateState(this);
        }
    }

    public void ApplyBuff(PowerUpData powerupData)
    {
        if (powerupData == null || !(powerupData.targetState is BuffState))
            return;

        BuffState buffState = powerupData.targetState;

        buffTimer = powerupData.duration;
        hasActiveBuff = true;

        ChangeState(buffState);
    }

    public void ApplyBuffEffects(BuffState buffState)
    {
        HasFireballAbility = buffState.grantsFireball;
        IsInvincible = buffState.grantsInvincibility;

        transform.localScale = Vector3.Scale(originalScale, buffState.sizeMultiplier);

        if (playerMovement != null)
        {
            playerMovement.UpdateMovementValues(buffState.speedModifier, buffState.jumpModifier);
        }

        if (playerStatusData != null)
        {
            playerStatusData.UpdateStatus(
                IsInvincible,
                HasFireballAbility,
                buffState.speedModifier,
                buffState.jumpModifier
            );
        }
    }

    public void RemoveBuffEffects(BuffState buffState)
    {
        if (buffState != normalBuffState)
        {
            return;
        }

        CurrentSizeMultiplier = Vector3.one;
        CurrentSpeedModifier = 1f;
        CurrentJumpModifier = 1f;
        HasFireballAbility = false;
        IsInvincible = false;

        transform.localScale = originalScale;

        if (playerMovement != null)
        {
            playerMovement.UpdateMovementValues(1f, 1f);
        }

        if (playerStatusData != null)
        {
            playerStatusData.ResetStatus();
        }
    }

    private void RestoreBuffState()
    {
        BuffState stateToRestore = buffPersistenceData.activeBuffType;

        if (stateToRestore != normalBuffState)
        {
            buffTimer = buffPersistenceData.remainingBuffTime;
            hasActiveBuff = true;
        }

        ChangeState(stateToRestore);
    }

    public void ResetBuffData()
    {
        if (buffPersistenceData != null)
        {
            buffPersistenceData.ResetBuffState();
            currentState = normalBuffState;
        }
    }

    public void OnPowerUpCollected(PowerUpData powerUpData)
    {
        ApplyBuff(powerUpData);
    }
}