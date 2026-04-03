namespace GameTrackr.API.Models;

public enum GameStatus
{
    PlanToPlay,   // prévu
    Playing,      // en cours
    OnHold,       // en pause
    Completed,    // terminé
    Dropped       // abandonné
}