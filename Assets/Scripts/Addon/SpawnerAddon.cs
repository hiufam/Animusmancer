
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum SpawnerFloatAddonModifyType
{
  EnemiesSpawnCount,
  KnightsSpawnCount,
  ArchersSpawnCount,
  EnemySpawnrate,
  ArcherSpawnrate,
  KnightSpawnrate,
}

[Serializable]
public struct SpawnerFloatModifer
{
  public SpawnerFloatAddonModifyType type;
  public float value;
}

[CreateAssetMenu(fileName = "SpawnerAddon", menuName = "Addons/SpawnerAddon")]
public class SpawnerAddon : Addon
{
  public override AddonType AddonType => AddonType.SpawnerFloat;
  public override AddonStatusType StatusType => AddonStatusType.Negative;
  public override AddonTargetType AddonTargetType => AddonTargetType.Spawner;
  public List<SpawnerFloatModifer> spawnerFloatModifers = new();
  public override bool IsEnabled()
  {
    for (int i = 0; i < spawnerFloatModifers.Count; i++)
    {
      SpawnerFloatModifer modifier = spawnerFloatModifers[i];
    
      if (!EnemyManager.Instance.IsArcherSpawningEnabled() && (
        modifier.type == SpawnerFloatAddonModifyType.ArchersSpawnCount || 
        modifier.type == SpawnerFloatAddonModifyType.ArcherSpawnrate))
      {
        return false;     
      }

      if (!EnemyManager.Instance.IsKnightSpawningEnabled() && (
        modifier.type == SpawnerFloatAddonModifyType.KnightsSpawnCount || 
        modifier.type == SpawnerFloatAddonModifyType.KnightSpawnrate))
      {
        return false;     
      }
    }

    return true;
  }
}
