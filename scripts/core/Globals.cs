using Godot;
using System;

namespace Game.Core
{
	public partial class Globals : Node
	{
		public static Globals Instance { get; private set; }

		[ExportCategory("Gameplay")]
		[Export] public int GRID_SIZE = 16;
		
		public override void _Ready()
		{
			Instance = this; // init singleton

			GameLogger.Info("Initializing Globals...");
		}


}

}