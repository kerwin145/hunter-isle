using Godot;
using System;
using Game.Core;

namespace Game.gameplay{
	public partial class SceneTrigger : Area2D
	{
		[ExportCategory("Target Scene Vars")]
		[Export]
		public LevelName TargetLevelName;
		[Export]
		public int TargetLevelTrigger = 0; // a scene may have multiple triggers

		[ExportCategory("Current Scene Vars")]
		[Export] 
		public int CurrentLevelTrigger = 0; 
		[Export]
		public Vector2 EntryDirection;
		[Export]
		public bool Locked = false;

		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			BodyEntered += OnBodyEntered; // signal provided by area2D
		}

		public void OnBodyEntered(Node2D body){
			if (body.Name != "Player"){
				return; //don't trigger scenes from non player
			}
			if(Locked){
				GameLogger.Info("Uh oh! The door is locked...");
			}

			// TODO Change scene
		}

		public override void _EnterTree(){
			AddToGroup(LevelGroup.SCENETRIGGERS.ToString());
		}

		public override void _ExitTree(){
			RemoveFromGroup(LevelGroup.SCENETRIGGERS.ToString());
		}
	}

}
