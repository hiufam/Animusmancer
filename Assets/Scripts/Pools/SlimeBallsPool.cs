using UnityEngine;
using UnityEngine.Pool;

public class SlimeBallsPool : MonoBehaviour
{
  public ObjectPool<SlimeBall> pool;
  public SlimeBall slimeBallPrefab;
  public int maxSize = 999;

  public static SlimeBallsPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<SlimeBall>(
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
    pool.Clear();
  }

  // Creates a new pooled SlimeBall the first time (and whenever the pool needs more).
  private SlimeBall CreateItem()
  {
    SlimeBall pooledObject = Instantiate(slimeBallPrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(SlimeBall pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(SlimeBall pooledObject)
  {
    pooledObject.gameObject.SetActive(false);

  }
  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(SlimeBall pooledObject)
  {
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(SlimeBall pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
