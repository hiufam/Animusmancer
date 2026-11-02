using UnityEngine;

public class Knight : Entity
{
  public override EntityType EType => EntityType.Enemy;
  public override RoleType RType => RoleType.Knight;
}
