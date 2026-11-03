using System;
using UnityEngine;

public enum EntityType
{
  Enemy,
  Friendly,
}

public class EntityRoleComponent : MonoBehaviour
{
  [Header("Items")]
  public Sprite enemySprite;
  public Sprite friendlySprite;

  [Header("Reading")]
  public EntityType type;

  private LayerMask enemyLayer;
  private LayerMask friendlyLayer;
  
  private SpriteRenderer spriteRenderer;

  public Action<EntityType> OnRoleChanged;

  public void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();

    enemyLayer = LayerMask.NameToLayer("Enemy");
    friendlyLayer = LayerMask.NameToLayer("Friendly");
  }

  public void ChangeRole(EntityType entityType)
  {
    switch (entityType)
    {
      case EntityType.Enemy:
        type = EntityType.Enemy;
        ChangeCharateristics(enemyLayer, enemySprite);
        break;

      case EntityType.Friendly:
        type = EntityType.Friendly;
        ChangeCharateristics(friendlyLayer, friendlySprite);
        break;
    }

    OnRoleChanged?.Invoke(entityType);
  }

  private void ChangeCharateristics(LayerMask layer, Sprite sprite)
  {
    gameObject.layer = layer;
    spriteRenderer.sprite = sprite;
  }
}
