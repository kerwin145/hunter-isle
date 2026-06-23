namespace Game.Core{
    public enum LogLevel{
        DEBUG,
        INFO,
        WARNING,
        ERROR
    }

    public enum ECharacterAnimation{
        idle_down,
        idle_up,
        idle_left,
        idle_right,
        walk_down,
        walk_up,
        walk_left,
        walk_right,
        turn_down,
        turn_up,
        turn_left,
        turn_right
    }

    #region levels
    public enum LevelName{
        small_town,
        small_town_cave,
        main_map,
    }

    public enum LevelGroup{
        SPAWNPOINTS,
        SCENETRIGGERS,
    }

    #endregion
}