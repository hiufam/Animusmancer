using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
  [Header("Attributes")]
  public float spawnInterval = 1f;

  [Header("Objects")]
  public RectTransform spawnRect;

  private void Start()
  {
    StartSpawner();
  }

  private void StartSpawner()
  {
    StartCoroutine(Spawn());
  }

  private IEnumerator Spawn()
  {
    float elapsedTime = 0f;
    while (elapsedTime < spawnInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= spawnInterval)
      {
        Knight knight = KnightsPool.Instance.pool.Get();
        knight.Initialize(PickSpawnPosition());

        Archer archer = ArchersPool.Instance.pool.Get();
        archer.Initialize(PickSpawnPosition());

        elapsedTime = 0f;
      }

      yield return null;
    }
  }
  
  private Vector2 PickSpawnPosition()
  {
    bool onVerticalPos = Random.value > 0.5 ? true : false;
    
    if (onVerticalPos)
    {
      float x = Random.Range(-spawnRect.rect.width / 2, spawnRect.rect.width / 2);
      return new Vector2(x, -spawnRect.rect.height / 2);
    }
    else
    {
      bool onLeft = Random.value > 0.5 ? true : false;

      float y = Random.Range(-spawnRect.rect.height / 2, spawnRect.rect.height / 2);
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

}
