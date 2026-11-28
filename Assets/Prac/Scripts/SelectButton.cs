using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Prac
{
    public class SelectButton : MonoBehaviour
    {
        public Action<int> OnSelect;

        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private Button button;
        [SerializeField] private int slotId;

        public void Initialize()
        {
            if (text != null)
            {
                text.SetText($"Slot{slotId}");
            }

            if (button != null)
            {
                button.onClick.AddListener(() => OnSelect?.Invoke(slotId));
            }
        }

    }
}