using System;
using System.Collections;
using UnityEngine;

public class Arrow : Projectile
{
  [Header("Objects")]
  public SpriteRenderer spriteRenderer;
  public ProjectileComponent projectileComponent;
  public EntityRoleComponent entityRoleComponent;

  protected override void Start()
  {
    base.Start();

    OnImpact += Impact;
  }

  public void Initialize(EntityType entityType, Vector2 direction, float strength, float angle, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    this.direction = direction;
    this.speed = strength;
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;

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

  public override void Destruct()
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

  private void Impact(GameObject gameObject)
  {
    Vector2 dir = (gameObject.transform.position - transform.position).normalized;
    if (gameObject.TryGetComponent(out Entity entity))
    {
      entity.RecieveRagdollValues(dir);
    }
  }
}
