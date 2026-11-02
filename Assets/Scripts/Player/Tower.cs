using UnityEngine;

public class Tower : MonoBehaviour
{
  private void Awake()
  {
    GameManager.instance.RegisterTower(this);
  }
}
