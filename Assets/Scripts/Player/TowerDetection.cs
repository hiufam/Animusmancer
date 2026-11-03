using System.Collections.Generic;
using UnityEngine;

public class TowerDetection : MonoBehaviour
{
  private CircleCollider2D cl;

  [Header("Reading")]
  public List<Entity> entities = new();

  private void Awake()
  {
    cl = GetComponent<CircleCollider2D>();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Entity entity) && !entities.Contains(entity))
    {
      entities.Add(entity);
    }
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Entity entity) && entities.Contains(entity))
    {
      entities.Remove(entity);
    }
  }
}
