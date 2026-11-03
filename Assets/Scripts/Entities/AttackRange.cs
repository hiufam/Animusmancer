using System;
using UnityEngine;

public class AttackRange : MonoBehaviour
{
  [HideInInspector] public CircleCollider2D cl;

  public Action<GameObject> OnObjectEnterRange;
  public Action<GameObject> OnObjectLeaveRange;

  [Header("Reading")]
  public GameObject target;

  private LayerMask enemyLayer;
  private LayerMask friendlyLayer;

  private void Awake()
  {
    cl = GetComponent<CircleCollider2D>();

    enemyLayer = LayerMask.GetMask("Enemy");
    friendlyLayer = LayerMask.GetMask("Friendly");
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (target == null)
    {
      target = collision.gameObject;
      OnObjectEnterRange?.Invoke(target);
    }
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (target != null && collision.gameObject == target)
    {
      target = null;
      OnObjectLeaveRange?.Invoke(target);
    }
  }
  public void ChangeRole(EntityType entityType)
  {
    switch (entityType)
    {
      case EntityType.Enemy:
        ChangeCharateristics(friendlyLayer);
        break;

      case EntityType.Friendly:
        ChangeCharateristics(enemyLayer);
        break;
    }

    target = null;
    OnObjectLeaveRange?.Invoke(target);
  }

  private void ChangeCharateristics(LayerMask layer)
  {
    cl.includeLayers = layer;
    cl.excludeLayers = ~layer;
  }
}
