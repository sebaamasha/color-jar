using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using Unity.Services.RemoteConfig;
using UnityEngine;

// Ugs.cs: everything that talks to Unity Gaming Services: start, sign in, accounts, Remote Config.
// Every network call is awaited and caught: offline is normal, never an error for the player.
public static class Ugs
{
    struct UserAttributes { public int levelReached; } // user.levelReached in Game Override targeting (JEXL)
    struct AppAttributes { }

    public static bool IsSignedIn =>
        UnityServices.State == ServicesInitializationState.Initialized &&
        AuthenticationService.Instance.IsSignedIn;

    public static string PlayerId => IsSignedIn ? AuthenticationService.Instance.PlayerId : "offline";

    // Which Game Override this player got from the last Remote Config fetch ("none" if offline).
    public static string AssignmentId { get; private set; } = "none";

    // Start the services in the development environment, then sign in anonymously.
    public static async Task<bool> StartAsync()
    {
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                var options = new InitializationOptions().SetEnvironmentName("development");
                await UnityServices.InitializeAsync(options);
            }
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync(); // same player every launch
            Debug.Log($"UGS: signed in, player {AuthenticationService.Instance.PlayerId}");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"UGS offline: {e.Message}");
            return false;
        }
    }

    // Remote Config: start from a copy of the asset (the defaults), let the server override 3 values.
    // A Game Override in the Dashboard can give some players different values for the same keys.
    public static async Task<EconomyConfig> LoadConfigAsync(EconomyConfig defaults)
    {
        var economy = UnityEngine.Object.Instantiate(defaults); // a copy, so the asset itself never changes
        if (!IsSignedIn) return economy;
        try
        {
            var user = new UserAttributes { levelReached = Services.Save.GetInt("level", 1) };
            await RemoteConfigService.Instance.FetchConfigsAsync(user, new AppAttributes());
            var rc = RemoteConfigService.Instance.appConfig;
            economy.coinsPerLevel = rc.GetInt("coins_per_level", economy.coinsPerLevel);
            economy.upgradeBaseCost = rc.GetInt("upgrade_base_cost", economy.upgradeBaseCost);
            economy.upgradeGrowth = rc.GetFloat("upgrade_growth", economy.upgradeGrowth);
            AssignmentId = string.IsNullOrEmpty(rc.assignmentId) ? "none" : rc.assignmentId;
            Debug.Log($"Remote Config: coins {economy.coinsPerLevel}, base {economy.upgradeBaseCost}, growth {economy.upgradeGrowth}, assignment {AssignmentId}");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Remote Config offline, using the asset: {e.Message}");
        }
        return economy;
    }

    // Account: add a username and password to the player who is signed in now (keeps the same Player ID).
    public static async Task<string> SignUpAsync(string username, string password)
    {
        try
        {
            await AuthenticationService.Instance.AddUsernamePasswordAsync(username, password);
            return null; // no error
        }
        catch (Exception e) { return e.Message; }
    }

    // Account: leave the anonymous player and sign in to the player with this username.
    public static async Task<string> SignInAsync(string username, string password)
    {
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized && !await StartAsync())
                return "No internet connection.";
            AuthenticationService.Instance.SignOut(true); // forget the anonymous player on this phone
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            return null;
        }
        catch (Exception e) { return e.Message; }
    }
}