using System.Threading.Tasks;

// INotificationService.cs: screens never call AndroidNotificationCenter directly
public interface INotificationService
{
    void Init();                       // register the channel, once at start
    Task<bool> AskPermissionAsync();   // the system dialog, after our own question
    void ScheduleReminder(int level);  // cancel old ones, then schedule one
    void CancelAll();                  // the player came back
}