using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum RoleType
{
  Knight,
  Archer,
}

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public abstract class Entity : MonoBehaviour, IDestructable
{
  public EntityType EType { get; set; }
  public abstract RoleType RType { get; }

  [Header("Attributes")]
  public float speed = 1f;
  public float attackInterval = 1f;
  public float findEnemyInterval = 1f;
  public AttackRange attackRange;

  [Header("Items")]
  public Weapon weapon;

  protected Tower tower;
  
  [Header("Reading")]
  public bool isBinded = false;
  public GameObject moveTarget;
  public GameObject attackTarget;
  public Transform attackTransform;
  public string currentState = "";

  // State
  public AttackState attackState;
  public IdleState idleState;
  public MoveState moveState;
  public StunState stunState;
  public StateContext stateContext;

  // Components
  [HideInInspector] public Rigidbody2D rb;
  [HideInInspector] public Collider2D cl;
  protected EntityRoleComponent roleComponent;
  protected SanityComponent sanityComponent;
  protected HealthComponent healthComponent;

  protected Coroutine bindRoutine;

  private Action OnEndWeaponUse; // Singular useage only 

  public void Init(Vector2 pos)
  {
    isBinded = false;
    transform.position = pos;

    healthComponent.ResetHealth();
    sanityComponent.ResetSanity();

    ResetAttack();

    SetRole(EntityType.Enemy);

    if (bindRoutine != null)
    {
      StopCoroutine(bindRoutine);
    }

    stateContext.TransitionTo(idleState);
  }

  protected virtual void Awake()
  {
    tower = GameManager.Instance.tower;

    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();

    roleComponent = GetComponent<EntityRoleComponent>(); 
    sanityComponent = GetComponent<SanityComponent>();
    healthComponent = GetComponent<HealthComponent>();

    attackState = new AttackState(this);
    idleState = new IdleState(this);
    moveState = new MoveState(this);
    stunState = new StunState(this);

    stateContext = new StateContext(idleState);

    sanityComponent.OnNoSanity += ToggleRole;
    healthComponent.OnNoHealth += Destruct;

    attackRange.OnObjectEnterRange += TargetEnterAttackRange;
    attackRange.OnObjectLeaveRange += TargetLeaveAttackRange;

    // weapon.OnEndUse += EndWeaponUse;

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
    stateContext.UpdateState();
  }

  // Use weapon
  public virtual void Attack(Vector2? dir = null, Action OnEnd = null)
  {
    weapon.Use(dir);
    weapon.OnEndUse = OnEnd;
  }

  public virtual void ResetAttack() {}
  public virtual void StopAttack() {}
  public abstract void Destruct();

  public void ReceiveDamage(float value)
  {
    if (!gameObject.activeSelf) return;
    healthComponent.AffectHealth(-value);
  }

  public void ReceiveKnockback(Vector2 dir, float value)
  {
    if (!gameObject.activeSelf) return;
    rb.AddForce(dir * value);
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

  public void SetMoveTarget(GameObject moveTarget)
  {
    this.moveTarget = moveTarget;
  }

  public void SetAttackTarget(GameObject attackTarget)
  {
    this.attackTarget = attackTarget;
  }

  public void SetAttackTransform(Transform attackTransform)
  {
    this.attackTransform = attackTransform;
  }
  
  public GameObject FindMoveTarget(bool findOpposite = true)
  {
    // Main will use the detect range to find nearest
    
    // This should be secondary
    if (EType == EntityType.Enemy)
    {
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

  private void TargetEnterAttackRange(GameObject gameObject)
  {
    attackTarget = gameObject;
  }
  
  private void TargetLeaveAttackRange(GameObject gameObject)
  {
    attackTarget = null;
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
    }
  }

  private void SetRole(EntityType type)
  {
    EType = type;

    roleComponent.ChangeRole(type);
    attackRange.ChangeRole(type);

    if (weapon && weapon.TryGetComponent(out EntityRoleComponent weaponRole))
    {
      weaponRole.ChangeRole(type, changeObjectLayer: false);
    }

    moveTarget = null;
    attackTarget = null;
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

  private IEnumerator Delay(float delay, Action action)
  {
    yield return new WaitForSeconds(delay);
    action?.Invoke();
  }
}
