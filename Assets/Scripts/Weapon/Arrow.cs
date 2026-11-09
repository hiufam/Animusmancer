using System;
using System.Collections;
using UnityEngine;

public class Arrow : MonoBehaviour, IDestructable
{
  [Header("Attributes")]
  public float damage = 1f;
  public float increasedDamage = 0f;

  [Header("Objects")]
  public SpriteRenderer spriteRenderer;
  public ProjectileComponent projectileComponent;
  public EntityRoleComponent entityRoleComponent;

  private Collider2D cl;

  private void Awake()
  {
    cl = GetComponent<Collider2D>();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage - increasedDamage);
      Destroy(gameObject);
    }
  }

  public void Initialize(EntityType entityType, Vector2 direction, float strength, float angle)
  {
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

  public void Fade()
  {
    StartCoroutine(Decay(
      OnDecayStep: SetAlpha,
      OnEnd: Destruct
    ));
  }

  public void Destruct()
  {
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
