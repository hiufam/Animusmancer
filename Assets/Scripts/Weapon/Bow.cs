using UnityEngine;

public class Bow : Weapon
{
  [Header("Attributes")]
  public float strength = 10f;
  public float angle = Mathf.PI / 4;

  [Header("Item")]
  public Arrow arrowPrefab;

  [Header("Reading")]
  public float aimDistance = 0f;
  
  public override WeaponType WType => WeaponType.Bow;

  public override void Use(Vector2? dir = null)
  {
    base.Use(dir);

    if (dir != null)
    {
      InitializeArrow(dir.Value, strength, angle);
    }
  }

  public void Prepare(float aimDistance)
  {
    this.aimDistance = aimDistance;

    // Prepare force
    strength = Mathf.Sqrt(aimDistance * arrowPrefab.GetDownForce() / Mathf.Sin(2 * angle));
  }

  private void InitializeArrow(Vector2 direction, float strength, float angle)
  {
    Arrow arrow = Instantiate(arrowPrefab, transform.position, Quaternion.identity);
    arrow.Initialize(direction, strength, angle);
  }
}
