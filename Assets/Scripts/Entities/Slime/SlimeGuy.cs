using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public struct SlimeBallProjectileStruct
{
  public float distance;
  public float angle;
  public float strength;
  public Vector2 direction;
}

public class SlimeGuy : MonoBehaviour
{
  private static readonly int MoveHash = Animator.StringToHash("Move");
  private static readonly int IdleHash = Animator.StringToHash("Idle");

  [Header("Attributes")]
  public float moveSpeed = 10f;
  public float stopTolerance = 0.1f;
  public float originRadius = 1f;
  public float searchInterval = 1f;
  public float attackInterval = 1f;
  public float2 idleInterval = new(1f, 2f);
  public float2 attackIntervalRange = new(0.9f, 1.1f); 
  public float2 strengthDeviation = new(-0.5f, 0.5f);

  [Header("Objects")]
  public SlimeBall slimeBallPrefab;
  public Transform origin;
  public Animator animator;
  public SpriteRenderer spriteRenderer;

  [Header("Reading")]
  public Vector2 movePosition;
  public Vector2 moveDirection;
  public bool isMoving = false;

  private Entity targettedEntity = null;
  private TowerDetection towerDetection;
  private Coroutine attackRoutine;
  private Coroutine searchRoutine;
  private Coroutine idleRoutine;


  private void Awake()
  {
    attackInterval = UnityEngine.Random.Range(attackIntervalRange.x, attackIntervalRange.y);
  }

  private void Start()
  {
    towerDetection = GameManager.Instance.tower.towerDetection;

    StartSeachRoutine();
    StartIdle();
  }

  private void Update()
  {
    if (!isMoving) return;
    Move();
  }

  private void StartIdle()
  {
    if (idleRoutine != null)
    {
      StopCoroutine(idleRoutine);
    }

    idleRoutine = StartCoroutine(Idle());
  }

  private void Move()
  {
    if (Vector2.Distance(movePosition, transform.position) < stopTolerance)
    {
      StartIdle();
    }

    transform.position = moveDirection * Time.deltaTime + (Vector2)transform.position;
  }

  private IEnumerator Idle()
  {
    isMoving = false;

    animator.ResetTrigger(MoveHash);
    animator.Play(IdleHash);

    float idleTime = UnityEngine.Random.Range(idleInterval.x, idleInterval.y);
    yield return new WaitForSeconds(idleTime);

    movePosition = FindMovePosition();
    moveDirection = (movePosition - (Vector2)transform.position).normalized;
    isMoving = true;

    FlipSprite();

    animator.SetTrigger(MoveHash);
  }

  private Vector2 FindMovePosition()
  {
    float x = UnityEngine.Random.Range(-originRadius, originRadius);
    float y = UnityEngine.Random.Range(-originRadius, originRadius);
  
    return new Vector2(x, y) + (Vector2)origin.position;
  }

  private void FlipSprite()
  {
    if (moveDirection.x > 0)
    {
      spriteRenderer.flipX = true;
      spriteRenderer.transform.localPosition = new Vector2(-0.25f, 0f);
    }

    if (moveDirection.x < 0)
    {
      spriteRenderer.flipX = false;
      spriteRenderer.transform.localPosition = Vector2.zero;
    }
  }


  public void Shoot(Vector2 position)
  {
    if (targettedEntity == null) return;

    // Vector2 aimDirection = (position - (Vector2)transform.position).normalized;

    // SlimeBall slimeBall = Instantiate(slimeBallPrefab, transform.position, Quaternion.identity);
    SlimeBall slimeBall = SlimeBallsPool.Instance.pool.Get();
    slimeBall.transform.position = transform.position;

    SlimeBallProjectileStruct projectileStruct = Prepare(targettedEntity);

    float addedStrength = UnityEngine.Random.Range(strengthDeviation.x, strengthDeviation.y);
  
    slimeBall.Initialize(projectileStruct.direction, projectileStruct.strength + addedStrength, projectileStruct.angle);
  }

  public Entity FindFarthestEntity(List<Entity> entities, int searchCount = 2)
  {
    if (!GameManager.Instance.isGameStarted) return null;

    float dis = 0;
    int searchTimes = searchCount;
    Entity nearestEnitity = null;

    int randomBeginIndex = UnityEngine.Random.Range(0, entities.Count);

    for (int i = 0; i < entities.Count; i++)
    {
      Entity e = entities[(randomBeginIndex + i) % entities.Count];

      float eDis = Vector2.Distance(transform.position, e.transform.position);
      
      if (searchTimes <= 0) break;
      
      if (eDis > dis)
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
        Entity entity = FindFarthestEntity(towerDetection.GetEnemies());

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


  private SlimeBallProjectileStruct Prepare(Entity entity, float predictedTime = 1f)
  {
    Vector2 predictedBodyVelocity = entity.moveVector;
    Vector2 predictedPosition = (Vector2)entity.transform.position + predictedBodyVelocity * predictedTime;
    
    
    float distance = Vector2.Distance(predictedPosition, transform.position);
    // Derived from range and time function 
    // Hope this shit is correct
    float predictedAngle = Mathf.Atan(0.5f * Mathf.Pow(predictedTime, 2) * slimeBallPrefab.GetDownForce() / distance);
    
    float aimDistance = distance;
    float aimAngle = predictedAngle;
    float aimStrength = predictedTime * slimeBallPrefab.GetDownForce() / (2 * Mathf.Sin(predictedAngle));
    Vector2 aimDirection = (predictedPosition - (Vector2)transform.position).normalized;

    // Return aim angle
    return new SlimeBallProjectileStruct
    {
      angle = aimAngle,
      direction = aimDirection,
      distance = aimDistance,
      strength = aimStrength,
    };
  }
}
