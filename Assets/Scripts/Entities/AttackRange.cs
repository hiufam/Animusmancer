using System;
using UnityEngine;

public class AttackRange : MonoBehaviour
{
  [HideInInspector] public CircleCollider2D cl;

  public Action<GameObject> OnObjectEnterRange;
  public Action<GameObject> OnObjectLeaveRange;

  [Header("Reading")]
  public GameObject target;

  private void Awake()
  {
    cl = GetComponent<CircleCollider2D>();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (target == null)
    {
      target = collision.gameObject;
      OnObjectEnterRange?.Invoke(target);
    }
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (target != null && collision.gameObject.GetEntityId() == target.GetEntityId())
    {
      target = null;
      OnObjectLeaveRange?.Invoke(target);
    }
  }
}
