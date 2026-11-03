using System.Collections.Generic;

public class IdleState : State
{
  public Entity entity;

  public IdleState(Entity entity)
  {
    this.entity = entity;
  }

  public override void OnEnter()
  {
  }

  public override void OnExist()
  {
  }

  public override void OnUpdate()
  {
    FindMoveTarget();
  }

  private void FindMoveTarget(bool findOpposite = true)
  {
    // Main will use the detect range to find nearest
    
    // This should be secondary
    if (entity.EType == EntityType.Enemy)
    {
      entity.SetMoveTarget(GameManager.Instance.tower.gameObject);  
      stateContext.TransitionTo(entity.moveState);
    }
    else if (entity.EType == EntityType.Friendly)
    {
      List<Entity> entities = GameManager.Instance.tower.towerDetection.entities;
      if (entities.Count == 0) return;

      float minDistance = float.MaxValue;
      Entity closestTarget = null;

      for (int i = 0; i < entities.Count; i++)
      {
        // Find nearest enemy
        Entity cEntity = entities[i];
        if (!cEntity.gameObject.activeSelf || (cEntity.EType == entity.EType && findOpposite)) continue;
      
        float distance = UnityEngine.Vector2.Distance(entity.transform.position, cEntity.transform.position);

        if (distance < minDistance)
        {
          minDistance = distance;
          closestTarget = cEntity;
        }
      }

      if (closestTarget != null)
      {
        entity.SetMoveTarget(closestTarget.gameObject);
        stateContext.TransitionTo(entity.moveState);
      }
    }
  }
}
