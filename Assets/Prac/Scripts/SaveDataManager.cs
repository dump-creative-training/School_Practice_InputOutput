using System.IO;
using UnityEngine;

namespace Prac
{
    public class SaveDataManager
    {
        private const string FileNameFormat = "SaveData_{0}";
        private const string SaveDirectoryName = "SaveData";

        public static SaveDataManager Instance { get; } = new();
        private SaveDataManager() { }

        public SaveData Load(int slotId)
        {
            string dataPath = GetDataPath(slotId);
            if (!File.Exists(dataPath)) return new SaveData();
            string json = File.ReadAllText(dataPath);
            return JsonUtility.FromJson<SaveData>(json);
        }

        public void Save(int slotId, SaveData data)
        {
            string directoryPath = GetDirectoryPath();
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            string dataPath = GetDataPath(slotId);
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(dataPath, json);
        }

        private string GetDataPath(int slotId)
        {
            return Path.Combine(GetDirectoryPath(), string.Format(FileNameFormat, slotId));
        }

        private string GetDirectoryPath()
        {
            return Path.Combine(Application.persistentDataPath, SaveDirectoryName);
        }
    }
}