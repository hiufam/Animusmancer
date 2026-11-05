using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackRange : MonoBehaviour
{
  [HideInInspector] public CircleCollider2D cl;

  [Header("Reading")]
  public List<GameObject> targets;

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
    GameObject target = collision.gameObject;
    if (!targets.Contains(target))
    {
      targets.Add(target);  
    }
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    GameObject target = collision.gameObject;
    if (targets.Contains(target))
    {
      targets.Remove(target);  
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

    targets = new();
  }

  private void ChangeCharateristics(LayerMask layer)
  {
    cl.includeLayers = layer;
    cl.excludeLayers = ~layer;
  }
}
