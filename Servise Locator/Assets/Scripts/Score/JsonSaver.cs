using UnityEngine;
using System.IO;

public class JsonSaver : ISaver
{
    private string defaultPath = Path.Combine(Application.persistentDataPath, "score.json");

    public void SaveScore(string data, string path = null)
    {
        string savePath = string.IsNullOrEmpty(path) ? defaultPath : path;

        var scoreData = new ScoreData { score = data };
        string json = JsonUtility.ToJson(scoreData);
        File.WriteAllText(savePath, json);
        Debug.Log($"Score saved to JSON: {savePath}");
    }

    public string LoadScore(string path = null)
    {
        string loadPath = string.IsNullOrEmpty(path) ? defaultPath : path;

        if (File.Exists(loadPath))
        {
            string json = File.ReadAllText(loadPath);
            var scoreData = JsonUtility.FromJson<ScoreData>(json);
            return scoreData.score;
        }

        return "0";
    }

    [System.Serializable]
    private class ScoreData
    {
        public string score;
    }
}