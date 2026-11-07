using System;
using System.Collections.Generic;
using UnityEngine;

public enum AddonType
{
  EntityFloat,
}

public enum AddonStatusType
{
  Neutral,
  Positive,
  Negative,
}

public enum AddonTargetType
{
  Player,
  Enemy,
  Friendly,
  EnemyKnight,
  FriendlyKnight,
  EnemyArcher,
  FriendlyArcher,
}

public enum EntityFloatAddonModifyType
{
  Health,
  Sanity,
  AttackSpeed,
  Speed,
  Damage,
  SanityDamage,
}

public enum KnightFloatAddonModifyType
{
  leaderChance,
}

[Serializable]
public struct EntityFloatModifer
{
  public EntityFloatAddonModifyType type;
  public float value;
}

[Serializable]
public struct KnightFloatModifer
{
  public KnightFloatAddonModifyType type;
  public float value;
}

public abstract class Addon : ScriptableObject
{
  public abstract AddonType AddonType { get; }
  public abstract AddonStatusType StatusType { get; }
  public abstract AddonTargetType AddonTargetType { get; }
  public int tier;
}
