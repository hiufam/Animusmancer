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

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public abstract class Entity : MonoBehaviour
{
  public abstract EntityType EType { get; }
  public abstract RoleType RType { get; }

  [Header("Attributes")]
  public float speed = 1f;
  public GameObject target;

  protected Tower tower;
  
  // Components
  [HideInInspector]
  public Rigidbody2D rb;
  [HideInInspector]
  public Collider2D cl;

  // State
  protected AttackState attackState;
  protected IdleState idleState;
  protected MoveState moveState;
  protected StateContext stateContext;

  private void Awake()
  {
    tower = GameManager.instance.tower;

    rb = GetComponent<Rigidbody2D>();
    cl = GetComponent<Collider2D>();
  
    attackState = new AttackState(this);
    idleState = new IdleState(this);
    moveState = new MoveState(this);

    stateContext = new StateContext(moveState);
  }

  private void Start()
  {
    target = GameManager.instance.tower.gameObject;
  }

  private void FixedUpdate()
  {
    stateContext.FixedUpdateState();
  }
}
