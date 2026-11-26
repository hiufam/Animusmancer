using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

public class Eye : MonoBehaviour
{
  [Header("Attributes")]
  public float searchInterval = 1f;
  public float attackInterval = 1f;
  public float2 attackIntervalRange = new(0.9f, 1.1f); 

  [Header("Object")]
  public MagicProjectile magicProjectilePrefab;

  private RotationConstraint rotationConstraint;
  private Entity targettedEntity = null;
  private TowerDetection towerDetection;
  private Coroutine attackRoutine;
  private Coroutine searchRoutine;

  private void Awake()
  {
    rotationConstraint = GetComponent<RotationConstraint>();

    attackInterval = UnityEngine.Random.Range(attackIntervalRange.x, attackIntervalRange.y);
  }

  private void Start()
  {
    towerDetection = GameManager.Instance.tower.towerDetection;

    StartSeachRoutine();
  }

  public void SetRotationConstraint(Transform transform)
  {
    ConstraintSource constraintSource = new()
    {
      sourceTransform = transform,
      weight = 1,
    };

    rotationConstraint.AddSource(constraintSource);
  }

  public void Shoot(Vector2 position)
  {
    Vector2 aimDirection = (position - (Vector2)transform.position).normalized;

    MagicProjectile magicProjectile = Instantiate(magicProjectilePrefab, transform.position, Quaternion.identity);
    magicProjectile.Initialize(aimDirection);
  }

  public Entity FindNearestEntity(List<Entity> entities, int searchCount = 5)
  {
    if (!GameManager.Instance.isGameStarted) return null;

    float dis = float.PositiveInfinity;
    int searchTimes = searchCount;
    Entity nearestEnitity = null;

    int randomBeginIndex = UnityEngine.Random.Range(0, entities.Count);

    for (int i = 0; i < entities.Count; i++)
    {
      Entity e = entities[(randomBeginIndex + i) % entities.Count];

      float eDis = Vector2.Distance(transform.position, e.transform.position);
      
      if (searchTimes <= 0) break;
      
      if (eDis < dis)
      {
        nearestEnitity = e;
        dis = eDis;
        searchTimes -= 1;
      }
    }

    return nearestEnitity;
  }

  private void StartAttackRoutine()
  {
    if (targettedEntity != null && attackRoutine == null)
    {
      attackRoutine = StartCoroutine(Attack());
    }
  }

  private void StopAttackRoutine()
  {
    if (attackRoutine != null)
    {
      StopCoroutine(attackRoutine);
      attackRoutine = null;
    }
  }

  private void StartSeachRoutine()
  {
    searchRoutine ??= StartCoroutine(Search());
  }

  private IEnumerator Attack()
  {
    float elapsedTime = 0f;

    while (elapsedTime < searchInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= searchInterval)
      {
        if (targettedEntity != null)
        {
          Shoot(targettedEntity.transform.position);
        }

        elapsedTime = 0f;
      }

      yield return null;
    }
  }

  private IEnumerator Search()
  {
    float elapsedTime = 0f;

    while (elapsedTime < searchInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= searchInterval)
      {
        Entity entity = FindNearestEntity(towerDetection.GetEnemies());

        if (entity != null)
        {
          targettedEntity = entity;
          StartAttackRoutine();
        }
        else
        {
          targettedEntity = null;
          StopAttackRoutine();
        }

        elapsedTime = 0f;
      }

      yield return null;
    }
  }
}
