using System;
using System.Collections;
using UnityEngine;

public class Bomb : MonoBehaviour, IDestructable
{
  [Header("Attributes")]
  public float damage = 1f;
  public float increasedDamage = 0f;
  public float knockbackForce = 450f;

  [Header("Particles")]
  public DebrisParticles debrisParticles;
  public ParticleSystem explosionParticles;

  [Header("Objects")]
  public BombAttackRange attackRange;
  public SpriteRenderer spriteRenderer;
  public ProjectileComponent projectileComponent;
  public EntityRoleComponent entityRoleComponent;

  private Collider2D cl;

  private void Awake()
  {
    cl = GetComponent<Collider2D>();
  }

  public void Initialize(EntityType entityType, Vector2 direction, float strength, float angle)
  {
    attackRange.Initialize(this);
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
    attackRange.EnableCollider();
  }

  public void DisableCollider()
  {
    cl.enabled = false;
    attackRange.DisableCollider();
  }

  public void Fade()
  {
    StartCoroutine(Decay(
      OnDecayStep: SetAlpha,
      OnEnd: Destruct
    ));
  }

  public void SpawnExplosionParticles()
  {
    Instantiate(explosionParticles, transform.position, Quaternion.identity);
  }

  public void SpawnDebrisParticles()
  {
    debrisParticles.SpawnDebrisParcticles(transform.position);
  }

  public void Destruct()
  {
    SpawnExplosionParticles();
    SpawnDebrisParticles();
    Destroy(gameObject);
  }

  private void SetAlpha(float alpha)
  {
    Color color = spriteRenderer.color;
    color.a = alpha;
    spriteRenderer.color = color;
  }

  private IEnumerator Decay(float decayTime = 2f, Action<float> OnDecayStep = null, Action OnEnd = null)
  {
    float elapsedTime = 0f;

    while (elapsedTime < decayTime)
    {
      elapsedTime = Mathf.Min(elapsedTime + Time.deltaTime, decayTime);

      OnDecayStep?.Invoke((decayTime - elapsedTime) / decayTime);
      yield return null;
    }

    OnEnd?.Invoke();
  }
}
