using System;
using System.Collections.Generic;
using UnityEngine;

public enum RoleType
{
  Knight,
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
  public GameObject moveTarget;
  public GameObject attackTarget;
  public string currentState = "";

  // State
  public AttackState attackState;
  public IdleState idleState;
  public MoveState moveState;
  public StateContext stateContext;

  // Components
  [HideInInspector] public Rigidbody2D rb;
  [HideInInspector] public Collider2D cl;
  protected EntityRoleComponent roleComponent;
  protected SanityComponent sanityComponent;
  protected HealthComponent healthComponent;

  public void Init(Vector2 pos)
  {
    transform.position = pos;

    healthComponent.ResetHealth();
    sanityComponent.ResetSanity();

    ResetAttack();

    SetRole(EntityType.Enemy);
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

    stateContext = new StateContext(idleState);
    sanityComponent.OnNoSanity += ToggleRole;
    healthComponent.OnNoHealth += Destruct;

    attackRange.OnObjectEnterRange += TargetEnterAttackRange;
    attackRange.OnObjectLeaveRange += TargetLeaveAttackRange;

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
  public virtual void Attack() {}
  public virtual void ResetAttack() {}
  public abstract void Destruct();

  public void SetMoveTarget(GameObject moveTarget)
  {
    this.moveTarget = moveTarget;
  }
  
  public void FindMoveTarget(bool findOpposite = true)
  {
    // Main will use the detect range to find nearest
    
    // This should be secondary
    if (EType == EntityType.Enemy)
    {
      SetMoveTarget(GameManager.Instance.tower.gameObject);  
      stateContext.TransitionTo(moveState);
    }
    else if (EType == EntityType.Friendly)
    {
      List<Entity> entities = GameManager.Instance.tower.towerDetection.entities;
      if (entities.Count == 0) return;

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
        SetMoveTarget(closestTarget.gameObject);
        stateContext.TransitionTo(moveState);
      }
    }
  }

  private void TargetEnterAttackRange(GameObject gameObject)
  {
    stateContext.TransitionTo(attackState);
    attackTarget = gameObject;
  }
  
  private void TargetLeaveAttackRange(GameObject gameObject)
  {
    stateContext.TransitionTo(idleState);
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
}
