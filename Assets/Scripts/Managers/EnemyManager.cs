using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour, IAddonRecipent
{
  [Header("Attributes")]
  public float spawnInterval = 1f;
  public float enableArcherSpawningAt = 5;
  public float enableKnightSpawningAt = 0;

  [Header("Objects")]
  public RectTransform spawnRect;

  [Header("Reading")]
  public float knightSpawnInterval = 1f;
  public int knightsSpawnCount = 1;
  public float archerSpawnInterval = 1f;
  public int archerSpawnCount = 1;
  public bool IsArcherSpawningEnabled() => ExperienceManager.Instance.currentLevel >= enableArcherSpawningAt;
  public bool IsKnightSpawningEnabled() => ExperienceManager.Instance.currentLevel >= enableKnightSpawningAt;

  public static EnemyManager Instance;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    StartSpawner();
  }

  private void StartSpawner()
  {
    StartCoroutine(Spawn(knightsSpawnCount, knightSpawnInterval, IsKnightSpawningEnabled, SpawnKnight));
    StartCoroutine(Spawn(archerSpawnCount, archerSpawnInterval, IsArcherSpawningEnabled, SpawnArcher));
  }

  private IEnumerator Spawn(int amount, float spawnInterval, Func<bool> IsEnabled, Action spawn)
  {
    float elapsedTime = 0f;

    while (elapsedTime < spawnInterval)
    {
      if ((IsEnabled?.Invoke()).Value)
      {
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= spawnInterval)
        {
          for (int i = 0; i < amount; i++)
          {
            spawn?.Invoke();
          }
          elapsedTime = 0f;
        }
      }

      yield return null;
    }
  }

  private void SpawnKnight()
  {
    Knight knight = KnightsPool.Instance.pool.Get();
    knight.Initialize(PickSpawnPosition());    
  }

  private void SpawnArcher()
  {
    Archer archer = ArchersPool.Instance.pool.Get();
    archer.Initialize(PickSpawnPosition());    
  }
  
  private Vector2 PickSpawnPosition()
  {
    bool onVerticalPos = UnityEngine.Random.value > 0.5 ? true : false;
    
    if (onVerticalPos)
    {
      float x = UnityEngine.Random.Range(-spawnRect.rect.width / 2, spawnRect.rect.width / 2);
      return new Vector2(x, -spawnRect.rect.height / 2);
    }
    else
    {
      bool onLeft = UnityEngine.Random.value > 0.5 ? true : false;

      float y = UnityEngine.Random.Range(-spawnRect.rect.height / 2, spawnRect.rect.height / 2);
      float x = spawnRect.rect.width / 2;

      if (onLeft)
      {
        return new Vector2(-x, y);
      }
      else
      {
        return new Vector2(x, y);        
      }
    }
  }

  public AddonTargetType[] GetAddonTags()
  {
    AddonTargetType[] addonTargetTypes = new AddonTargetType[1]
    {
      AddonTargetType.Spawner
    };
    return addonTargetTypes;
  }

  public void InitializeAddons(Addon[] addons)
  {
    for (int i = 0; i < addons.Length; i++)
    {
      Addon addon = addons[i];
      if (addon.AddonTargetType != AddonTargetType.Spawner) continue;
      
      SpawnerAddon spawnerAddon = (SpawnerAddon)addon;

      List<SpawnerFloatModifer> spawnerFloatModifers = spawnerAddon.spawnerFloatModifers; 
      spawnerFloatModifers.ForEach(modifer =>
      {
        switch (modifer.type)
        {
          case SpawnerFloatAddonModifyType.KnightsSpawnCount: 
            knightsSpawnCount += (int)modifer.value;
            break;

          case SpawnerFloatAddonModifyType.ArchersSpawnCount: 
            archerSpawnCount += (int)modifer.value;
            break;          

          case SpawnerFloatAddonModifyType.KnightSpawnrate:
            knightSpawnInterval -= modifer.value;
            break;
          
          case SpawnerFloatAddonModifyType.ArcherSpawnrate:
            archerSpawnInterval -= modifer.value;
            break;
        }
      });
    }
  }
}
