using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Prac
{
    public class InputPanel : MonoBehaviour
    {
        [SerializeField] private TMP_InputField titleInputField;
        [SerializeField] private TMP_InputField messageInputField;
        [SerializeField] private Button closeButton;

        private TaskCompletionSource<bool> _hiddenTcs;

        public void Initialize()
        {
            gameObject.SetActive(false);
            if (!IsValid()) return;
            closeButton.onClick.AddListener(Close);
        }

        public async Task ShowAsync(SaveData saveData)
        {
            if (!IsValid()) return;
            gameObject.SetActive(true);
            UpdateView(saveData);
            _hiddenTcs = new TaskCompletionSource<bool>();
            await _hiddenTcs.Task;
            SyncData(saveData);
            gameObject.SetActive(false);
        }

        private void UpdateView(SaveData saveData)
        {
            titleInputField.text = saveData.Title;
            messageInputField.text = saveData.Message;
        }

        private void SyncData(SaveData saveData)
        {
            saveData.Title = titleInputField.text;
            saveData.Message = messageInputField.text;
        }

        private void Close()
        {
            _hiddenTcs?.TrySetResult(true);
            _hiddenTcs = null;
        }

        private bool IsValid()
        {
            return titleInputField != null && messageInputField != null && closeButton != null;
        }

        private void OnDestroy()
        {
            _hiddenTcs?.TrySetCanceled();
            _hiddenTcs = null;
        }
    }
}