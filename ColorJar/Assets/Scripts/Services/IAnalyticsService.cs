// IAnalyticsService.cs: the contract for analytics. Screens call these, never the SDK.
public interface IAnalyticsService
{
    void LevelStarted(int level);
    void LevelCompleted(int level, bool won, int coinsEarned, int seconds);
    void UpgradeBought(int upgradeLevel, int price, int coinsLeft);
    void AccountCreated();
    void SoundChanged(bool soundOn);
    void ConfigAssigned(string assignmentId, int coinsPerLevel);
}