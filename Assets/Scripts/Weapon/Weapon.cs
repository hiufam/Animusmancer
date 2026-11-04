using System;
using UnityEngine;

public enum WeaponType
{
  Sword,
  Wand,
  Bow,
}

public abstract class Weapon : MonoBehaviour
{
  public abstract WeaponType WType { get; }

  [Header("Attributes")]
  public float naturalDamage = 0f;
  public float sanityDamage = 0f;
  public float knockbackForce = 0f;
  public float bindTime = 0f;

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

  public virtual void Use(Vector2? dir = null)
  {
    OnUse?.Invoke();
  }

  // Use for animation event
  public virtual void EndUse()
  {
    OnEndUse?.Invoke();
  }
}
