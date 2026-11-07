using System.Collections.Generic;

public abstract class EntityAddon : Addon
{
  public override AddonType AddonType => AddonType.Entity;
  public List<FloatModifer> genericFloatModifers;
}
