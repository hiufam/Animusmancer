using System;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

[Serializable]
public struct BomberOriginalAttributes
{
  public float leaderChanceIncrease;
}

public class Bomber : Entity
{
  [Header("Bomber Attributes")]
  public float baseLeaderChance = 1f;
  public BomberOriginalAttributes bomberOriginalAttributes;

  [Header("Objects")]
  public GameObject leaderAccessory;
  public GameObject hand;
  public GameObject elbow;

  [Header("Bomber Reading")]
  public bool isLeader;
  public float leaderChanceIncrease = 0f;

  public override RoleType RType => RoleType.Bomber;

  protected override void Start()
  {
    base.Start();
    
    if (weapon)
    {
      weapon.SetOwner(gameObject, hand.transform);
    }
  }

  public override void Attack(Vector2? direction)
  {
    Vector2? value = PrepareWeapon(attackPosition);
    Vector2? attackDirection = value != null ? value.Value : direction; 

    if (attackDirection == null || attackDirection.Value == Vector2.zero) return;

    UseWeapon(attackDirection.Value);
  }

  public override void StopAttack()
  {
    base.StopAttack();

    elbow.transform.localRotation = Quaternion.identity;
  }

  public override void Destruct()
  {
    base.Destruct();

    StartCoroutine(Delay(6f, () =>
    {
      BombersPool.Instance.pool.Release(this);
    }));
  }

  public override AddonTargetType[] GetAddonTags()
  {
    AddonTargetType[] entityAddonTargetTypes =  base.GetAddonTags();
    AddonTargetType[] addonTargetTypes = new AddonTargetType[2];
    
    switch (EType)
    {
      case EntityType.Enemy:
        addonTargetTypes[0] = AddonTargetType.EnemyBomber;
        break;

      case EntityType.Friendly:
        addonTargetTypes[0] = AddonTargetType.FriendlyBomber;
        break;
    }

    addonTargetTypes[1] = entityAddonTargetTypes[0];
    
    return addonTargetTypes;
  }


  public override void InitializeAttributes()
  {
    base.InitializeAttributes();

    leaderChanceIncrease = bomberOriginalAttributes.leaderChanceIncrease;
  }

  public override void InitializeAddons(Addon[] addons)
  {
    base.InitializeAddons(addons);
    
    if (addons == null) return;
    for (int i = 0; i < addons.Length; i++)
    {
      Addon addon = addons[i];

      List<BomberFloatModifer> bomberFloatModifers = new();
      if (addon.AddonTargetType == AddonTargetType.EnemyBomber && EType == EntityType.Enemy)
      {
        bomberFloatModifers = ((EnemyBomberAddon)addon).bomberFloatModifers;
      }
      if (addon.AddonTargetType == AddonTargetType.FriendlyBomber && EType == EntityType.Friendly)
      {
        bomberFloatModifers = ((FriendlyBomberAddon)addon).bomberFloatModifers;
      }
    
      bomberFloatModifers.ForEach((modier) =>
      {
        switch (modier.type)
        {
          case BomberFloatAddonModifyType.leaderChance:
            leaderChanceIncrease += modier.value;
            break;
        }
      });
    }

    CheckLeader();
  }

  public override void InitializeComponentsAttributes()
  {
    healthComponent.SetMaxHealth((int)(baseMaxHealth + maxHealthIncrease) * (isLeader ? 1.5f : 1), refillHealth: false);
    sanityComponent.SetMaxSanity((int)(baseSanity + maxSanityIncrease) * (isLeader ? 1.5f : 1), refillSanity: true);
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
    if (weapon.WType != WeaponType.BombSlinger || attackPosition == null) return null;
    if (attackTarget != null && attackTarget.TryGetComponent(out Entity entity))
    {
      return ((BombSlinger)weapon).Prepare(attackPosition.Value, predictedTime: 0.5f, entity);
    }
    else
    {
      return ((BombSlinger)weapon).Prepare(attackPosition.Value);      
    }
  }

  private void CheckLeader()
  {
    if (EType == EntityType.Enemy)
    {
      isLeader = UnityEngine.Random.value < (baseLeaderChance + leaderChanceIncrease);
      ((BombSlinger)weapon).isLeaderWeapon = isLeader;
    }
    else
    {
      isLeader = false;
      ((BombSlinger)weapon).isLeaderWeapon = false;
    }
    leaderAccessory.SetActive(isLeader);
  }
}
