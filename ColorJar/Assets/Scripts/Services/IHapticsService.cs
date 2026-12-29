// IHapticsService.cs: one door for every vibration in the game
public enum Haptic
{
    Tap,     // any button: EFFECT_TICK
    Click,   // coins added: EFFECT_CLICK
    Win,     // level won: EFFECT_HEAVY_CLICK
    Unlock,  // upgrade bought: EFFECT_DOUBLE_CLICK
}

public interface IHapticsService
{
    void Play(Haptic kind);
}