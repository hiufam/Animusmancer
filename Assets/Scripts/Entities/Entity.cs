using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum RoleType
{
  Knight,
  Archer,
  Bomber,
  Wizard,
}

[Serializable]
public struct OriginalAttributes
{
  public float maxHealthIncrease;
  public float maxSanityIncrease;
  public float attackSpeedIncrease;
  public float speedIncrease;
  public float damageIncrease;
  public float sanityDamageIncrease;
  public float exp;
}

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(StatusEffectComponent))]
public abstract class Entity : MonoBehaviour, IDestructable, IAddonRecipent
{
  public static readonly int IdleHash = Animator.StringToHash("Idle");
  public static readonly int MoveHash = Animator.StringToHash("Move");
  public static readonly int AttackHash = Animator.StringToHash("Attack");

  public EntityType EType { get; set; }
  public abstract RoleType RType { get; }

  [Header("Enitiy Attributes")]
  public float findEnemyInterval = 1f;
  public float baseAttackSpeed = 0.5f;
  public float baseSpeed = 1f;
  public float baseMaxHealth = 5f;
  public float baseSanity = 3f;
  public float attackSpeedIncreaseFactor = 2f; // The smaller the faster I believe
  public float speedIncreaseFactor = 2f;
  public AttackRange attackRange;
  public OriginalAttributes originalAttributes;


  [Header("Entity Items")]
  public Weapon weapon;
  
  [Header("Entity Objects")]
  public GameObject body;
  public GameObject feet;
  public GameObject statDisplay;
  public Animator bodyAnimator;
  public ProjectileComponent ragdollProjectile;
  public ShadowComponent shadow;
  public SpriteRenderer[] spriteRenderers;

  [Header("Entity Reading")]
  public bool isBinded = false;
  public float speed;
  public float sanity;
  public float health;
  public float attackSpeed;
  public float speedIncrease = 0f;
  public float attackSpeedIncrease = 0f;
  public float maxHealthIncrease = 0f;
  public float maxSanityIncrease = 0f;
  public float damageIncrease = 0f;
  public float sanityDamageIncrease = 0f;
  public float exp = 0f;
  public int currentAnimation;
  public int currentAnimationTrigger = -1;
  public string currentState = "";
  public Vector2 ragdollDirection = Vector2.zero;
  public Vector2 moveVector;
  public Vector2? attackPosition;
  public GameObject attackTarget;
  public GameObject moveTarget;
  public Addon[] addons;

  // State
  public AttackState attackState;
  public IdleState idleState;
  public MoveState moveState;
  public StunState stunState;
  public StateContext stateContext;

  // Components
  [HideInInspector] public Rigidbody2D rb;
  [HideInInspector] public Collider2D cl;
  [HideInInspector] public EntityRoleComponent roleComponent;
  [HideInInspector] public EntityRoleComponent weaponRoleComponent;
  [HideInInspector] public SanityComponent sanityComponent;
  [HideInInspector] public HealthComponent healthComponent;
  [HideInInspector] public StatusEffectComponent statusEffectComponent;

  protected Tower tower;
  protected Coroutine bindRoutine;


  protected virtual void Awake()
  {
    tower = GameManager.Instance.tower;

    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();

    roleComponent = GetComponent<EntityRoleComponent>(); 
    sanityComponent = GetComponent<SanityComponent>();
    healthComponent = GetComponent<HealthComponent>();
    statusEffectComponent = GetComponent<StatusEffectComponent>();
    weaponRoleComponent = weapon == null ? null : weapon.GetComponent<EntityRoleComponent>();

    attackState = new AttackState(this);
    idleState = new IdleState(this);
    moveState = new MoveState(this);
    stunState = new StunState(this);

    stateContext = new StateContext(idleState);

    sanityComponent.OnNoSanity += ToggleRole;
    sanityComponent.ModifyAffectedValue += ModifySanityDamage;

    healthComponent.OnNoHealth += Destruct;

    weapon.OnStartAttack += StartAttack;
    weapon.OnEndAttack += EndAttack;

    // Debug
    stateContext.OnTransition += DebugCheckState;
  }

  protected virtual void Start() { }

  protected virtual void FixedUpdate()
  {
    stateContext.FixedUpdateState();
  }

  protected virtual void Update()
  {
    attackTarget = FindAttackTarget();
    stateContext.UpdateState();
  }

  public virtual void Initialize(Vector2 pos)
  {
    transform.position = pos;

    RemoveBind();

    ResetComponentsAttributes();
    ResetAttack();
    ResetRole();
    ResetState();
    ResetRagdoll();
    ResetShadow();
    ResetSrpitesColor();
  }

  public virtual void InitializeAttributes()
  {
    maxHealthIncrease = originalAttributes.maxHealthIncrease;
    maxSanityIncrease = originalAttributes.maxSanityIncrease;
    attackSpeedIncrease = originalAttributes.attackSpeedIncrease;
    speedIncrease = originalAttributes.speedIncrease;
    damageIncrease = originalAttributes.damageIncrease;
    sanityDamageIncrease = originalAttributes.sanityDamageIncrease;
    exp = originalAttributes.exp;
  }

  public virtual void ResetComponentsAttributes()
  {
    healthComponent.ResetHealth();
    sanityComponent.ResetSanity();
  }

  public virtual void InitializeComponentsAttributes()
  {
    healthComponent.SetMaxHealth(GetHealth(), refillHealth: false);
    sanityComponent.SetMaxSanity(GetSanity(), refillSanity: true);
  }

  public virtual AddonTargetType[] GetAddonTags()
  {
    AddonTargetType[] addonTargetTypes = new AddonTargetType[1];

    switch (EType)
    {
      case EntityType.Enemy:
        addonTargetTypes[0] = AddonTargetType.Enemy;
        break;

      case EntityType.Friendly:
        addonTargetTypes[0] = AddonTargetType.Friendly;
        break;
    }

    return addonTargetTypes;
  }

  public virtual void InitializeAddons(Addon[] addons)
  {
    if (addons == null) return;
    for (int i = 0; i < addons.Length; i++)
    {
      Addon addon = addons[i];

      if (addon.AddonType != AddonType.EntityFloat) continue;
      List<EntityFloatModifer> entityFloatModifers = ((EntityFloatAddon)addon).entityFloatModifers;
    
      entityFloatModifers.ForEach(modifer =>
      {
        switch (modifer.type)
        {
          case EntityFloatAddonModifyType.HealthIncrease: 
            maxHealthIncrease += modifer.value;
            break;

          case EntityFloatAddonModifyType.SanityIncrease:
            maxSanityIncrease += modifer.value;
            break;
          
          case EntityFloatAddonModifyType.AttackSpeedIncrease:
            attackSpeedIncrease += modifer.value;
            break;

          case EntityFloatAddonModifyType.SpeedIncrease:
            speedIncrease += modifer.value;
            break;

          case EntityFloatAddonModifyType.DamageIncrease:
            damageIncrease += modifer.value;
            break;

          case EntityFloatAddonModifyType.SanityDamageIncrease:
            sanityDamageIncrease += modifer.value;
            break;
        }
      });
    }
  }

  // Weapon
  public virtual void UseWeapon(Vector2 attackDirection)
  {
    weapon.Use(attackDirection, damageIncrease, sanityDamageIncrease);
  }
  public virtual void EndAttack()
  {
    if (attackTarget == null)
    {
      SetAttackPosition(null);
      StopAttack();

      stateContext.TransitionTo(idleState);
    }
  }
  public virtual void StartAttack() {}
  public virtual void StopAttack() {}
  public abstract void Attack(Vector2? dir = null);

  // Others
  public virtual void Destruct()
  {
    EnableRagdoll(ragdollDirection);
    DarkenSpritesColor();

    if (EType == EntityType.Enemy)
    {
      ExperienceManager.Instance.GainExp(exp);
    }

    EntityManager.Instance.InstantiateHurtAudio(this);
  }

  public void ReceiveBind(float value)
  {
    if (isBinded || !gameObject.activeSelf) return;
    if (bindRoutine != null)
    {
      StopCoroutine(bindRoutine);
    }

    isBinded = true;

    bindRoutine = StartCoroutine(Delay(value, () =>
    {
      isBinded = false;
    }));
  }

  public void RemoveBind()
  {
    isBinded = false;
    if (bindRoutine != null)
    {
      StopCoroutine(bindRoutine);
    }
  }

  public void SetMoveTarget(GameObject moveTarget)
  {
    this.moveTarget = moveTarget;
  }

  public void SetAttackTarget(GameObject attackTarget)
  {
    this.attackTarget = attackTarget;
  }

  public Vector2 GetAttackDirection()
  {
    Vector2 attackDir = Vector2.zero;

    if (attackTarget)
    {
      Transform targetTransform = attackTarget.transform;

      if (weapon && weapon.projectileOrigin)
      {
        attackDir = (targetTransform.position - weapon.projectileOrigin.position).normalized; 
      }
      else
      {
        attackDir = (targetTransform.position - transform.position).normalized;
      }

      SetAttackPosition(targetTransform.position); 
    }

    return attackDir;
  }


  public void SetAttackPosition(Vector2? attackPosition)
  {
    this.attackPosition = attackPosition;
  }

  public float GetSpeed()
  {
    float speed = baseSpeed * (1 + speedIncrease * speedIncreaseFactor);
    float modifiedSpeed = StatusEffect.ApplySpeedEffect(speed, statusEffectComponent.GetStatusEffects(StatusEffectType.Speed));
    
    this.speed = modifiedSpeed;

    return modifiedSpeed;
  }

  protected virtual float GetHealth()
  {
    float health = baseMaxHealth + maxHealthIncrease;
    this.health = health;

    return health;
  }

  protected virtual float GetSanity()
  {
    float sanity = baseSanity + maxSanityIncrease;
    this.sanity = sanity;

    return sanity;
  }

  private float ModifySanityDamage(float affectedValue)
  {
    float modifiedValue = StatusEffect.ApplyPercentageEffect(affectedValue, statusEffectComponent.GetStatusEffect(StatusEffectType.WizardSanity));
    return modifiedValue;
  }

  public float GetAttackSpeed()
  {
    float mul = attackSpeedIncrease * attackSpeedIncreaseFactor;
    float s = baseAttackSpeed * (1 - (mul / (1 + mul)));

    this.attackSpeed = s;

    return s;
  }

  public GameObject FindAttackTarget()
  {
    if (attackRange.targets.Count == 0) return null;
    return attackRange.targets[0];
  }
  
  public GameObject FindMoveTarget(bool findOpposite = true)
  {
    if (!GameManager.Instance.isGameStarted) return null;
    // Main will use the detect range to find nearest
    
    // This should be secondary
    if (EType == EntityType.Enemy)
    {
      GameObject tower = GameManager.Instance.tower.gameObject;
      if (!tower.activeSelf) return null;

      return GameManager.Instance.tower.gameObject;  
    }
    else if (EType == EntityType.Friendly)
    {
      List<Entity> entities = GameManager.Instance.tower.towerDetection.entities;
      if (entities.Count == 0) return null;

      float minDistance = float.MaxValue;
      Entity closestTarget = null;

      for (int i = 0; i < entities.Count; i++)
      {
        // Find nearest enemy
        Entity cEntity = entities[i];
        if (!cEntity.gameObject.activeSelf || (cEntity.EType == EType && findOpposite)) continue;
      
        float distance = Vector2.Distance(transform.position, cEntity.transform.position);

        if (distance < minDistance)
        {
          minDistance = distance;
          closestTarget = cEntity;
        }
      }

      if (closestTarget != null)
      {
        return closestTarget.gameObject;
      }
    }

    return null;
  }

  private void ToggleRole()
  {
    if (roleComponent.type == EntityType.Friendly)
    {
      SetRole(EntityType.Enemy);
    }
    else if (roleComponent.type == EntityType.Enemy)
    {
      SetRole(EntityType.Friendly);

      // NOTE: NEED TO CHANGE THIS ASAP ASAP ASAP
      ExperienceManager.Instance.GainExp(1f);
      EntityManager.Instance.HealFriendlyEntity(this);

      DispelStatusEffects();
    }

    EntityManager.Instance.InstantiateTransformAudio(this);
    EntityManager.Instance.InstantiateTransformParticles(this);
  }

  // Animations
  public void PlayIdleAnimation()
  {
    if (bodyAnimator == null) return;
    bodyAnimator.Play(IdleHash);
    currentAnimation = IdleHash;
  }

  public void PlayMoveAnimation()
  {
    if (bodyAnimator == null) return;
    bodyAnimator.Play(MoveHash);
    currentAnimation = MoveHash;
  }

  public void PlayAttackAnimation()
  {
    if (bodyAnimator == null || !bodyAnimator.HasState(0, AttackHash)) return;

    if (currentAnimationTrigger != -1)
    {
      bodyAnimator.ResetTrigger(currentAnimationTrigger);
    }

    bodyAnimator.SetTrigger(AttackHash);

    currentAnimationTrigger = AttackHash;
    currentAnimation = AttackHash;
  }
  //

  //Sound
  public void PlayWalkSound()
  {
    EntityManager.Instance.InstantiateStepAudio(this);
  }
  //

  // Sprite
  public void DarkenSpritesColor()
  {
    foreach (var item in spriteRenderers)
    {
      item.color = Color.gray;
    }
  }

  public void ResetSrpitesColor()
  {
    foreach (var item in spriteRenderers)
    {
      item.color = Color.white;
    }
  }
  //

  // Ragdoll
  public void RecieveRagdollValues(Vector2 ragdollDirection)
  {
    if (ragdollDirection == Vector2.zero)
    {
      print(ragdollDirection);
    }

    this.ragdollDirection = ragdollDirection;
  }

  public void EnableRagdoll(Vector2 direction, float force = 6f, float degree = 60f * Mathf.Deg2Rad)
  {
    if (statDisplay != null)
    {
      statDisplay.SetActive(false);
    }

    if (bodyAnimator != null)
    {
      bodyAnimator.enabled = false;
    }

    if (ragdollProjectile != null)
    {
      rb.simulated = false;
      cl.enabled = false;
      enabled = false;
      ragdollProjectile.enabled = true;

      ragdollProjectile.Initialize(direction, force, degree);
    }

    stateContext.TransitionTo(idleState);
  }

  public void ResetRagdoll()
  {
    if (statDisplay != null)
    {
      statDisplay.SetActive(true);
    }

    if (bodyAnimator != null)
    {
      bodyAnimator.enabled = true;
    }

    if (ragdollProjectile != null)
    {
      rb.simulated = true;
      cl.enabled = true;
      enabled = true;
      ragdollProjectile.enabled = false;

      ragdollDirection = Vector2.zero;
    }
  }

  public void ResetShadow()
  {
    if (shadow != null)
    {
      shadow.ResetShadow(transform);
    }
  }
  //

  // Status Effect
  public void ApplyStatusEffect(StatusEffect statusEffect)
  {
    statusEffectComponent.AddStatusEffect(statusEffect);
  }

  public void DispelStatusEffect(StatusEffect statusEffect)
  {
    statusEffectComponent.RemoveStatusEffect(statusEffect);
  }

  public void DispelStatusEffects()
  {
    statusEffectComponent.RemoveAllStatusEffect();
  }

  public bool HasStatusEffect(StatusEffectType type)
  {
    return statusEffectComponent.ContainStatusEffect(type);
  }
  //

  private void SetRole(EntityType type)
  {
    EType = type;

    RemoveTargets();

    InitializeAttributes();
    InitializeAddons(GetAddons());
    InitializeComponentsAttributes();

    sanityComponent.ResetSanity();
    roleComponent.ChangeRole(type);
    attackRange.ChangeRole(type);
    weaponRoleComponent.ChangeRole(type, changeObjectLayer: false);
  }

  private void ResetRole()
  {
    SetRole(EntityType.Enemy);
  }

  private void ResetState()
  {
    stateContext.TransitionTo(idleState);
  }

  private void ResetAttack()
  {
    StopAttack();
  }

  private void RemoveTargets()
  {
    moveTarget = null;
    attackTarget = null;
  }

  private Addon[] GetAddons()
  {
    AddonTargetType[] tags = GetAddonTags();
    addons =  AddonsManager.Instance.GetAddonsByTags(tags);
    return addons;
  }

  private void DebugCheckState(State state)
  {
    if (state == attackState) {
      currentState = "attack";
    }
    else if (state == idleState) {
      currentState = "idle";
    }
    else if  (state == moveState) {
      currentState = "move";
    }
    else
    {
      currentState = "";
    } 
  }

  public IEnumerator Delay(float delay, Action action)
  {
    yield return new WaitForSeconds(delay);
    action?.Invoke();
  }
}
