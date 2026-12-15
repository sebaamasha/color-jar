using TMPro;
using UnityEngine;

// AccountScreen.cs: on the Settings screen. Shows the Player ID,
// and lets the player save their progress with a username and password, or sign in to it again.
public class AccountScreen : MonoBehaviour
{
    [SerializeField] TMP_Text playerIdLabel;
    [SerializeField] TMP_InputField usernameField;
    [SerializeField] TMP_InputField passwordField;
    [SerializeField] TMP_Text statusLabel;

    void Start()
    {
        ShowPlayer();
        statusLabel.text = "";
    }

    void ShowPlayer() => playerIdLabel.text = "Player ID: " + Ugs.PlayerId;

    public async void SignUp() // On Click () → AccountScreen.SignUp
    {
        statusLabel.text = "Saving your account...";
        string error = await Ugs.SignUpAsync(usernameField.text, passwordField.text);
        if (error != null) { statusLabel.text = error; return; }
        await Services.Save.PushAsync(force: true); // make sure this account has the latest progress
        Services.Analytics.AccountCreated();
        statusLabel.text = "Account saved. Your progress is linked to it.";
    }

    public async void SignIn() // On Click () → AccountScreen.SignIn
    {
        statusLabel.text = "Signing in...";
        string error = await Ugs.SignInAsync(usernameField.text, passwordField.text);
        ShowPlayer();
        if (error != null) { statusLabel.text = error; return; }
        await Services.Save.LoadAsync(cloudWins: true); // the account's cloud save replaces this phone's
        statusLabel.text = "Signed in. Your progress is back.";
    }
}