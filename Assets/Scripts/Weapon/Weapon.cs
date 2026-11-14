using System;
using UnityEngine;

public enum WeaponType
{
  Sword,
  Wand,
  Bow,
  BombSlinger,
  Staff,
}

public abstract class Weapon : MonoBehaviour
{
  public abstract WeaponType WType { get; }

  [Header("Attributes")]
  public float naturalDamage = 0f;
  public float sanityDamage = 0f;
  public float knockbackForce = 0f;
  public float bindTime = 0f;
  public float increasedDamage = 0;
  public float increasedSanityDamage = 0;
  public float increasedPenetration = 0f;

  [Header("Object")]
  public Transform projectileOrigin;

  [Header("Reading")]
  public GameObject owner;

  public Action OnEndUse;
  public Action OnUse;

  public void SetOwner(GameObject owner, Transform holder)
  {
    this.owner = owner;
    
    transform.SetParent(holder);
    transform.localPosition = Vector2.zero;
  }

  public virtual void Use(Vector2? dir = null, float increasedDamage = 0f, float increasedSanityDamage = 0f, float increasedPenetration = 0f)
  {
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;
    this.increasedPenetration = increasedPenetration;

    OnUse?.Invoke();
  }

  public virtual void Use(Vector2? dir = null, float increasedDamage = 0f, float increasedSanityDamage = 0f)
  {
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;

    OnUse?.Invoke();
  }

  // Use for animation event
  public virtual void EndUse()
  {
    OnEndUse?.Invoke();
  }
}
