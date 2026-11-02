using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
  [Header("Items")]
  public Weapon wand;

  [Header("Objects")]
  public GameObject hand;

  private Vector2 lookPosition;

  private void Start()
  {
    EquipWeapon(wand);
  }

  public void OnLook(InputValue inputValue)
  {
    Vector2 value = inputValue.Get<Vector2>();
    
    lookPosition = Camera.main.ScreenToWorldPoint(value);
  }

  public void OnAttack()
  {
    if (wand == null) return;

    Vector2 attackDir = (lookPosition - (Vector2)transform.position).normalized;
    wand.Use(attackDir);
  }

  private void EquipWeapon(Weapon weapon)
  {
    weapon.SetOwner(gameObject, hand.transform);
  }
}
