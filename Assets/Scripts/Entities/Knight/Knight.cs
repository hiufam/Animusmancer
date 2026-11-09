
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public struct KnightOriginalAttributes
{
  public float leaderChance;
}

public class Knight : Entity
{
  public override RoleType RType => RoleType.Knight;

  [Header("Knight Attributes")]
  public KnightOriginalAttributes knightOriginalAttributes;

  [Header("Knight Reading")]
  public float leaderChance = 0.1f;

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

  public override AddonTargetType[] GetAddonTags()
  {
    AddonTargetType[] entityAddonTargetTypes =  base.GetAddonTags();
    AddonTargetType[] addonTargetTypes = new AddonTargetType[2];
    
    switch (EType)
    {
      case EntityType.Enemy:
        addonTargetTypes[0] = AddonTargetType.EnemyKnight;
        break;

      case EntityType.Friendly:
        addonTargetTypes[0] = AddonTargetType.FriendlyKnight;
        break;
    }

    addonTargetTypes[1] = entityAddonTargetTypes[0];
    
    return addonTargetTypes;
  }

  public override void Attack(Vector2? initDir, float increasedDamage, float increasedSanityDamage, Action OnEnd)
  {
    RotateArm(initDir);

    knightArm.Swing();

    weapon.Use(initDir, increasedDamage, increasedSanityDamage);
    weapon.OnEndUse = OnEnd;
  }

  public override void ResetAttack()
  {
    
  }

  public override void StopAttack()
  {
    knightArm.Reset();
    elbow.transform.rotation = Quaternion.identity;
  }

  public override void Destruct()
  {
    KnightsPool.Instance.pool.Release(this);

    if (EType == EntityType.Enemy)
    {
      ExperienceManager.Instance.GainExp(exp);
    }
  }

  public override void InitializeAttributes()
  {
    base.InitializeAttributes();

    leaderChance = knightOriginalAttributes.leaderChance;
  }

  public override void InitializeAddons(Addon[] addons)
  {
    base.InitializeAddons(addons);
    
    if (addons == null) return;
    for (int i = 0; i < addons.Length; i++)
    {
      Addon addon = addons[i];

      List<KnightFloatModifer> knightFloatModifers = new();
      if (addon.AddonTargetType == AddonTargetType.EnemyKnight && EType == EntityType.Enemy)
      {
        knightFloatModifers = ((EnemyKnightAddon)addon).knightFloatModifers;
      }
      if (addon.AddonTargetType == AddonTargetType.FriendlyKnight && EType == EntityType.Friendly)
      {
        knightFloatModifers = ((FriendlyKnightAddon)addon).knightFloatModifers;
      }
    
      knightFloatModifers.ForEach((modier) =>
      {
        switch (modier.type)
        {
          case KnightFloatAddonModifyType.leaderChance:
            leaderChance += modier.value;
            break;          
        }
      });
    }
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
    return true;
  }
}
