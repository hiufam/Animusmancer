using System.Collections;
using UnityEngine;

public abstract class Projectile : MonoBehaviour, IDestructable
{
  [Header("Attributes")]
  public float lifeSpan = 2f;
  public float sanityDamage = 0f;
  public float naturalDamage = 0f;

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
      cl.excludeLayers = ~enemyMask;
    }
    else
    {
      cl.includeLayers = friendlyMask;      
      cl.excludeLayers = ~friendlyMask;
    }
  }

  public void Destruct()
  {
    Destroy(gameObject);
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    GameObject go = collision.gameObject;

    DealSanityDamage(go);
    DealDamage(go);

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

  private void DealSanityDamage(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out SanityComponent sanityComponent))
    {
      sanityComponent.AffectSanity(-sanityDamage);
    }
  }

  private void DealDamage(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-naturalDamage);
    }
  }
}
