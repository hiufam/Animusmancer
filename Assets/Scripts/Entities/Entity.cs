using UnityEngine;

public enum RoleType
{
  Knight,
}

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public abstract class Entity : MonoBehaviour
{
  public abstract EntityType EType { get; }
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
  [HideInInspector] public Rigidbody2D rb;
  [HideInInspector] public Collider2D cl;
  private EntityRoleComponent roleComponent;
  private SanityComponent sanityComponent;

  public void Init(Vector2 pos)
  {
    transform.position = pos;
  }

  private void Awake()
  {
    tower = GameManager.Instance.tower;

    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
    
    roleComponent = GetComponent<EntityRoleComponent>(); 
    sanityComponent = GetComponent<SanityComponent>();

    attackState = new AttackState(this);
    idleState = new IdleState(this);
    moveState = new MoveState(this);

    stateContext = new StateContext(idleState);
    
    sanityComponent.OnNoSanity += ToggleRole;

    // Debug
    stateContext.OnTransition += DebugCheckState;
  }

  private void Start()
  {
    roleComponent.ChangeRole(EntityType.Enemy);
    attackRange.ChangeRole(EntityType.Enemy);

    stateContext.TransitionTo(moveState);
    moveTarget = GameManager.Instance.tower.gameObject;

    attackRange.OnObjectEnterRange += TransitToAttack;
    attackRange.OnObjectLeaveRange += TransitToMove;

    roleComponent.ChangeRole(EntityType.Enemy);
  }

  private void FixedUpdate()
  {
    stateContext.FixedUpdateState();
  }

  private void TransitToAttack(GameObject gameObject)
  {
    stateContext.TransitionTo(attackState);
  }
  
  private void TransitToMove(GameObject gameObject)
  {
    stateContext.TransitionTo(moveState);
  }

  private void ToggleRole()
  {
    if (roleComponent.type == EntityType.Friendly)
    {
      roleComponent.ChangeRole(EntityType.Enemy);
      attackRange.ChangeRole(EntityType.Enemy);
    }
    else if (roleComponent.type == EntityType.Enemy)
    {
      roleComponent.ChangeRole(EntityType.Friendly);
      attackRange.ChangeRole(EntityType.Friendly);
    }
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
