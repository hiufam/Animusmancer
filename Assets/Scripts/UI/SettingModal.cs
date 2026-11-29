using UnityEngine;

public class SettingModal : MonoBehaviour
{
  public bool isOpen = false;

  public void Open()
  {
    isOpen = true;
    gameObject.SetActive(true);
  }

  public void Close()
  {
    isOpen = false;
    gameObject.SetActive(false);    
  }

  public void Toggle()
  {
    if (isOpen)
    {
      Close();
    }
    else
    {
      Open();
    }
  }
}