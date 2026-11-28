using System.Threading.Tasks;
using UnityEngine;

namespace Prac
{
    public class InputOutputSceneController : MonoBehaviour
    {
        [SerializeField] private SelectButton[] selectButtons;
        [SerializeField] private InputPanel inputPanel;

        private void Start()
        {
            foreach (SelectButton button in selectButtons)
            {
                button.Initialize();
                button.OnSelect += slotId => _ = ShowSlotAsync(slotId);
            }

            if (inputPanel != null)
            {
                inputPanel.Initialize();
            }
        }

        private async Task ShowSlotAsync(int slotId)
        {
            SaveData saveData = SaveDataManager.Instance.Load(slotId);
            await inputPanel.ShowAsync(saveData);
            SaveDataManager.Instance.Save(slotId, saveData);
        }
    }
}