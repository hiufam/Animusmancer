using System;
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
  public float damage = 1f;
  public AttackRange attackRange;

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
  [HideInInspector] protected Rigidbody2D rb;
  [HideInInspector] protected Collider2D cl;
  protected EntityRoleComponent roleComponent;
  protected SanityComponent sanityComponent;
  protected HealthComponent healthComponent;

  public void Init(Vector2 pos)
  {
    transform.position = pos;

    healthComponent.ResetHealth();
    sanityComponent.ResetSanity();

    SetRole(EntityType.Enemy);
  }

  private void Awake()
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
    // stateContext.OnTransition += DebugCheckState;
  }

  private void Start()
  {
  }

  private void FixedUpdate()
  {
    stateContext.FixedUpdateState();
  }

  private void Update()
  {
    DebugCheckState(stateContext.state);
    stateContext.UpdateState();
  }

  public abstract void Destruct();

  public void SetMoveTarget(GameObject moveTarget)
  {
    this.moveTarget = moveTarget;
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
