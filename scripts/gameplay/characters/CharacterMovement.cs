using Godot;
using System;
using Game.Core;

namespace Game.Gameplay{
	public partial class CharacterMovement : Node
	{
		[Signal] public delegate void AnimationEventHandler(string animationType);

		[ExportCategory("Nodes")]
		[Export] public Node2D Character;
		[Export] public CharacterInput CharacterInput;

		[ExportCategory("Movement")]
		[Export] public Vector2 TargetPosition = Vector2.Down;
		[Export] public bool IsWalking = false;
		[Export] public bool CollisionDetected = false;
		
		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			CharacterInput.Walk += StartWalking; // Subscribe to the Walk signal from CharacterInput
			CharacterInput.Turn += Turn; 
			
			GameLogger.Info("Loading character movement component");
		}

		// Called every frame. 'delta' is the elapsed time since the previous frame.
		public override void _Process(double delta)
		{
			Walk(delta);
		}

		public bool IsMoving(){
			return IsWalking;
		}

		public bool IsColliding(){
			return CollisionDetected;
		}

		public bool IsTargetOccupied(Vector2 targetWorldPosition){
			var spaceState = GetViewport().GetWorld2D().DirectSpaceState;

			// targetWorldPosition is a direction offset (e.g. (0, 16) for one cell down).
			// Compute the center of the target cell relative to the character's current position.
			float halfGrid = Globals.Instance.GRID_SIZE / 2f;
			Vector2 queryPosition = Character.Position + targetWorldPosition;
			queryPosition.X += halfGrid;
			queryPosition.Y += halfGrid;

			var query = new PhysicsPointQueryParameters2D{
				Position = queryPosition,
				CollisionMask = 1,
				CollideWithAreas = true
			};

			var result = spaceState.IntersectPoint(query);

			if(result.Count > 0){
				foreach(var collision in result){
					var collider = (Node)(GodotObject)collision["collider"];
					var colliderType = collider.GetType().Name;
					switch(colliderType){
						case "TileMapLayer":
							return true;
						default:
							return true;
					}
				}

			}
			return false;
		}

		public void StartWalking(){
			Vector2 directionOffset = CharacterInput.TargetPosition;
			if (!IsMoving() && !IsTargetOccupied(directionOffset)){
				EmitSignal(SignalName.Animation, "walk");

				// Convert from direction offset to absolute world destination
				TargetPosition = Character.Position + directionOffset;
				// GameLogger.Info($"Moving from {Character.Position} to {TargetPosition}");
				IsWalking = true;
			}
		}

		public void Walk(double delta){
			if (IsWalking){
				Character.Position = Character.Position.MoveToward(TargetPosition, (float)(Globals.Instance.GRID_SIZE * delta * 3));

				if (Character.Position.DistanceTo(TargetPosition) < 1f){
					StopWalking();
				}
			}
			else{
				EmitSignal(SignalName.Animation, "idle");
			}
		}

		public void StopWalking(){
			IsWalking = false;
			SnapPositionToGrid();
			EmitSignal(SignalName.Animation, "idle");
		}

		public void SnapPositionToGrid(){
			Character.Position = new Vector2(
				MathF.Round(Character.Position.X / Globals.Instance.GRID_SIZE) * Globals.Instance.GRID_SIZE,
				MathF.Round(Character.Position.Y / Globals.Instance.GRID_SIZE) * Globals.Instance.GRID_SIZE
			);
		}

		public void Turn(){
			EmitSignal(SignalName.Animation, "turn");
		}
	}

}

