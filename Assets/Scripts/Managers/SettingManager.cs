using UnityEngine;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{
  [Header("UI")]
  public Toggle cameraShakeToggle;

  public static bool cameraShake = true;

  private void Start()
  {
    InitSetting();
  }

  public void ToggleCameraShake()
  {
    cameraShake = !cameraShake;
    PlayerPrefs.SetInt("cameraShake", cameraShake ? 0 : 1);

    cameraShakeToggle.isOn = cameraShake;
  }

  public void InitSetting()
  {
    cameraShake = GetOrDefaultInt("cameraShake", 1) > 0;

    cameraShakeToggle.isOn = cameraShake;
  }

  private int GetOrDefaultInt(string key, int defaultValue)
  {
    if (PlayerPrefs.HasKey(key))
    {
      int value = PlayerPrefs.GetInt(key);
      return value;
    }
    
    return defaultValue;
  }
}
