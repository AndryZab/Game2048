using UnityEngine;

public class PlayerPrefsManager : MonoBehaviour
{
    public static PlayerPrefsManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    public void SaveInt(string key,int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
    }
    public void SaveString(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
        PlayerPrefs.Save();
    }
    public int LoadInt(string key)
    {
        return PlayerPrefs.GetInt(key, 0);
    }
    public string LoadString(string key)
    {
        return PlayerPrefs.GetString(key);
    }
    public void DeleteKey(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }
}
