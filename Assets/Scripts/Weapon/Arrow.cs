using UnityEngine;

public class Arrow : MonoBehaviour
{
  [Header("Objects")]
  public ProjectileComponent projectileComponent;

  public void Initialize(Vector2 direction, float strength, float angle)
  {
    projectileComponent.Initialize(direction, strength, angle);
  }

  public float GetDownForce()
  {
    return projectileComponent.downForce;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    Destroy(gameObject);
  }
}
