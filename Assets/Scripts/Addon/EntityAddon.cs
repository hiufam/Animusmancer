using System.Collections.Generic;

public abstract class EntityFloatAddon : Addon
{
  public override AddonType AddonType => AddonType.EntityFloat;
  public List<EntityFloatModifer> entityFloatModifers;
}
