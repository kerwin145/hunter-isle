using Godot;
using Game.Core;

namespace Game.Utilities{
    public abstract partial class State : Node
    {
        [Export] public Node StateOwner;

        public virtual void EnterState(){
            GameLogger.Info($"Entering state: {GetType().Name}");
        }

        public virtual void ExitState(){
            GameLogger.Info($"Exiting state: {GetType().Name}");
        }

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
        {
        }

    }

}