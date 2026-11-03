using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
  [Header("Attributes")]
  public float naturalDamage = 0f;
  public float sanityDamage = 0f;
  public float knockbackForce = 0f;

  [Header("Object")]
  public Transform projectileOrigin;

  [Header("Reading")]
  public GameObject owner;

  public void SetOwner(GameObject owner, Transform holder)
  {
    this.owner = owner;
    
    transform.SetParent(holder);
    transform.localPosition = Vector2.zero;
  }

  public virtual void Use(Vector2? dir = null) {}
  public virtual void EndUse() {}
}
