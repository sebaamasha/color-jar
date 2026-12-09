using System.Threading.Tasks;
using UnityEngine;

// PlayerPrefsSaveService.cs: the local save, on the phone. Fast, works offline.
public class PlayerPrefsSaveService : ISaveService
{
    public int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(key, fallback);

    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save(); // write now: the phone may close us any time
    }

    public Task LoadAsync(bool cloudWins = false) => Task.CompletedTask; // local only: nothing to load
    public Task PushAsync(bool force = false) => Task.CompletedTask;     // local only: nothing to push
}