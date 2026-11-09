using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class BombersPool : MonoBehaviour
{
  public ObjectPool<Bomber> pool;
  public Bomber bomberPrefab;
  public List<Bomber> instances = new();
  public int maxSize = 999;

  public static BombersPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<Bomber>(
      createFunc: CreateItem,
      actionOnGet: OnGet,
      actionOnRelease: OnRelease,
      actionOnDestroy: OnDestroyItem,
      collectionCheck: true,   // helps catch double-release mistakes
      defaultCapacity: 10,
      maxSize: maxSize
    );
  }

  public void ReleaseAll()
  {
    if (instances.Count > maxSize)
    {
      pool.Clear();
      return;
    }

    foreach (var item in instances)
    {
      if (item.gameObject.activeSelf)
      {
        pool.Release(item);
      }
    }
  }

  // Creates a new pooled Bomber the first time (and whenever the pool needs more).
  private Bomber CreateItem()
  {
    Bomber pooledObject = Instantiate(bomberPrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    instances.Add(pooledObject);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(Bomber pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(Bomber pooledObject)
  {
    pooledObject.gameObject.SetActive(false);
  }

  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(Bomber pooledObject)
  {
    instances.Remove(pooledObject);
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(Bomber pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
