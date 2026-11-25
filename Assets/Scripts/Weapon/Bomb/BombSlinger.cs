using UnityEngine;

public class BombSlinger : Weapon
{
  [Header("Attributes")]
  public bool isLeaderWeapon = false;
  public float strength = 10f;
  public float angle = Mathf.PI / 4;

  [Header("Item")]
  public Bomb bombPrefab;
  public Bomb bouncyBombPrefab;

  [Header("Reading")]
  public float aimDistance = 0f;
  
  private EntityRoleComponent entityRoleComponent;

  public override WeaponType WType => WeaponType.BombSlinger;

  private void Awake()
  {
    entityRoleComponent = GetComponent<EntityRoleComponent>();
  }

  public override void Use(Vector2? dir = null, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    base.Use(dir, increasedDamage, increasedSanityDamage);

    if (dir != null)
    {
      InitializeBomb(entityRoleComponent.type, dir.Value, strength, angle, increasedDamage, increasedSanityDamage);
    }

    EndUse();
  }

  public override void EndUse()
  {
    base.EndUse();
  }

  public Vector2? Prepare(Vector2 initAttackPosition, float predictedTime = 1f, Entity entity = null)
  {
    if (entity != null)
    {
      Vector2 predictedBodyVelocity = entity.moveVector;
      Vector2 predictedPosition = (Vector2)entity.transform.position + predictedBodyVelocity * predictedTime;
      
      
      float distance = Vector2.Distance(predictedPosition, transform.position);
      // Derived from range and time function 
      // Hope this shit is correct
      float predictedAngle = Mathf.Atan(0.5f * Mathf.Pow(predictedTime, 2) * bombPrefab.GetDownForce() / distance);
      
      aimDistance = distance;
      angle = predictedAngle;

      strength = predictedTime * bombPrefab.GetDownForce() / (2 * Mathf.Sin(predictedAngle));

      // Return aim angle
      return (predictedPosition - (Vector2)transform.position).normalized;
    }
    else
    {
      float distance = Vector2.Distance(initAttackPosition, transform.position);

      aimDistance = distance;

      strength = Mathf.Sqrt(aimDistance * bombPrefab.GetDownForce() / Mathf.Sin(2 * angle));
      
      return null;
    }
  }

  private void InitializeBomb(EntityType entityType, Vector2 direction, float strength, float angle, float increasedDamage = 0, float increasedSanityDamage = 0)
  { 
    Bomb bomb;
    if (isLeaderWeapon)
    {
      bomb = Instantiate(bouncyBombPrefab, transform.position, Quaternion.identity);    
    } 
    else
    {
      bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity); 
    }
   
    bomb.Initialize(entityType, direction, strength, angle, increasedDamage, increasedSanityDamage);
  }
}
