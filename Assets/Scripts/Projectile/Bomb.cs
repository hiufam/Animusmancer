using System;
using System.Collections;
using UnityEngine;

public class Bomb : Projectile
{
  [Header("Bomb Attributes")]
  public float knockbackForce = 450f;

  [Header("Bomb SFX")]
  public AudioClip explosionAudio;

  [Header("Particles")]
  public DebrisParticles debrisParticles;
  public ParticleSystem explosionParticles;

  [Header("Objects")]
  public BombAttackRange attackRange;
  public SpriteRenderer spriteRenderer;
  public SpriteRenderer actualSpriteRenderer;
  public ProjectileComponent projectileComponent;
  public EntityRoleComponent entityRoleComponent;

  [Header("Bomb Reading")]
  public bool exploded = false;

  private Color transparent = new Color(255, 255, 255, 0);

  public void Initialize(EntityType entityType, Vector2 direction, float strength, float angle, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    this.exploded = false;
    this.direction = direction;
    this.speed = strength;
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;

    attackRange.Initialize(this);
    attackRange.DisableCollider();

    projectileComponent.Initialize(direction, strength, angle);
    entityRoleComponent.ChangeRole(entityType);
  }

  public float GetDownForce()
  {
    return projectileComponent.downForce;
  }

  public void EnableCollider()
  {
    cl.enabled = true;
  }

  public void DisableCollider()
  {
    cl.enabled = false;
  }

  public void ShowSprite()
  {
    spriteRenderer.color = Color.white;
    actualSpriteRenderer.color = Color.white;
  }

  public void HideSprite()
  {
    spriteRenderer.color = transparent;
    actualSpriteRenderer.color = transparent;
  }

  public void SpawnExplosionParticles()
  {
    Instantiate(explosionParticles, transform.position, Quaternion.identity);
  }

  public void SpawnDebrisParticles()
  {
    debrisParticles.SpawnDebrisParcticles(transform.position);
  }

  public override void Destruct()
  {
    if (exploded) return;

    exploded = true;
    attackRange.EnableCollider();

    HideSprite();
    SpawnExplosionParticles();
    SpawnDebrisParticles();

    StartCoroutine(Deplay(action: () => Destroy(gameObject)));

    SoundFXManager.Instance.PlaySoundFXClip(explosionAudio, transform, 0.4f, pitch: new(1f, 1.2f));
  }

  private IEnumerator Deplay(float delay = 0.1f, Action action = null)
  {
    yield return new WaitForSeconds(delay);
    action?.Invoke();
  }
}
