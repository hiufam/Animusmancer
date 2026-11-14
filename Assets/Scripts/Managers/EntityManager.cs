using UnityEngine;

public class EntityManager : MonoBehaviour
{
  [Header("Attributes")]
  public float healOnFriendlyConversion = 0f;

  [Header("Items Effects")]
  public float increasedHealOnFriendlyConversion = 0f;

  [Header("Reading")]
  public Item[] currentItems;

  public static EntityManager Instance;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {  
    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
  }

  private void InitializeItems(Item[] items)
  {
    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];

      if (item.IType == ItemType.Misc)
      {
        MiscItem miscItem = (MiscItem)item;

        switch (miscItem.MItype)
        {
          case MiscItemType.FriendlyHealthGain:
            increasedHealOnFriendlyConversion += miscItem.value;
            break;
        }
      }
    }
  }

  private void RemoveItemsEffects()
  {
    increasedHealOnFriendlyConversion = 0;
  }

  private void ChangeAttributesOnPickItem()
  {
    Item[] items = ItemsManager.Instance.GetPickedItemsByTag(ItemType.Misc);

    if (items == null || currentItems.Length == items.Length) return;

    currentItems = items;

    RemoveItemsEffects();
    InitializeItems(items);
  }

  public void HealFriendlyEntity(Entity entity)
  {
    float healAmount = Mathf.Ceil(entity.healthComponent.maxHealth * (healOnFriendlyConversion + increasedHealOnFriendlyConversion));
    entity.healthComponent.AffectHealth(healAmount);
  }
}
