using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, IItemRecipient
{
  private static readonly int AttackHash = Animator.StringToHash("Attack");
  private static readonly int DieHash = Animator.StringToHash("Die");

  [Header("Attributes")]
  public float autoAttackInterval = 0.75f;

  [Header("Items")]
  public Wand wand;

  [Header("Objects")]
  public GameObject hand;
  public GameObject body;
  public GameObject fakeBody;
  public Animator animator;
  public LineRenderer attackLine;

  [Header("Reading")]
  public bool isAutoAttack = false;
  public float increasedDamage = 0f;
  public float increasedSanityDamage = 0f;
  public float increasedPenetration = 0f;
  public float lifeSteal = 0f;

  private ProjectileComponent projectileComponent;
  
  private InputAction autoAttackAction;
  private InputAction attackAction;
  private Vector2 lookPosition;
  private float autoAttackTime = 0f;

  private void Awake()
  {
    projectileComponent = GetComponent<ProjectileComponent>();

    autoAttackAction = InputSystem.actions.FindAction("AutoAttack");
    attackAction = InputSystem.actions.FindAction("Attack");
  }

  private void Start()
  {
    StartEquipWeapon(wand);
    DisableRagdoll();

    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
    SettingManager.Instance.OnToggleAimline += (value) => attackLine.gameObject.SetActive(value);
  }

  private void Update()
  {
    if (autoAttackAction.WasReleasedThisFrame() || attackAction.WasPressedThisFrame() || GameManager.Instance.isGamePaused || !GameManager.Instance.isGameStarted)
    {
      isAutoAttack = false;
      autoAttackTime = 0f;
    }

    if (isAutoAttack)
    {
      if (autoAttackTime >= autoAttackInterval)
      {
        Attack();
        autoAttackTime = 0f;
      }

      autoAttackTime += Time.deltaTime;
    }
  }

  public void OnLook(InputValue inputValue)
  {
    if (IsAllowAttack()) return;

    Vector2 value = inputValue.Get<Vector2>();
    
    lookPosition = Camera.main.ScreenToWorldPoint(value);

    Vector2 wandPosition = wand.projectileOrigin.position;

    attackLine.SetPosition(0, wandPosition);
    attackLine.SetPosition(1, lookPosition);

    FlipObject(lookPosition - (Vector2)transform.position);
  }

  public void OnAttack()
  {
    Attack();
  }

  public void OnAutoAttack()
  {
    isAutoAttack = true;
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
    if (IsAllowAttack()) return;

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

  public void EnableRagdoll()
  {
    body.SetActive(false);
    fakeBody.SetActive(true);

    projectileComponent.enabled = true;

    float x = UnityEngine.Random.Range(-1f, 1f);
    float y = -1;

    Vector2 direction = new Vector2(x, y).normalized;

    projectileComponent.Initialize(direction, 5f, 30f * Mathf.Deg2Rad);

    attackLine.SetPosition(1, wand.projectileOrigin.position);
  }

  private void DisableRagdoll()
  {
    body.SetActive(true);
    fakeBody.SetActive(false);

    projectileComponent.enabled = false;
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

  private bool IsAllowAttack()
  {
    return wand == null || GameManager.Instance.isGamePaused || !GameManager.Instance.isGameStarted;
  }
}
