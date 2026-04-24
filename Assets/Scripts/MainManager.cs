using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    private static MainManager instance;
    public static MainManager GetInstance()
    {
        return instance;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadColor();
    }

    public Color TeamColor = Color.white;

    [System.Serializable]
    class SaveData
    {
        public Color TeamColor;
        public string MyName;
    }

    public void SaveColor()
    {

        string folder = Application.persistentDataPath;  //"C:\\Users\\Administrator\\Desktop";
        string filename = "saved_color.json";
        string fullpath = Path.Combine(folder, filename);
        
        
        SaveData data = new SaveData();
        data.TeamColor = TeamColor;
        data.MyName = "best062";
        string json = JsonUtility.ToJson(data);
        Debug.Log(json);
        Debug.Log(fullpath);
        
        File.WriteAllText(fullpath, json);
        //PlayerPrefs.SetString("SaveData", json);
        //PlayerPrefs.SetFloat("TeamColor.r", TeamColor.r);
        //PlayerPrefs.SetFloat("TeamColor.g", TeamColor.g);
        //PlayerPrefs.SetFloat("TeamColor.b", TeamColor.b);
        //PlayerPrefs.SetFloat("TeamColor.a", TeamColor.a);
    }

    public void LoadColor()
    { 
        string folder = Application.persistentDataPath;  //"C:\\Users\\Administrator\\Desktop";
        string filename = "saved_color.json"; 
        string fullpath = Path.Combine(folder, filename);

        if (File.Exists(fullpath))
        {
            //string json = PlayerPrefs.GetString("SaveData");
            string json = File.ReadAllText(fullpath);
            var data = JsonUtility.FromJson<SaveData>(json);
            TeamColor = data.TeamColor;
        }
    }
}
