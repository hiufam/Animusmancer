using UnityEngine;
using UnityEngine.Pool;

public class MagicProjectilesPool : MonoBehaviour
{
  public ObjectPool<MagicProjectile> pool;
  public MagicProjectile magicProjectlePrefab;
  public int maxSize = 999;

  public static MagicProjectilesPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<MagicProjectile>(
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

  // Creates a new pooled MagicProjectile the first time (and whenever the pool needs more).
  private MagicProjectile CreateItem()
  {
    MagicProjectile pooledObject = Instantiate(magicProjectlePrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(MagicProjectile pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(MagicProjectile pooledObject)
  {
    pooledObject.gameObject.SetActive(false);

  }
  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(MagicProjectile pooledObject)
  {
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(MagicProjectile pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
