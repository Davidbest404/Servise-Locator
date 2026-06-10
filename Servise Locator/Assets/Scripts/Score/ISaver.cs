using UnityEngine;

public interface ISaver
{
    void SaveScore(string data, string path = null);
    string LoadScore(string path = null);
}