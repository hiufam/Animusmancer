using UnityEngine;

public enum AddonType
{
  EntityFloat,
  SpawnerFloat,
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
  Spawner,
  Enemy,
  Friendly,
  EnemyKnight,
  FriendlyKnight,
  EnemyArcher,
  FriendlyArcher,
  EnemyBomber,
  FriendlyBomber,
  EnemyWizard,
  FriendlyWizard,
}

public abstract class Addon : ScriptableObject
{
  public abstract AddonType AddonType { get; }
  public abstract AddonStatusType StatusType { get; }
  public abstract AddonTargetType AddonTargetType { get; }
  public int tier;
  public Sprite icon;
  public Sprite subIcon;
  public virtual string GetTypeString(string append = null)
  {
    string str = AddonType.ToString() + "_" + StatusType.ToString() + "_" + AddonTargetType.ToString();
    if (append != null)
    {
      str += append;
    }
    return str;
  }
  public virtual bool IsEnabled()
  {
    return true;
  }
}
