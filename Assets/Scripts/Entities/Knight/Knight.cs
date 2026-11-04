
using System;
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

    if (weapon.WType == WeaponType.Sword)
    {
      ((Sword)weapon).OnContact += WeaponContact;
      // weapon.OnEndUse = OnEndWeaponUse;
    }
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

  public override void Attack(Vector2? initDir, Action OnEnd)
  {
    base.Attack(initDir, OnEnd);

    RotateArm(initDir);
    knightArm.Swing();
  }

  public override void ResetAttack()
  {
    base.ResetAttack();

    // knightArm.Reset();
    elbow.transform.rotation = Quaternion.identity;
  }

  public override void Destruct()
  {
    KnightsPool.Instance.pool.Release(this);
  }

  private void RotateArm(Vector2? initDir = null, float offset = 90)
  {
    if (initDir == null && attackTarget == null) return;
    Vector2 dir = initDir != null ? initDir.Value : attackTarget.transform.position - elbow.transform.position;

    float angle = transform.localScale.x > 0 ? 
      Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + offset + 180 : 
      Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - offset;
    elbow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  private bool WeaponContact(Collider2D collider2D)
  {
    // if (collider2D.TryGetComponent(out Entity entity))
    // {
    //   if (entity.gameObject != attackTarget) return false;
    // }

    return true;
  }
}
