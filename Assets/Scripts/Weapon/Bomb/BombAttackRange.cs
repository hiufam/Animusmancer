using UnityEngine;

public class BombAttackRange : MonoBehaviour
{
  private Bomb bomb;
  private CircleCollider2D cl;

  private void Awake()
  {
    cl = GetComponent<CircleCollider2D>();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!gameObject.activeSelf) return;

    Vector2 dir = (collision.transform.position - transform.position).normalized;

    if (collision.TryGetComponent(out Entity entity))
    {
      if (dir == Vector2.zero)
      {
        float x = UnityEngine.Random.Range(-1f, 1f);
        float y = UnityEngine.Random.Range(-1f, 1f);

        entity.RecieveRagdollValues(new Vector2(x, y).normalized);
      }
      else
      {
        entity.RecieveRagdollValues(dir);
      }
    }

    if (collision.TryGetComponent(out HealthComponent healthComponent))
    {
      float value = bomb.naturalDamage + bomb.increasedDamage;

      if (value <= 0) return;

      healthComponent.AffectHealth(-value);
      HitPopup.InstantiateHitPopup(collision.transform, HitPopup.naturalDamageColor, value);
    }

    if (collision.TryGetComponent(out Rigidbody2D rb))
    {
      if (dir == Vector2.zero)
      {
        float x = UnityEngine.Random.Range(-1f, 1f);
        float y = UnityEngine.Random.Range(-1f, 1f);
      
        dir = new Vector2(x, y).normalized;
      }
      rb.AddForce(dir * bomb.knockbackForce);
    }
  }

  public void Initialize(Bomb bomb)
  {
    this.bomb = bomb;
  }

  public void EnableCollider()
  {
    cl.enabled = true;
  }

  public void DisableCollider()
  {
    cl.enabled = false;    
  }
}
