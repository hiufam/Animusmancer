using System.Linq;
using UnityEngine;

public class EyeCircle : MonoBehaviour
{
  [Header("Attributes")]
  public int segmentsCount;
  public float radius;
  public float spinSpeed = 20f;
  public Eye eyePrefab;
  public Transform parentTransform;
  public Transform rotationConstraintTransform;

  [Header("Reading")]
  public Eye[] eyes;
  public Item[] currentItems = new Item[0];

  private Vector2 rotatePosition;

  void Start()
  {
    rotatePosition = (Vector2)parentTransform.position;

    RenderEyes(parentTransform.position, segmentsCount, radius);

    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
  }

  void Update()
  {
    if (spinSpeed != 0 && segmentsCount != 0)
    {
      transform.RotateAround(rotatePosition, Vector3.forward, spinSpeed * Time.deltaTime);
    }
  }

  public void RenderEyes(Vector2 center, int n, float radius)
  {
    if (eyes.Count() > 0)
    {
      foreach (var item in eyes)
      {
        Destroy(item.gameObject);
      }
    }

    float anglePerSegment = 2f * Mathf.PI / n;
    float offsetAngle = (Mathf.PI - (Mathf.PI - anglePerSegment) / 2) * Mathf.Rad2Deg;

    eyes = new Eye[n];

    for (int i = 0; i < n; i++)
    {
      float angle = anglePerSegment * i;
      float x = center.x + radius * Mathf.Cos(angle);
      float y = center.y + radius * Mathf.Sin(angle);
      Vector2 linePosition = new Vector2(x, y);
      
      Eye eye = Instantiate(eyePrefab, linePosition, Quaternion.identity);
      
      eye.transform.SetParent(transform);
      eye.transform.eulerAngles = new Vector3(0, 0, angle * Mathf.Rad2Deg + offsetAngle);
      eye.SetRotationConstraint(rotationConstraintTransform);

      eyes[i] = eye;
    }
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
    segmentsCount = 0;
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
          case TowerItemType.SauronEye:
            segmentsCount += (int)towerItem.value;
            break;
        }
      }
    }
  }

  private void InitializeAttributes()
  {
    RenderEyes(parentTransform.position, segmentsCount, radius);
  }
}
