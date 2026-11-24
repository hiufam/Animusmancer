using System.Collections.Generic;
using UnityEngine;

public class SlimeCircle : MonoBehaviour
{
  [Header("Attributes")]
  public int count = 0;
  public float originRadius = 1f;

  [Header("Objects")]
  public SlimeGuy slimeGuyPrefab;
  public Transform origin;

  [Header("Reading")]
  public SlimeGuy[] slimeGuys;
  public Item[] currentItems = new Item[0];

  private void Start()
  {
    GetSlimeGuys();

    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
  }

  private void GetSlimeGuys()
  {
    if (slimeGuys != null)
    {
      for (int i = 0; i < slimeGuys.Length; i++)
      {
        Destroy(slimeGuys[i].gameObject);
      }
    }

    slimeGuys = new SlimeGuy[count];
    for (int i = 0; i < count; i++)
    {
      SlimeGuy slimeGuy = Instantiate(slimeGuyPrefab, GetSpawnPositon(), Quaternion.identity);
      slimeGuy.origin = origin;
      slimeGuy.originRadius = originRadius;

      slimeGuys[i] = slimeGuy;
    }
  }

  private Vector2 GetSpawnPositon()
  {
    float x = UnityEngine.Random.Range(-originRadius, originRadius);
    float y = UnityEngine.Random.Range(-originRadius, originRadius);
  
    return new Vector2(x, y) + (Vector2)origin.position;
  }


  private void ChangeAttributesOnPickItem()
  {
    Item[] items = ItemsManager.Instance.GetPickedItemsByTag(ItemType.Tower);

    if (items == null || currentItems.Length == items.Length) return;

    currentItems = items;

    RemoveItemsEffects();
    InitializeItems(items);
    InitializeAttributes();
  }

  private void RemoveItemsEffects()
  {
    count = 0;
  }

  private void InitializeItems(Item[] items)
  {
    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];

      if (item.IType == ItemType.Tower)
      {
        TowerItem towerItem = (TowerItem)item;

        switch (towerItem.TItype)
        {
          case TowerItemType.SlimeGuy:
            count += (int)towerItem.value;
            break;
        }
      }
    }
  }

  private void InitializeAttributes()
  {
    GetSlimeGuys();
  }
}
