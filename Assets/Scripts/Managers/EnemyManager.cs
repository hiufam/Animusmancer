using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SpawnAttributes
{
  public float spawnInterval = 1f;
  public int spawnCount = 1;

  public SpawnAttributes ShallowCopy()
  {
    return (SpawnAttributes)MemberwiseClone();
  }
}

public class EnemyManager : MonoBehaviour, IAddonRecipent
{
  [Header("Attributes")]
  public float spawnInterval = 1f;
  public float spawnIntervalIncreaseFactor = 0.08f;
  public float attributesUpdateInterval = 1f;
  public float enableKnightSpawningAt = 0;
  public float enableArcherSpawningAt = 5;
  public float enableBomberSpawningAt = 1;
  public float enableWizardSpawningAt = 1;

  public SpawnAttributes originalKnightSpawnAttributes;
  public SpawnAttributes originalArcherSpawnAttributes;
  public SpawnAttributes originalBomberSpawnAttributes;
  public SpawnAttributes originalWizardSpawnAttributes;

  [Header("Objects")]
  public RectTransform spawnRect;

  [Header("Reading")]
  public SpawnAttributes newKnightSpawnAttributes;
  public SpawnAttributes newArcherSpawnAttributes;
  public SpawnAttributes newBomberSpawnAttributes;
  public SpawnAttributes newWizardSpawnAttributes;
  public Addon[] addons = new Addon[0];
  public bool IsArcherSpawningEnabled() => ExperienceManager.Instance.currentLevel >= enableArcherSpawningAt;
  public bool IsKnightSpawningEnabled() => ExperienceManager.Instance.currentLevel >= enableKnightSpawningAt;
  public bool IsBomberSpawningEnabled() => ExperienceManager.Instance.currentLevel >= enableBomberSpawningAt;
  public bool IsWizardSpawningEnabled() => ExperienceManager.Instance.currentLevel >= enableWizardSpawningAt;

  private Coroutine spawnKnightRoutine;
  private Coroutine spawnArcherRoutine;
  private Coroutine spawnBomberRoutine;
  private Coroutine spawnWizardRoutine;

  public static EnemyManager Instance;

  private void Awake()
  {
    Instance = this;
  }

  public void StartSpawners()
  {
    ResetAttributes();
    ResetSpawner();

    StartCoroutine(UpdateAttributes());
  }

  public void StopSpawners()
  {
    StopSpawner();
  }

  private void ResetSpawner()
  {
    StopSpawner();
    StartSpawner();
  }

  private void StartSpawner()
  {
    StartSpawnKnight();
    StartSpawnArcher();
    StartSpawnBomber();
    StartSpawnWizard();
  }

  private void StopSpawner()
  {
    StopSpawnKnight();
    StopSpawnArcher();
    StopSpawnBomber();
    StopSpawnWizard();
  }

  private IEnumerator Spawn(SpawnAttributes spawnAttributes, Func<bool> IsEnabled, Action spawn)
  {
    float elapsedTime = 0f;

    while (elapsedTime < spawnAttributes.spawnInterval)
    {
      if ((IsEnabled?.Invoke()).Value)
      {
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= spawnAttributes.spawnInterval)
        {
          for (int i = 0; i < spawnAttributes.spawnCount; i++)
          {
            spawn?.Invoke();
          }
          elapsedTime = 0f;
        }
      }

      yield return null;
    }
  }

  private void StartSpawnKnight()
  {
    spawnKnightRoutine = StartCoroutine(Spawn(newKnightSpawnAttributes, IsKnightSpawningEnabled, GetKnight));
  }

  private void StopSpawnKnight()
  {
    if (spawnKnightRoutine != null)
    {
      StopCoroutine(spawnKnightRoutine);
    }
  }

  private void StartSpawnArcher()
  {
    spawnArcherRoutine = StartCoroutine(Spawn(newArcherSpawnAttributes, IsArcherSpawningEnabled, GetArcher));
  }

  private void StopSpawnArcher()
  {
    if (spawnArcherRoutine != null)
    {
      StopCoroutine(spawnArcherRoutine);
    }
  }

  private void StartSpawnBomber()
  {
    spawnBomberRoutine = StartCoroutine(Spawn(newBomberSpawnAttributes, IsBomberSpawningEnabled, GetBomber));
  }

  private void StopSpawnBomber()
  {
    if (spawnBomberRoutine != null)
    {
      StopCoroutine(spawnBomberRoutine);
    }
  }

  private void StartSpawnWizard()
  {
    spawnWizardRoutine = StartCoroutine(Spawn(newWizardSpawnAttributes, IsWizardSpawningEnabled, GetWizard));
  }

  private void StopSpawnWizard()
  {
    if (spawnWizardRoutine != null)
    {
      StopCoroutine(spawnWizardRoutine);
    }
  }


  private void GetBomber()
  {
    Bomber bomber = BombersPool.Instance.pool.Get();
    bomber.Initialize(PickSpawnPosition());    
  }

  private void GetKnight()
  {
    Knight knight = KnightsPool.Instance.pool.Get();
    knight.Initialize(PickSpawnPosition());    
  }

  private void GetArcher()
  {
    Archer archer = ArchersPool.Instance.pool.Get();
    archer.Initialize(PickSpawnPosition());    
  }

  private void GetWizard()
  {
    Wizard wizard = WizardPool.Instance.pool.Get();
    wizard.Initialize(PickSpawnPosition());    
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

  private IEnumerator UpdateAttributes()
  {
    float elapsedTime = 0f;

    while (elapsedTime < attributesUpdateInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= attributesUpdateInterval)
      {
        ApplyAddons();
        elapsedTime = 0f;
      }

      yield return null;
    }
  }

  private void ApplyAddons()
  {
    int currentAddonsCount = addons.Length;

    Addon[] newAddons = GetAddons();

    int newAddonsCount = newAddons.Length;

    if (currentAddonsCount != newAddonsCount)
    {
      ResetAttributes();
      InitializeAddons(newAddons);
      ResetSpawner();
    }

    addons = newAddons;
  }

  private void ResetAttributes()
  {
    newKnightSpawnAttributes = originalKnightSpawnAttributes.ShallowCopy();
    newArcherSpawnAttributes = originalArcherSpawnAttributes.ShallowCopy();
    newBomberSpawnAttributes = originalBomberSpawnAttributes.ShallowCopy();
    newWizardSpawnAttributes = originalWizardSpawnAttributes.ShallowCopy();
  }

  private Addon[] GetAddons()
  {
    AddonTargetType[] tags = GetAddonTags();
    List<Addon> addons = new();
    
    foreach (var tag in tags)
    {
      List<Addon> subAddons = AddonsManager.Instance.GetAddons(tag);
      if (subAddons == null) continue;
      foreach (var item in subAddons)
      {
        addons.Add(item);
      }
    }
    Addon[] arr = addons.ToArray();

    return arr;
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
    float knightSpawnIntervalIncreased = 0f;
    float archerSpawnIntervalIncreased = 0f;
    float bomberSpawnIntervalIncreased = 0f;
    float wizardSpawnIntervalIncreased = 0f;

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
            newKnightSpawnAttributes.spawnCount += (int)modifer.value;
            break;

          case SpawnerFloatAddonModifyType.ArchersSpawnCount: 
            newArcherSpawnAttributes.spawnCount += (int)modifer.value;
            break;          

          case SpawnerFloatAddonModifyType.BomberSpawnCount: 
            newBomberSpawnAttributes.spawnCount += (int)modifer.value;
            break;       

          case SpawnerFloatAddonModifyType.WizardSpawnCount: 
            newWizardSpawnAttributes.spawnCount += (int)modifer.value;
            break;       

          case SpawnerFloatAddonModifyType.KnightSpawnrate:
            knightSpawnIntervalIncreased += modifer.value;
            break;
          
          case SpawnerFloatAddonModifyType.ArcherSpawnrate:
            archerSpawnIntervalIncreased += modifer.value;
            break;

          case SpawnerFloatAddonModifyType.BomberSpawnRate:
            bomberSpawnIntervalIncreased += modifer.value;
            break;

          case SpawnerFloatAddonModifyType.WizardSpawnRate:
            wizardSpawnIntervalIncreased += modifer.value;
            break;
        }
      });
    }

    newKnightSpawnAttributes.spawnInterval = GetSpawnInterval(newKnightSpawnAttributes.spawnInterval, knightSpawnIntervalIncreased);
    newArcherSpawnAttributes.spawnInterval = GetSpawnInterval(newArcherSpawnAttributes.spawnInterval, archerSpawnIntervalIncreased);
    newBomberSpawnAttributes.spawnInterval = GetSpawnInterval(newBomberSpawnAttributes.spawnInterval, bomberSpawnIntervalIncreased);
    newWizardSpawnAttributes.spawnInterval = GetSpawnInterval(newWizardSpawnAttributes.spawnInterval, wizardSpawnIntervalIncreased);
  }

  public float GetSpawnInterval(float basedValue, float increasedValue)
  {
    float mul = increasedValue * spawnIntervalIncreaseFactor;
    float s = basedValue * (1 - (mul / (1 + mul)));

    return s;
  }
}
