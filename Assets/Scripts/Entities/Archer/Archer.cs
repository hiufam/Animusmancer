using System;
using UnityEngine;

public class Archer : Entity
{
  [Header("Objects")]
  public GameObject hand;

  public override RoleType RType => RoleType.Archer;

  protected override void Start()
  {
    base.Start();
    
    if (weapon)
    {
      weapon.SetOwner(gameObject, hand.transform);
    }
  }

  public override void Attack(Vector2? dir = null, Action OnEnd = null)
  {
    if (attackTransform)
    {
      float distance = Vector2.Distance(attackTransform.position, transform.position);
      if (weapon.WType == WeaponType.Bow)
      {
        ((Bow)weapon).Prepare(distance);
      }
    }

    base.Attack(dir, OnEnd);
  }

  public override void Destruct()
  {
  }
}
