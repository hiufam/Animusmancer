using System;
using System.Collections;
using UnityEngine;

public abstract class Projectile : MonoBehaviour, IDestructable
{
  [Header("Projectile Attributes")]
  public bool dealImpactDamage = true;
  public float lifeSpan = 2f;
  public float sanityDamage = 0f;
  public float naturalDamage = 0f;
  public float increasedDamage = 0f;
  public float increasedSanityDamage = 0f;

  [Header("Projectile Reading")]
  public float speed = 0f;
  public Vector2 direction = Vector2.zero;

  protected Collider2D cl;
  private LayerMask friendlyMask;
  private LayerMask enemyMask;

  public Action<GameObject> OnImpact;
  public Action<GameObject> OnReduceSanityToZero;

  protected virtual void Awake()
  {
    cl = GetComponent<Collider2D>();
  
    friendlyMask = LayerMask.GetMask("Friendly");
    enemyMask = LayerMask.GetMask("Enemy");
  }

  protected virtual void Start()
  {
    // SetRole();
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

  public virtual void Hit(GameObject gameObject)
  {
    Destruct();
  }

  public virtual void Destruct()
  {
    Destroy(gameObject);
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!gameObject.activeSelf) return;
    GameObject go = collision.gameObject;

    if (dealImpactDamage)
    {
      OnImpact?.Invoke(go);

      DealSanityDamage(go);
      DealDamage(go);      
    }

    Hit(go);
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
      float value = sanityDamage + increasedSanityDamage;

      if (value <= 0) return;

      sanityComponent.AffectSanity(-value, NoSanity: () =>
      {
         OnReduceSanityToZero?.Invoke(gameObject);
      });

      HitPopup.InstantiateHitPopup(gameObject.transform, HitPopup.sanityDamageColor, value);
    }
  }

  private void DealDamage(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out HealthComponent healthComponent))
    {
      float value = naturalDamage + increasedDamage;

      if (value <= 0) return;

      healthComponent.AffectHealth(-value);
      HitPopup.InstantiateHitPopup(gameObject.transform, HitPopup.naturalDamageColor, value);
    }
  }
}
