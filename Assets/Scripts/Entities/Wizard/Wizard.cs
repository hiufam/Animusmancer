using System;
using UnityEngine;

public class Wizard : Entity
{
  [Header("Objects")]
  public GameObject hand;
  public GameObject elbow;

  public override RoleType RType => RoleType.Wizard;

  protected override void Start()
  {
    base.Start();
    
    if (weapon)
    {
      weapon.SetOwner(gameObject, hand.transform);
    }
  }

  public override void Attack(Vector2? initDir, float increasedDamage, float increasedSanityDamage, Action OnEnd)
  {
    Vector2? value = PrepareWeapon(attackPosition);
    Vector2? predictedDir = value != null ? value : initDir; 

    // RotateArm(predictedDir);

    weapon.Use(predictedDir, increasedDamage, increasedSanityDamage);
    weapon.OnEndUse = OnEnd;
  }

  public override void ResetAttack()
  {
    // knightArm.Reset();
    // elbow.transform.rotation = Quaternion.identity;
  }

  public override void StopAttack()
  {
    elbow.transform.rotation = Quaternion.identity;
  }

  public override void Destruct()
  {
    WizardPool.Instance.pool.Release(this);

    if (EType == EntityType.Enemy)
    {
      ExperienceManager.Instance.GainExp(exp);
    }
  }

    private void RotateArm(Vector2? initDir = null, float offset = -30f)
  {
    if (initDir == null && attackTarget == null) return;
    Vector2 dir = initDir != null ? initDir.Value : attackTarget.transform.position - elbow.transform.position;

    float angle = transform.localScale.x > 0 ? 
      Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + offset + 180 : 
      Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - offset;
    elbow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  private Vector2? PrepareWeapon(Vector2? attackPosition)
  {
    if (weapon.WType != WeaponType.Bow || attackPosition == null) return null;
    if (attackTarget != null && attackTarget.TryGetComponent(out Entity entity))
    {
      return ((Bow)weapon).Prepare(attackPosition.Value, predictedTime: 0.5f, entity);
    }
    else
    {
      return ((Bow)weapon).Prepare(attackPosition.Value);      
    }
  }
}