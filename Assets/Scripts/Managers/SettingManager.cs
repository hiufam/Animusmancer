using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{
  [Header("UI")]
  public Toggle cameraShakeToggle;
  public Toggle modifersViewToggle;

  public Action<bool> OnToggleModifersView;

  public bool cameraShake = true;
  public bool modifersView = true;

  private bool initToggle = true;

  public static SettingManager Instance { get; private set; }

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    InitSetting();
  }

  public void ToggleModifersView()
  {
    if (initToggle) return;

    modifersView = !modifersView;
    PlayerPrefs.SetInt("modifersView", modifersView ? 1 : 0);

    OnToggleModifersView?.Invoke(modifersView);
  }

  public void ToggleCameraShake()
  {
    if (initToggle) return;

    cameraShake = !cameraShake;
    PlayerPrefs.SetInt("cameraShake", cameraShake ? 1 : 0);
  }

  public void InitSetting()
  {
    cameraShake = GetOrDefaultInt("cameraShake", 1) > 0;
    modifersView = GetOrDefaultInt("modifersView", 1) > 0;

    cameraShakeToggle.isOn = cameraShake;
    modifersViewToggle.isOn = modifersView;

    initToggle = false;

    OnToggleModifersView?.Invoke(modifersView);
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
