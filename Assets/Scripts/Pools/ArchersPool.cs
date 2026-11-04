using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ArchersPool : MonoBehaviour
{
  public ObjectPool<Archer> pool;
  public Archer archerPrefab;
  public List<Archer> instances = new();
  public int maxSize = 999;

  public static ArchersPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<Archer>(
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

  // Creates a new pooled Archer the first time (and whenever the pool needs more).
  private Archer CreateItem()
  {
    Archer pooledObject = Instantiate(archerPrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    instances.Add(pooledObject);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(Archer pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(Archer pooledObject)
  {
    pooledObject.gameObject.SetActive(false);
  }

  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(Archer pooledObject)
  {
    instances.Remove(pooledObject);
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(Archer pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
