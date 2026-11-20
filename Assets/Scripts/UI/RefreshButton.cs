using TMPro;
using UnityEngine;

public class RefreshButton : MonoBehaviour
{
  public TextMeshProUGUI refreshCountDisplay;

  public void SetRefreshCount(int count)
  {
    refreshCountDisplay.SetText(count.ToString());
  }
}
