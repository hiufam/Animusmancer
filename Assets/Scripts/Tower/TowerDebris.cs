using UnityEngine;

[RequireComponent(typeof(ProjectileComponent))]
public class TowerDebris : MonoBehaviour
{
  private ProjectileComponent projectileComponent;

  private void Awake()
  {
    projectileComponent = GetComponent<ProjectileComponent>();
  }

  private void Start()
  {
    Deactivate();
  }

  private void Deactivate()
  {
    gameObject.SetActive(false);
  }

  private void Activate()
  {
    gameObject.SetActive(true);    
  }

  public void Intitialize(Vector2 direction, float force, float rad)
  {
    Activate();
    projectileComponent.Initialize(direction, force, rad);
  }

}
