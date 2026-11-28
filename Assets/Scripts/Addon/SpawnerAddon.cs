
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum SpawnerFloatAddonModifyType
{
  EnemiesSpawnCount,
  EnemySpawnrate,
  KnightsSpawnCount,
  KnightSpawnrate,
  ArchersSpawnCount,
  ArcherSpawnrate,
  BomberSpawnCount,
  BomberSpawnRate,
  WizardSpawnCount,
  WizardSpawnRate,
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

      if (!EnemyManager.Instance.IsKnightSpawningEnabled() && (
        modifier.type == SpawnerFloatAddonModifyType.KnightsSpawnCount || 
        modifier.type == SpawnerFloatAddonModifyType.KnightSpawnrate))
      {
        return false;     
      }

      if (!EnemyManager.Instance.IsArcherSpawningEnabled() && (
        modifier.type == SpawnerFloatAddonModifyType.ArchersSpawnCount || 
        modifier.type == SpawnerFloatAddonModifyType.ArcherSpawnrate))
      {
        return false;     
      }

      if (!EnemyManager.Instance.IsBomberSpawningEnabled() && (
        modifier.type == SpawnerFloatAddonModifyType.BomberSpawnCount || 
        modifier.type == SpawnerFloatAddonModifyType.BomberSpawnRate))
      {
        return false;     
      }
      if (!EnemyManager.Instance.IsWizardSpawningEnabled() && (
        modifier.type == SpawnerFloatAddonModifyType.WizardSpawnCount || 
        modifier.type == SpawnerFloatAddonModifyType.WizardSpawnRate))
      {
        return false;     
      }
    }

    return true;
  }

  public override string GetTypeString(string append = null)
  {
    string appendStr = ""; 
    spawnerFloatModifers.ForEach(mod =>
    {
      appendStr += "_" + mod.type.ToString();
    });

    if (append != null)
    {
      appendStr += append;
    }

    return base.GetTypeString(appendStr);
  }
}
