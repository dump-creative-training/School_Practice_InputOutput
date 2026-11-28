namespace Prac
{
    public class SaveDataManager
    {
        public static SaveDataManager Instance { get; } = new();
        private SaveDataManager() { }

        public SaveData Load(int slotId)
        {
            return new SaveData();
        }
        public void Save(int slotId, SaveData data)
        {

        }
    }
}