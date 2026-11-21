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

  [Header("Weapon Attributes")]
  public float naturalDamage = 0f;
  public float sanityDamage = 0f;
  public float knockbackForce = 0f;
  public float bindTime = 0f;
  public float increasedDamage = 0;
  public float increasedSanityDamage = 0;

  [Header("Weapon Object")]
  public Transform projectileOrigin;

  [Header("Weapon Reading")]
  public GameObject owner;

  public Action OnEndAttack;
  public Action OnStartAttack;

  public void SetOwner(GameObject owner, Transform holder)
  {
    this.owner = owner;
    
    transform.SetParent(holder);
    transform.localPosition = Vector2.zero;
  }

  public virtual void Use(Vector2? dir = null, float increasedDamage = 0f, float increasedSanityDamage = 0f)
  {
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;

    OnStartAttack?.Invoke();
  }

  // Use for animation event
  public virtual void EndUse()
  {
    OnEndAttack?.Invoke();
  }
}
