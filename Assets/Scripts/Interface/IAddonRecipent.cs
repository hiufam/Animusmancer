public interface IAddonRecipent
{
  public AddonTargetType[] GetAddonTags();
  public void InitializeAddons(Addon[] addons);
}
