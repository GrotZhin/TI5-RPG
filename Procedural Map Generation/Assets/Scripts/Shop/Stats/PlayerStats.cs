using System;
using System.Collections;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    [Header("Valores base")]
    public float baseMaxHealth = 100f;
    public float baseMaxStamina = 100f;
    public float baseMaxShield = 0f;
    public float baseAttackMultiplier = 1f;

    [Header("Estamina - regenera��o")]
    public float staminaRegenPerSecond = 15f;
    public float exhaustedStaminaRegenPerSecond = 5f;
    [Range(0f, 1f)]
    public float exhaustedRecoverThreshold = 0.3f;

    [Header("Sistema de estamina")]
    [Tooltip("Desligado: pulo, dash e corrida não gastam estamina.")]
    public bool staminaEnabled = false;

    [Header("Valores atuais")]
    public float currentHealth;
    public float currentStamina;
    public float currentShield;


    public float MaxHealth { get; private set; }
    public float MaxStamina { get; private set; }
    public float MaxShield { get; private set; }
    public float AttackMultiplier { get; private set; }
    public float MoveSpeedMultiplier { get; private set; } = 1f;
    public float DamageTakenMultiplier { get; private set; } = 1f;
    public float CoinGainMultiplier { get; private set; } = 1f;
    public float DodgeChance { get; private set; }

    private readonly float[] adornoBonus = new float[System.Enum.GetValues(typeof(AdornoStat)).Length];
    public float AdornoBonus(AdornoStat stat) => adornoBonus[(int)stat];
    public bool IsExhausted { get; private set; }
    public bool IsDead { get; private set; }

    public event Action OnStatsChanged;
    public event Action OnDied;
    public Transform islandPosition;

    private bool staminaSpentThisFrame = false;
    private bool subscribedToInventory = false;

    [SerializeField]
    private CharacterController cc;

    public bool isBoss = false;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(this); return; }

        MaxHealth = baseMaxHealth;
        MaxStamina = baseMaxStamina;
        MaxShield = baseMaxShield;
        AttackMultiplier = baseAttackMultiplier;

        currentHealth = MaxHealth;
        currentStamina = MaxStamina;
        currentShield = MaxShield;
    }

    void OnEnable()
    {
        TrySubscribeInventory();
    }

    void OnDisable()
    {
        if (subscribedToInventory && InventoryManager.Instance != null) InventoryManager.Instance.OnInventoryChanged -= RecalculateStats;
        subscribedToInventory = false;
    }

    void Start()
    {

        OnDied = Die;
        TrySubscribeInventory();
        RecalculateStats();
    }

    void TrySubscribeInventory()
    {
        if (subscribedToInventory || InventoryManager.Instance == null) return;
        InventoryManager.Instance.OnInventoryChanged += RecalculateStats;
        subscribedToInventory = true;
    }

    void LateUpdate()
    {
        HandleStaminaRegen();
        staminaSpentThisFrame = false;
    }

    void HandleStaminaRegen()
    {
        if (staminaSpentThisFrame) return;
        if (currentStamina >= MaxStamina)
        {
            IsExhausted = false;
            return;
        }

        float regenRate = IsExhausted ? exhaustedStaminaRegenPerSecond : staminaRegenPerSecond;
        float before = currentStamina;
        currentStamina = Mathf.Min(MaxStamina, currentStamina + regenRate * Time.deltaTime);

        if (IsExhausted && currentStamina >= MaxStamina * exhaustedRecoverThreshold) IsExhausted = false;

        if (!Mathf.Approximately(before, currentStamina)) OnStatsChanged?.Invoke();
    }

    public void RecalculateStats()
    {
        if (InventoryManager.Instance == null) return;

        float bonusHealth = 0f, bonusStamina = 0f, bonusShield = 0f, bonusAttack = 0f;
        System.Array.Clear(adornoBonus, 0, adornoBonus.Length); 

        foreach (var slot in InventoryManager.Instance.slots)
        {
            if (slot.item == null) continue;
            if (slot.item is AdornoData adorno)
            {
                adornoBonus[(int)adorno.primary.stat] += adorno.primary.value * slot.quantity;
                adornoBonus[(int)adorno.secondary.stat] += adorno.secondary.value * slot.quantity;
                continue;
            }

            switch (slot.item.type)
            {
                case ItemType.Vida: bonusHealth += slot.item.statValue * slot.quantity; break;
                case ItemType.Estamina: bonusStamina += slot.item.statValue * slot.quantity; break;
                case ItemType.Escudo: bonusShield += slot.item.statValue * slot.quantity; break;
                case ItemType.Ataque: bonusAttack += slot.item.statValue * slot.quantity; break;
            }
        }

        bonusHealth += AdornoBonus(AdornoStat.VidaMax);
        bonusShield += AdornoBonus(AdornoStat.EscudoMax);
        bonusAttack += AdornoBonus(AdornoStat.Ataque);

        float oldMaxHealth = MaxHealth;
        float oldMaxStamina = MaxStamina;
        float oldMaxShield = MaxShield;

        MaxHealth = Mathf.Max(1f, baseMaxHealth + bonusHealth);
        MaxStamina = Mathf.Max(1f, baseMaxStamina + bonusStamina);
        MaxShield = Mathf.Max(0f, baseMaxShield + bonusShield);
        AttackMultiplier = Mathf.Max(0.1f, baseAttackMultiplier + bonusAttack);
        MoveSpeedMultiplier = Mathf.Max(0.3f, 1f + AdornoBonus(AdornoStat.Velocidade));
        DamageTakenMultiplier = Mathf.Max(0.1f, 1f + AdornoBonus(AdornoStat.DanoRecebido));
        CoinGainMultiplier = Mathf.Max(0.1f, 1f + AdornoBonus(AdornoStat.GanhoMoedas));
        DodgeChance = Mathf.Clamp(AdornoBonus(AdornoStat.ChanceEsquiva), 0f, 0.75f);

        currentHealth = Mathf.Clamp(currentHealth + (MaxHealth - oldMaxHealth), 0, MaxHealth);
        currentStamina = Mathf.Clamp(currentStamina + (MaxStamina - oldMaxStamina), 0, MaxStamina);
        currentShield = Mathf.Clamp(currentShield + (MaxShield - oldMaxShield), 0, MaxShield);

        OnStatsChanged?.Invoke();
    }

    public void ApplySavedValues(float health, float stamina, float shield)
    {
        RecalculateStats();

        currentHealth = Mathf.Clamp(health, 0f, MaxHealth);
        currentStamina = Mathf.Clamp(stamina, 0f, MaxStamina);
        currentShield = Mathf.Clamp(shield, 0f, MaxShield);
        IsExhausted = false;
        IsDead = currentHealth <= 0f;

        OnStatsChanged?.Invoke();
    }

    public void FullRestore()
    {
        currentHealth = MaxHealth;
        currentStamina = MaxStamina;
        currentShield = MaxShield;
        IsExhausted = false;
        IsDead = false;
        OnStatsChanged?.Invoke();
    }


    public void TakeDamage(float amount, Vector3? origin = null)
    {
        if (IsDead || amount <= 0f) return;
        if (DodgeChance > 0f && UnityEngine.Random.value < DodgeChance)
        {
            if (FeedbackPopup.Instance != null) FeedbackPopup.Instance.Show("Esquivou!", true);
            return;
        }
        amount *= DamageTakenMultiplier;
        if (StyleSystem.Instance != null) StyleSystem.Instance.OnPlayerHit(amount);
        float remaining = amount;

        if (currentShield > 0f)
        {
            float absorbed = Mathf.Min(currentShield, remaining);
            currentShield -= absorbed;
            remaining -= absorbed;
        }
        else
        {
            var animator = GetComponent<Animator>();
            if (amount >= 15f)
            {
                animator.SetTrigger("DamageHigh");
                transform.rotation = Quaternion.LookRotation(origin.Value); 
            }
            else 
                animator.SetTrigger("DamageLight");
        }
        currentHealth = Mathf.Clamp(currentHealth - remaining, 0, MaxHealth);
        UiAni.Instance.ReduceHelthBar(amount);
        OnStatsChanged?.Invoke();

        if (currentHealth <= 0f)
        {
            IsDead = true;
            OnDied?.Invoke();
        }
    }
    void Die()
    {
       UiAni.Instance.DeathScene();

    }

    public bool TrySpendStamina(float amount)
    {
        if (!staminaEnabled) return true;

        if (currentStamina < amount) return false;
        currentStamina -= amount;
        staminaSpentThisFrame = true;

        if (currentStamina <= 0f)
        {
            currentStamina = 0f;
            IsExhausted = true;
        }

        OnStatsChanged?.Invoke();
        return true;
    }
    public void Respawn()
    {
        cc.enabled = false;
        transform.position = islandPosition.position;
        Physics.SyncTransforms();
        Debug.Log("Rodei aq");
        cc.enabled = true;
        //StartCoroutine(ccActive());
    }
    IEnumerator ccActive()
    {
        yield return new WaitForSeconds(0.1f);
        cc.enabled = true;
    }
}