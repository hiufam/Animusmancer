using UnityEngine;

public class SlimeBall : MonoBehaviour, IDestructable
{
  [Header("Attributes")]
  public float lifeTime = 3f;

  [Header("Objects")]
  public StatusEffect[] debuffs;
  public ProjectileComponent projectileComponent;
  public SlimePuddle slimePuddle;
  public SpriteRenderer[] spriteRenderers;

  private void Start()
  {
    RemovePuddle();

    slimePuddle.OnEnd += Destruct;
    slimePuddle.OnEntityEnter += InflictDebuff;
  }

  public void Initialize(Vector2 direction, float strength, float angle)
  {
    projectileComponent.Initialize(direction, strength, angle);

    for (int i = 0; i < spriteRenderers.Length; i++)
    {
      spriteRenderers[i].enabled = true;
    }
  }

  public void Destruct()
  {
    // Destroy(gameObject);
    SlimeBallsPool.Instance.pool.Release(this);
  }

  public float GetDownForce()
  {
    return projectileComponent.downForce;
  }

  public void FadePuddle()
  {
    slimePuddle.Fade(lifeTime);
  }

  public void CreatePuddle()
  {
    for (int i = 0; i < spriteRenderers.Length; i++)
    {
      spriteRenderers[i].enabled = false;
    }
    transform.rotation = Quaternion.identity;
    slimePuddle.gameObject.SetActive(true);
  }

  public void RemovePuddle()
  {
    for (int i = 0; i < spriteRenderers.Length; i++)
    {
      spriteRenderers[i].enabled = true;
    }
    slimePuddle.gameObject.SetActive(false);
  }

  public void InflictDebuff(Entity entity)
  {
    for (int i = 0; i < debuffs.Length; i++)
    {
      StatusEffect debuff = debuffs[i];
      entity.ApplyStatusEffect(debuff);
    }
  }
}
