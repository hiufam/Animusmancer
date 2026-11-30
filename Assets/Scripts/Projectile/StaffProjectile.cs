using UnityEngine;

public class StaffProjectile : Projectile
{
  [Header("Staff Attributes")]
  public Color friendlyColor;
  public Color enemyColor;
  public float initalSpeed = 10f;

  [Header("Staff  Particles")]
  public ParticleSystem magicTrailParticles;
  public ParticleSystem magicImpactParticles;

  [Header("Magic SFX")]
  public AudioClip magicHitSound;

  [Header("Staff Objects")]
  public SpriteRenderer spriteRenderer;
  public EntityRoleComponent entityRoleComponent;

  private ParticleSystem magicTrailParticlesInstance;

  protected override void Start()
  {
    base.Start();

    OnImpact += Impact;
  }

  private void FixedUpdate()
  {
    Move(direction);
  }

  public void Initialize(EntityType entityType, Vector2 direction, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    this.direction = direction;
    this.speed = initalSpeed;
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;

    entityRoleComponent.ChangeRole(entityType);

    Rotate(direction);
    InstantiateMagicTrailParticles();
  }

  public override void Destruct()
  {
    StaffProjectilesPool.Instance.pool.Release(this);
  }

  private void Move(Vector2 direction)
  {
    transform.position = speed * Time.fixedDeltaTime * direction + (Vector2)transform.position; 
  }

  private void Rotate(Vector2 direction)
  {    
    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  public override void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out Border _))
    {
      Destroy(this.gameObject);
      return;
    }

    base.Hit(gameObject);

    InstantiateMagicImpactParticles();

    SoundFXManager.Instance.PlaySoundFXClip(magicHitSound, transform, 0.5f, pitch: new(0.9f, 1.1f));
  }

  private void Impact(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out Entity entity))
    {
      Vector2 dir = (gameObject.transform.position - transform.position).normalized;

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
  }

  private void InstantiateMagicTrailParticles()
  {
    if (magicTrailParticlesInstance != null)
    {
      magicTrailParticlesInstance.transform.SetParent(transform);
      magicTrailParticlesInstance.transform.localRotation = Quaternion.identity;

      return;      
    }

    magicTrailParticlesInstance = Instantiate(magicTrailParticles, transform.position, Quaternion.identity);

    magicTrailParticlesInstance.transform.SetParent(transform);
    magicTrailParticlesInstance.transform.localRotation = Quaternion.identity;
    var main = magicTrailParticlesInstance.main;
    
    if (entityRoleComponent.type == EntityType.Enemy)
    {
      main.startColor = enemyColor;
    }

    if (entityRoleComponent.type == EntityType.Friendly)
    {
      main.startColor = friendlyColor;
    }
  }

  private void InstantiateMagicImpactParticles()
  {
    ParticleSystem magicImpactParticle = Instantiate(magicImpactParticles, transform.position, Quaternion.identity);

    var main = magicImpactParticle.main;

    if (entityRoleComponent.type == EntityType.Enemy)
    {
      main.startColor = enemyColor;
    }

    if (entityRoleComponent.type == EntityType.Friendly)
    {
      main.startColor = friendlyColor;
    }
  }
}
