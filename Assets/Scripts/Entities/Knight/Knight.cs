
using UnityEngine;

public class Knight : Entity
{
  public override RoleType RType => RoleType.Knight;

  [Header("Objects")]
  public KnightArm knightArm;
  public GameObject elbow;
  public GameObject hand;

  protected override void Awake()
  {
    base.Awake();
  }

  protected override void Start()
  {
    base.Start();
    
    if (weapon)
    {
      weapon.SetOwner(gameObject, hand.transform);
    }
  }

  protected override void Update()
  {
    base.Update();
  }

  public override void Attack()
  {
    base.Attack();

    RotateArm();

    weapon.Use();
    knightArm.Swing();
  }

  public override void ResetAttack()
  {
    base.ResetAttack();

    knightArm.Reset();
    elbow.transform.rotation = Quaternion.identity;
  }

  public override void Destruct()
  {
    KnightsPool.Instance.pool.Release(this);
  }

  private void RotateArm()
  {
    if (attackTarget)
    {
      Vector2 dir = attackTarget.transform.position - elbow.transform.position;

      float angle = transform.localScale.x > 0 ? 180 + Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg : Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
      elbow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
  }
}
