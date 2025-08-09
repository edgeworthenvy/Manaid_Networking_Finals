using NUnit.Framework;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class PlayerData
{
    public string playerName;
    public int playerHealth;
    public int score;
    public Vector3 playerPosition;
}

public class WebRequest : MonoBehaviour
{
    readonly string url = "http://localhost:8000/data";

    [SerializeField] PlayerData player;

    [SerializeField] TextMeshProUGUI nameText, healthText, scoreText, positionText;

    void Start()
    {
        StartCoroutine(GetPlayerData());
    }

    void Update()
    {
        if (player != null)
        {
            nameText.text = player.playerName;
            healthText.text = player.playerHealth.ToString();
            scoreText.text = player.score.ToString();
            positionText.text = player.playerPosition.ToString();
        }
    }

    IEnumerator GetPlayerData()
    {
        var request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("fetch failed: " + request.error);
        }
        else
        {
            player = JsonUtility.FromJson<PlayerData>(request.downloadHandler.text);
            Debug.Log("fetch success");
        }
    }

    public void SaveData()
    {
        StartCoroutine(SavePlayerData());
    }
    IEnumerator SavePlayerData()
    {
        // UnityWebRequest.PostWwwForm()
        var request = new UnityWebRequest(url, "POST");
        var jsonToSend = new UTF8Encoding().GetBytes(JsonUtility.ToJson(player));
        request.uploadHandler = new UploadHandlerRaw(jsonToSend);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("save failed: " + request.error);
        }
        else
        {
            player = JsonUtility.FromJson<PlayerData>(request.downloadHandler.text);
            Debug.Log("save success");
        }
    }
}
