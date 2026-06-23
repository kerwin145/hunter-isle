using Godot;
using System;

namespace Game.Utilities{
	public partial class StateMachine : Node
	{
		[ExportCategory("State Machine Vars")]
		[Export] public Node Customer;
		[Export] public State CurrentState;


		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			foreach (Node child in GetChildren()){
				if (child is State state){
					state.StateOwner = Customer;
					state.SetProcess(false); // Disable processing for all states initially
				}
			}
		}

		public string GetCurrentState(){
			return CurrentState.Name.ToString();
		}

		public void ChangeState(State newState){
			CurrentState?.ExitState(); // Exit current state if it exists
			CurrentState = newState;
			CurrentState.EnterState(); // Enter new state

			foreach (Node child in GetChildren()){
				if (child is State state){
					state.SetProcess(child == CurrentState); // Enable processing only for the current state
				}
			}
		}

	}

}
