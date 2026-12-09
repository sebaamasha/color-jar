using System.Threading.Tasks;

// ISaveService.cs: the contract. What, not how.
public interface ISaveService
{
    int GetInt(string key, int fallback = 0);
    void SetInt(string key, int value);
    Task LoadAsync(bool cloudWins = false); // bring the save from the cloud, if there is one
    Task PushAsync(bool force = false);     // send local changes to the cloud, at a checkpoint
}