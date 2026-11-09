using System;
using System.Collections.Generic;

public enum EntityFloatAddonModifyType
{
  HealthIncrease,
  SanityIncrease,
  AttackSpeedIncrease,
  SpeedIncrease,
  DamageIncrease,
  SanityDamageIncrease,
}

[Serializable]
public struct EntityFloatModifer
{
  public EntityFloatAddonModifyType type;
  public float value;
}


public enum KnightFloatAddonModifyType
{
  leaderChance,
}

[Serializable]
public struct KnightFloatModifer
{
  public KnightFloatAddonModifyType type;
  public float value;
}


public abstract class EntityFloatAddon : Addon
{
  public override AddonType AddonType => AddonType.EntityFloat;
  public List<EntityFloatModifer> entityFloatModifers;
}
