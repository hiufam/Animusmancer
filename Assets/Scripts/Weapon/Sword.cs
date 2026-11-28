using System;
using UnityEngine;

public class Sword : Weapon, ISword
{
  public override WeaponType WType => WeaponType.Sword;

  [Header("Sword SFX")]
  public AudioClip slashAudio;

  private Collider2D cl;

  public event Func<Collider2D, bool> OnContact;

  private void Awake()
  {
    cl = GetComponent<Collider2D>();
  }

  private void Start()
  {
    cl.enabled = false;
  }

  public override void Use(Vector2? dir = null, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    base.Use(dir, increasedDamage, increasedSanityDamage);
    EnableCollider();

    SoundFXManager.Instance.PlaySoundFXClip(slashAudio, transform, 0.7f, pitch: new(1f, 1.2f));
  }

  public override void EndUse()
  {
    base.EndUse();
    DisableCollder();
  }

  public void EnableCollider()
  {
    cl.enabled = true;
  }

  public void DisableCollder()
  {
    cl.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if ((bool)OnContact?.Invoke(collision))
    {
      Vector2 dir = (collision.transform.position - owner.transform.position).normalized;

      if (collision.TryGetComponent(out Entity entity))
      {
        entity.RecieveRagdollValues(dir);
        entity.ReceiveBind(bindTime);
      }

      if (collision.TryGetComponent(out HealthComponent healthComponent))
      {
        float value = naturalDamage + increasedDamage;

        if (value > 0)
        {
          healthComponent.AffectHealth(-value);
          HitPopup.InstantiateHitPopup(collision.transform, HitPopup.naturalDamageColor, value); 
        }
      }

      if (collision.TryGetComponent(out Rigidbody2D rb))
      {
        rb.AddForce(dir * knockbackForce);
      }
    }
  }
}
