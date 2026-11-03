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

  [Header("Objects")]
  public Collider2D attackCollider;

  [Header("Reading")]
  public EntityType type;

  private LayerMask enemyLayer;
  private LayerMask friendlyLayer;
  private LayerMask enemyColliderLayer;
  private LayerMask friendlyColliderLayer;

  private SpriteRenderer spriteRenderer;

  public Action<EntityType> OnRoleChanged;

  public void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();

    enemyLayer = LayerMask.NameToLayer("Enemy");
    enemyColliderLayer = LayerMask.GetMask("Enemy");

    friendlyLayer = LayerMask.NameToLayer("Friendly");
    friendlyColliderLayer = LayerMask.GetMask("Friendly");
  }

  public void ChangeRole(EntityType entityType, bool changeObjectLayer = true)
  {
    switch (entityType)
    {
      case EntityType.Enemy:
        type = EntityType.Enemy;
        ChangeCharateristics(enemyLayer, enemySprite, friendlyColliderLayer, changeObjectLayer);
        break;

      case EntityType.Friendly:
        type = EntityType.Friendly;
        ChangeCharateristics(friendlyLayer, friendlySprite, enemyColliderLayer, changeObjectLayer);
        break;
    }

    OnRoleChanged?.Invoke(entityType);
  }

  private void ChangeCharateristics(LayerMask layer, Sprite sprite, LayerMask oppositeLayer, bool changeObjectLayer)
  {
    if (changeObjectLayer)
    {
      gameObject.layer = layer;
    }

    spriteRenderer.sprite = sprite;

    if (attackCollider != null)
    {
      attackCollider.includeLayers = oppositeLayer;
      attackCollider.excludeLayers = ~oppositeLayer;
    }
  }
}
