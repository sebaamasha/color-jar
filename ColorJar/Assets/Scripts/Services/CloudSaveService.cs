using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UgsCloudSave = Unity.Services.CloudSave.CloudSaveService;

// What goes to the cloud: the facts, not what we can compute from config.
[Serializable]
public class SaveData
{
    public int version = 2;   // 2: added level
    public int level = 1;
    public int coins;
    public int extraJarLevel;
    public int soundOn = 1;
    public string savedAt;
}

// CloudSaveService.cs: local first, cloud second.
// Every SetInt writes the phone right away and marks the save "dirty".
// PushAsync sends it to Cloud Save at checkpoints; if it fails, it stays dirty and is sent next time.
public class CloudSaveService : ISaveService
{
    const string CloudKey = "progress";
    const string DirtyKey = "save_dirty";
    readonly PlayerPrefsSaveService local = new PlayerPrefsSaveService();

    bool Dirty => local.GetInt(DirtyKey) == 1;

    public int GetInt(string key, int fallback = 0) => local.GetInt(key, fallback);

    public void SetInt(string key, int value)
    {
        local.SetInt(key, value);
        local.SetInt(DirtyKey, 1); // changed on the phone, not in the cloud yet
    }

    // Conflict rule (see DECISIONS.md): progress on this phone that never reached the cloud wins.
    // Otherwise the cloud wins. After signing in to an account, the cloud always wins (cloudWins).
    public async Task LoadAsync(bool cloudWins = false)
    {
        if (!Ugs.IsSignedIn) return; // offline: play with the local save
        try
        {
            var items = await UgsCloudSave.Instance.Data.Player.LoadAsync(new HashSet<string> { CloudKey });
            if (!items.TryGetValue(CloudKey, out var item)) { await PushAsync(force: true); return; } // new player
            if (Dirty && !cloudWins) { await PushAsync(); return; } // unsynced phone progress wins

            var data = item.Value.GetAs<SaveData>();
            local.SetInt("coins", data.coins);
            local.SetInt("extra_jar_level", data.extraJarLevel);
            local.SetInt("sound_on", data.soundOn);
            local.SetInt("level", Mathf.Max(1, data.level));
            local.SetInt(DirtyKey, 0);
            Debug.Log($"Cloud Save: loaded, {data.coins} coins, saved at {data.savedAt}");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Cloud Save load failed, using the local save: {e.Message}");
        }
    }

    public async Task PushAsync(bool force = false)
    {
        if (!force && !Dirty) return;                         // nothing new to send
        if (!Ugs.IsSignedIn && !await Ugs.StartAsync()) return; // still offline: stay dirty, try again later
        try
        {
            var data = new SaveData
            {
                coins = local.GetInt("coins"),
                extraJarLevel = local.GetInt("extra_jar_level"),
                soundOn = local.GetInt("sound_on", 1),
                level = local.GetInt("level", 1),
                savedAt = DateTime.UtcNow.ToString("o")
            };
            await UgsCloudSave.Instance.Data.Player.SaveAsync(new Dictionary<string, object> { { CloudKey, data } });
            local.SetInt(DirtyKey, 0);
            Debug.Log($"Cloud Save: pushed, {data.coins} coins");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Cloud Save push failed, will retry: {e.Message}");
        }
    }
}