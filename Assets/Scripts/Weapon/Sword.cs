using UnityEngine;

public class Sword : Weapon
{
  private Collider2D cl;

  private void Awake()
  {
    cl = GetComponent<Collider2D>();
  }

  private void Start()
  {
    cl.enabled = false;
  }

  public override void Use(Vector2? dir = null)
  {
    base.Use(dir);
    cl.enabled = true;
  }

  public override void EndUse()
  {
    base.EndUse();
    cl.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-naturalDamage);
    }

    if (collision.TryGetComponent(out Rigidbody2D rb))
    {
      Vector2 dir = (collision.transform.position - transform.position).normalized;
      rb.AddForce(dir * knockbackForce);
    }
  }
}
