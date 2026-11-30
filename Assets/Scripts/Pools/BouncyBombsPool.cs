using UnityEngine;
using UnityEngine.Pool;

public class BouncyBombsPool : MonoBehaviour
{
  public ObjectPool<Bomb> pool;
  public Bomb bombPrefab;
  public int maxSize = 999;

  public static BouncyBombsPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<Bomb>(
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

  // Creates a new pooled Bomb the first time (and whenever the pool needs more).
  private Bomb CreateItem()
  {
    Bomb pooledObject = Instantiate(bombPrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(Bomb pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(Bomb pooledObject)
  {
    pooledObject.gameObject.SetActive(false);

  }
  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(Bomb pooledObject)
  {
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(Bomb pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
