using Godot;
using System;
using Game.Core;

namespace Game.gameplay{
	public partial class SpawnPoint : Node2D
	{
		public override void _EnterTree(){
			AddToGroup(LevelGroup.SPAWNPOINTS.ToString());
		}

		public override void _ExitTree(){
			RemoveFromGroup(LevelGroup.SPAWNPOINTS.ToString());
		}
		
	}
	
}
