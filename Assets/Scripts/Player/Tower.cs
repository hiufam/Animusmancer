using UnityEngine;

public class Tower : MonoBehaviour
{
  private void Awake()
  {
    GameManager.Instance.RegisterTower(this);
  }
}
