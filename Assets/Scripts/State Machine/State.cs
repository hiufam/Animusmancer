public abstract class State
{
  protected StateContext stateContext;
  
  public void SetContext(StateContext stateContext)
  {
    this.stateContext = stateContext;
  }

  public abstract void OnEnter();
  public abstract void OnExist();
  public virtual void OnFixedUpdate() {}
  public virtual void OnUpdate() {}
}
