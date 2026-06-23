using Godot;
using System;
using Game.Core;

namespace Game.Gameplay{
	public partial class PlayerInput : CharacterInput
	{
		[ExportCategory("Player Input")]
		[Export] public double HoldThreshold = 0.1f; //how long we hold key to make player turn, instead of walking
		[Export] public double HoldTime = 0.0f;

		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			GameLogger.Info("Loading player input component");
		}

	}
}
