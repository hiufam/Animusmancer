using UnityEngine;

public class AttackRange : MonoBehaviour
{
  public CircleCollider2D cl;

  private void Awake()
  {
    cl = GetComponent<CircleCollider2D>();
  }  
}
