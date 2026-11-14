using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, IItemRecipient
{
  [Header("Items")]
  public Wand wand;

  [Header("Objects")]
  public GameObject hand;

  [Header("Reading")]
  public float increasedDamage = 0f;
  public float increasedSanityDamage = 0f;
  public float increasedPenetration = 0f;
  public float lifeSteal = 0f;

  private Vector2 lookPosition;

  private void Start()
  {
    StartEquipWeapon(wand);

    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
  }

  public void OnLook(InputValue inputValue)
  {
    Vector2 value = inputValue.Get<Vector2>();
    
    lookPosition = Camera.main.ScreenToWorldPoint(value);
  }

  public void OnAttack()
  {
    Attack();
  }

  public void InitializeItems(Item[] items)
  {
    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];

      if (item.IType == ItemType.Wand)
      {
        WandItem wandItem = (WandItem)item;

        switch (wandItem.PItype)
        {
          case WandItemType.SanityDamage:
            increasedSanityDamage += wandItem.value;
            break;

          case WandItemType.Penetration:
            increasedPenetration += wandItem.value;
            break;

          case WandItemType.LifeSteal:
            lifeSteal += wandItem.value;
            break;
        }
      }
    }
  }

  private void RemoveItemsEffects()
  {
    increasedSanityDamage = 0f;
    increasedPenetration = 0f;
    lifeSteal = 0f;
  }

  private void Attack()
  {
    if (wand == null || GameManager.Instance.isGamePaused) return;

    Vector2 attackDir = (lookPosition - (Vector2)transform.position).normalized;
    
    wand.Initialization(increasedPenetration, lifeSteal);
    wand.Use(attackDir, increasedDamage, increasedSanityDamage);
  }

  private void StartEquipWeapon(Weapon weapon)
  {
    weapon.SetOwner(gameObject, hand.transform);
  }

  private void ChangeAttributesOnPickItem()
  {
    Item[] items = ItemsManager.Instance.GetPickedItemsByTag(ItemType.Wand);

    if (items == null) return;

    RemoveItemsEffects();
    InitializeItems(items);
  }
}
