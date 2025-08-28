using Godot;
using System;

//Base class for all other states
public partial class State : Node
{
	public StateMachine fsm;
	
	//Virtual and initialized with empty code, because these are optional
	public virtual void Enter() {}
	public virtual void Exit() {}
	
	public virtual void Ready() {}
	public virtual void Update(float delta) {}
	public virtual void PhysicsUpdate(float delta) {}
	public virtual void HandleInput(InputEvent @event) {}
}
