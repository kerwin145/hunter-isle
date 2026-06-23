using Godot;

namespace Game.Core{
    public static class Modules{
        public static bool IsActionJustPressed(){
            return Input.IsActionJustPressed("ui_up")||Input.IsActionJustPressed("ui_down")||Input.IsActionJustPressed("ui_right")||Input.IsActionJustPressed("ui_left");
        }
        public static bool IsActionPressed(){
            return Input.IsActionPressed("ui_up")||Input.IsActionPressed("ui_down")||Input.IsActionPressed("ui_right")||Input.IsActionPressed("ui_left");
        }
        public static bool IsActionJustReleased(){
            return Input.IsActionJustReleased("ui_up")||Input.IsActionJustReleased("ui_down")||Input.IsActionJustReleased("ui_right")||Input.IsActionJustReleased("ui_left");
        }
    }
}