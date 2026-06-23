using Godot;
using System;

namespace Game.Gameplay{
	public abstract partial class CharacterInput : Node
	{
		[Signal] public delegate void WalkEventHandler(); // EventHandler" is a common suffix for delegate types that represent event handlers
		[Signal] public delegate void TurnEventHandler();

		[ExportCategory("Common Input")]
		[Export] public Vector2 Direction = Vector2.Zero; 
		[Export] public Vector2 TargetPosition = Vector2.Zero; 
	}
}
