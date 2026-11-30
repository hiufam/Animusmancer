using UnityEngine;

public class MagicProjectile : Projectile
{
  [Header("Magic Attributes")]
  public float initalSpeed = 10f;
  public float penetration = 1f;
  public float increasedPenetration = 0f;

  [Header("Magic Particles")]
  public ParticleSystem magicTrailParticles;
  public ParticleSystem magicImpactParticles;

  [Header("Magic SFX")]
  public AudioClip magicHitSound;

  private HealthComponent healthComponent;
  private ParticleSystem magicTrailParticlesInstance;

  protected override void Awake()
  {
    base.Awake();

    healthComponent = GetComponent<HealthComponent>();
  }

  private void FixedUpdate()
  {
    Move(direction);
  }

  public override void Destruct()
  {
    healthComponent.AffectHealth(-1);

    if (healthComponent.health <= 0)
    {
      MagicProjectilesPool.Instance.pool.Release(this);
    }
  }

  public override void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out Border _))
    {
      MagicProjectilesPool.Instance.pool.Release(this);
      return;
    }

    base.Hit(gameObject);

    InstantiateMagicImpactParticles();

    SoundFXManager.Instance.PlaySoundFXClip(magicHitSound, transform, 0.5f, pitch: new(1f, 1.2f));
  }

  public void Initialize(Vector2 direction, float increasedDamage = 0, float increasedSanityDamage = 0, float increasedPenetration = 0f)
  {
    this.direction = direction;
    this.speed = initalSpeed;
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;
    this.increasedPenetration = increasedPenetration;

    healthComponent.SetMaxHealth(penetration + increasedPenetration);

    Rotate(direction);
    InstantiateMagicTrailParticles();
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
  }

  private void InstantiateMagicImpactParticles()
  {
    Instantiate(magicImpactParticles, transform.position, Quaternion.identity);
  }
}
