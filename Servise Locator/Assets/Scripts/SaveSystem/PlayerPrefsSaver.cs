using UnityEngine;

public class PlayerPrefsSaver : ISaver
{
    private const string SCORE_KEY = "PlayerScore";

    public void SaveScore(string data, string path = null)
    {
        PlayerPrefs.SetString(SCORE_KEY, data);
        PlayerPrefs.Save();
        Debug.Log($"Score saved to PlayerPrefs: {data}");
    }

    public string LoadScore(string path = null)
    {
        return PlayerPrefs.GetString(SCORE_KEY, "0");
    }
}