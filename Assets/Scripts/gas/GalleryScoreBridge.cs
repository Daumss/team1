using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class GalleryScoreBridge : MonoBehaviour
{
    [Serializable]
    private struct ScorePayload
    {
        public int score;
    }

    [Serializable]
    public class ScoreResponse
    {
        public bool ok;
        public int bestScore;
        public int myBestScore;
        public string error;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Gallery_LoadScore(string game);
    [DllImport("__Internal")] private static extern void Gallery_SaveScore(string payloadJson);
#endif

    public event Action<ScoreResponse> OnLoaded;
    public event Action<ScoreResponse> OnSaved;

    public void RequestLoad(string game = "")
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try { Gallery_LoadScore(game); } catch (Exception) { }
#endif
    }

    public void SaveScoreValue(int score)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            var json = JsonUtility.ToJson(new ScorePayload { score = score });
            Gallery_SaveScore(json);
        }
        catch (Exception) { }
#endif
    }

    public void OnLoadScoreResult(string json)
    {
        try { OnLoaded?.Invoke(JsonUtility.FromJson<ScoreResponse>(json)); }
        catch (Exception) { }
    }

    public void OnSaveScoreResult(string json)
    {
        try { OnSaved?.Invoke(JsonUtility.FromJson<ScoreResponse>(json)); }
        catch (Exception) { }
    }
}

