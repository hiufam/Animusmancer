using UnityEngine;

public enum EntityType
{
  Enemy,
  Friendly,
}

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
  
  // Components
  [HideInInspector] public Rigidbody2D rb;
  [HideInInspector] public Collider2D cl;

  [Header("Reading")]
  public GameObject target;
  public string currentState = "";

  // State
  public AttackState attackState;
  public IdleState idleState;
  public MoveState moveState;
  public StateContext stateContext;

  private void Awake()
  {
    tower = GameManager.instance.tower;

    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
  
    attackState = new AttackState(this);
    idleState = new IdleState(this);
    moveState = new MoveState(this);

    stateContext = new StateContext(idleState);
    
    // Debug
    stateContext.OnTransition += DebugCheckState;
  }

  private void Start()
  {
    stateContext.TransitionTo(moveState);
    target = GameManager.instance.tower.gameObject;

    attackRange.OnObjectEnterRange += TransitToAttack;
    attackRange.OnObjectLeaveRange += TransitToMove;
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
