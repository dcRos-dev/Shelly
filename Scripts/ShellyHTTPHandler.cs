using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Handles HTTP requests to the Shelly smart bulb API.
/// Provides methods to turn the light on/off, set color and adjust brightness.
/// </summary>
public class ShellyHTTPHandler : MonoBehaviour
{
    // Base URL with authentication credentials for the Shelly API 
    const string baseUrl = "http://username:password@192.168.1.120"; 

    private void Start()
    {
        TurnOffLight();
    }


    public void TurnOnLight()
    {
        StartCoroutine(SendShellyCommand("/color/0?turn=on"));
    }

    public void TurnOffLight()
    {
        StartCoroutine(SendShellyCommand("/color/0?turn=off"));
    }

    public void SetColor(int red, int green, int blue)
    {
        string url = $"/color/0?red={red}&green={green}&blue={blue}";
        StartCoroutine(SendShellyCommand(url));
    }

    public void SetBrightness(int brightness)
    {
        StartCoroutine(SetShellyBrightness(brightness));
    }

    private IEnumerator SendShellyCommand(string command)
    {
        Debug.Log("comando: " + baseUrl + command);
        UnityWebRequest request = UnityWebRequest.Get(baseUrl + command);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
            Debug.Log("Command OK: " + request.downloadHandler.text);
        else
            Debug.LogError("Shelly error: " + request.error);
    }


     public IEnumerator SetShellyBrightness(int brightness)
    {
        string url = $"{baseUrl}/color/0?turn={(brightness > 0 ? "on" : "off")}&gain={brightness}";
        Debug.Log("url: " + url);
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
            Debug.LogError("Errore: " + request.error);
    }
}
