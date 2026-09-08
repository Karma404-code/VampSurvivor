using System.IO;
using UnityEngine;

public class SaveManager
{
    public class GameData
    {
        public int coins;
    }

    const string SAVE_FILE = "game_data.json";

    static GameData recentGameData;
    public static GameData RecentGameData
    {
        get
        {
            if (recentGameData == null) Load();
            return recentGameData;
        }
    }

    public static string GetSavePath()
    {
        return Application.persistentDataPath + "/" + SAVE_FILE;
    }

    public static void Save(GameData data = null)
    {
        if (data == null)
        {
            if (recentGameData == null) Load();
            data = recentGameData;
        }
        File.WriteAllText(GetSavePath(), JsonUtility.ToJson(data));
    }

    public static GameData Load(bool previousGameData = false)
    {
        if (previousGameData && recentGameData != null)
        {
            return recentGameData;
        }

        string path = GetSavePath();

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            recentGameData = JsonUtility.FromJson<GameData>(json);
            if (recentGameData == null) recentGameData = new GameData();
        }
        else
        {
            recentGameData = new GameData();
        }
        return recentGameData;
    }
}
