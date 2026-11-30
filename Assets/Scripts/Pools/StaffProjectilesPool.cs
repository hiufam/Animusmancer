using UnityEngine;
using UnityEngine.Pool;

public class StaffProjectilesPool : MonoBehaviour
{
  public ObjectPool<StaffProjectile> pool;
  public StaffProjectile staffProjectlePrefab;
  public int maxSize = 999;

  public static StaffProjectilesPool Instance { get; private set; }

  void Awake()
  {
    Instance = this;

    // Create a pool with the four core callbacks.
    pool = new ObjectPool<StaffProjectile>(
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

  // Creates a new pooled StaffProjectile the first time (and whenever the pool needs more).
  private StaffProjectile CreateItem()
  {
    StaffProjectile pooledObject = Instantiate(staffProjectlePrefab, Vector2.zero, Quaternion.identity);
    pooledObject.gameObject.SetActive(false);
    return pooledObject;
  }

  // Called when an item is taken from the pool.
  private void OnGet(StaffProjectile pooledObject)
  {
    pooledObject.gameObject.SetActive(true);
  }

  // Called when an item is returned to the pool.
  private void OnRelease(StaffProjectile pooledObject)
  {
    pooledObject.gameObject.SetActive(false);

  }
  // Called when the pool decides to destroy an item (e.g., above max size).
  private void OnDestroyItem(StaffProjectile pooledObject)
  {
    Destroy(pooledObject);
  }

  private System.Collections.IEnumerator ReturnAfter(StaffProjectile pooledObject, float seconds)
  {
    yield return new WaitForSeconds(seconds);
    // Give it back to the pool.
    pool.Release(pooledObject);
  }
}
