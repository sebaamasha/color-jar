using TMPro;
using UnityEngine;
using UnityEngine.UI;

// RewardedAdButton.cs (Home): "Watch ad: +N coins", N = the coins of one won level.
// Shown only after the first level is won (between rounds, never at launch).
// Off until an ad is ready. Coins are paid only in the reward callback.
public class RewardedAdButton : MonoBehaviour
{
    [SerializeField] CoinCounter coins;
    Button button;
    TMP_Text label;

    int Reward => Services.Config.Economy.coinsPerLevel;

    void Start()
    {
        button = GetComponent<Button>();
        label = GetComponentInChildren<TMP_Text>();
        label.text = $"Watch ad: +{Reward} coins";
        gameObject.SetActive(Services.Save.GetInt("level", 1) >= 2);
    }

    void Update()
    {
        button.interactable = Services.Ads.IsRewardedReady; // off until an ad is ready
    }

    public void Watch() // On Click () → RewardedAdButton.Watch
    {
        button.interactable = false;
        Services.Ads.ShowRewarded(GiveReward); // no coins here, only in the callback
    }

    void GiveReward()
    {
        coins.Add(Reward);
        Services.Haptics.Play(Haptic.Click);
        _ = Services.Save.PushAsync();
        Debug.Log($"Ads: reward paid, +{Reward} coins");
    }
}