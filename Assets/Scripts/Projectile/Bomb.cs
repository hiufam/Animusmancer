using System;
using System.Collections;
using EZCameraShake;
using UnityEngine;

public class Bomb : Projectile
{
  [Header("Bomb Attributes")]
  public bool bounce = false;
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
  private Color semiTransparent = new Color(0, 0, 0, 100f / 255f);

  public void Initialize(EntityType entityType, Vector2 direction, float strength, float angle, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    this.exploded = false;
    this.direction = direction;
    this.speed = strength;
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;
    
    ShowSprite();
    DisableCollider();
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
    actualSpriteRenderer.color = semiTransparent;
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

  public void Explode()
  {
    exploded = true;
    attackRange.EnableCollider();
    EnableCollider();
    SpawnExplosionParticles();
    SpawnDebrisParticles();
    Shake();
  
    SoundFXManager.Instance.PlaySoundFXClip(explosionAudio, transform, 0.4f, pitch: new(1f, 1.2f));

    if (bounce)
    {
      StartCoroutine(Deplay(action: Restore));
    }
  }

  public void Restore()
  {
    exploded = false;
    attackRange.DisableCollider();
    DisableCollider();
  }

  public override void Destruct()
  {
    if (exploded) return;

    HideSprite();
    StartCoroutine(Deplay(action: () =>
    {
      if (bounce)
      {
        BouncyBombsPool.Instance.pool.Release(this);
      }
      else
      {
        BombsPool.Instance.pool.Release(this);
      }
    }));
  }

  private IEnumerator Deplay(float delay = 0.1f, Action action = null)
  {
    yield return new WaitForSeconds(delay);
    action?.Invoke();
  }

  private void Shake()
  {
    if (!SettingManager.Instance.cameraShake) return;

    EZCameraShake.CameraShaker cameraShakerInstance = CameraShaker.Instance;
    cameraShakerInstance.ShakeOnce(1f, 1f, 0.1f, 0.1f);
  }
}
