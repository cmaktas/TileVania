using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI coinText;

    [Header("Coin Sayısı")]
    private int totalCoins = 0;

    public int CollectedCoinCount => collectedCoinIDs.Count;
    public int TotalCoinCount => totalCoins;

    private HashSet<string> collectedCoinIDs = new HashSet<string>();
    private string saveKey => $"CollectedCoins_{SceneManager.GetActiveScene().name}";


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        LoadCollectedCoinIDs();
    }

    void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        UpdateUI();
    }


    private void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = $"{CollectedCoinCount}/{totalCoins}";
        }
    }

    public bool IsCoinCollected(string coinID)
    {
        return collectedCoinIDs.Contains(coinID);
    }

    public bool TryCollectCoin(string coinId)
    {
        if (string.IsNullOrEmpty(coinId) || collectedCoinIDs.Contains(coinId))
            return false;

        collectedCoinIDs.Add(coinId);
        SaveCollectedCoinIDs();
        UpdateUI();

        if (CollectedCoinCount >= totalCoins)
        {
            GameOverManager.Instance.ShowEndScreenDelayed(0.3f, true);
        }

        return true;
    }

    private void SaveCollectedCoinIDs()
    {
        string data = string.Join(",", collectedCoinIDs);
        PlayerPrefs.SetString(saveKey, data);
        PlayerPrefs.Save();
    }

    private void LoadCollectedCoinIDs()
    {
        collectedCoinIDs.Clear();
        if (PlayerPrefs.HasKey(saveKey))
        {
            string data = PlayerPrefs.GetString(saveKey);
            string[] ids = data.Split(',');
            foreach (var id in ids)
            {
                if (!string.IsNullOrEmpty(id))
                    collectedCoinIDs.Add(id);
            }
        }
    }

    public void ClearCollectedCoinDataForCurrentScene()
    {
        PlayerPrefs.DeleteKey(saveKey);
        PlayerPrefs.Save();
    }

    public void ClearAllCollectedCoinData()
    {
        // Tüm sahneler için kayıtlı coin verilerini temizle
        foreach (var scene in GetAllSceneNames())
        {
            string key = $"CollectedCoins_{scene}";
            PlayerPrefs.DeleteKey(key);
        }

        PlayerPrefs.Save();
        collectedCoinIDs.Clear();
    }

    private List<string> GetAllSceneNames()
    {
        // Buraya oyununda kullandığın sahne isimlerini manuel olarak ekleyebilirsin.
        return new List<string> { "Level1", "Level2", "Level3" };
    }
}
