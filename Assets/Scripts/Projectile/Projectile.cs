using System.Collections;
using UnityEngine;

public abstract class Projectile : MonoBehaviour, IDestructable
{
  [Header("Attributes")]
  public float lifeSpan = 2f;

  private Collider2D cl;

  private LayerMask friendlyMask;
  private LayerMask enemyMask;

  private void Awake()
  {
    cl = GetComponent<Collider2D>();
  
    friendlyMask = LayerMask.GetMask("Friendly");
    enemyMask = LayerMask.GetMask("Enemy");
  }

  private void Start()
  {
    SetRole();
    StartDecay();
  }

  public void SetRole(bool isFrendly = true)
  {
    if (isFrendly)
    {
      cl.includeLayers = enemyMask;
      cl.excludeLayers = friendlyMask;
    }
    else
    {
      cl.includeLayers = friendlyMask;      
      cl.excludeLayers = enemyMask;
    }
  }

  public void Destruct()
  {
    Destroy(gameObject);
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    Destruct();
  }

  private void StartDecay()
  {
    StartCoroutine(Decay());
  }

  private IEnumerator Decay()
  {
    yield return new WaitForSeconds(lifeSpan);
    Destruct();
  }
}
