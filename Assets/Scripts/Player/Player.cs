using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, IItemRecipient
{
  private static readonly int AttackHash = Animator.StringToHash("Attack");

  [Header("Items")]
  public Wand wand;

  [Header("Objects")]
  public GameObject hand;
  public GameObject body;
  public Animator animator;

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
    if (wand == null || GameManager.Instance.isGamePaused) return;

    Vector2 value = inputValue.Get<Vector2>();
    
    lookPosition = Camera.main.ScreenToWorldPoint(value);

    FlipObject(lookPosition - (Vector2)transform.position);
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

    Vector2 attackDir = (lookPosition - (Vector2)wand.projectileOrigin.position).normalized;
    
    wand.Initialization(increasedPenetration, lifeSteal);
    wand.Use(attackDir, increasedDamage, increasedSanityDamage);

    PlayAttackAnimation();
  }

  private void StartEquipWeapon(Weapon weapon)
  {
    weapon.SetOwner(gameObject, hand.transform);

    hand.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 45f));
  }

  private void ChangeAttributesOnPickItem()
  {
    Item[] items = ItemsManager.Instance.GetPickedItemsByTag(ItemType.Wand);

    if (items == null) return;

    RemoveItemsEffects();
    InitializeItems(items);
  }

  private void PlayAttackAnimation()
  {
    if (animator != null)
    {
      animator.SetTrigger(AttackHash);
    }
  }

  private void FlipObject(Vector2 direction)
  {
    if (direction.x > 0)
    {
      transform.localScale = new Vector3(-1, 1, 1);
    }
  
    if (direction.x < 0)
    {
      transform.localScale = new Vector3(1, 1, 1);
    }
  }
}
