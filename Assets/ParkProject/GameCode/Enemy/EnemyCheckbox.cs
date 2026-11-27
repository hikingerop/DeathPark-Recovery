// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EnemyCheckbox.txt.
using UnityEngine;
using UnityEngine.UI;

public class EnemyCheckbox : MonoBehaviour
{
    private Toggle _checkbox;

    // VA 0xE4CB58
    private void Start()
    {
        _checkbox = GetComponent<Toggle>();
        _checkbox.onValueChanged.AddListener(OnValueChanged);
    }

    // VA 0xE4CC30
    private void OnValueChanged(bool value)
    {
        SettingsManager.Instance.ClownActive = value;
        EventManager.Instance.SendEvent(EventsNames.Game.CHANGE_ACTIVE_ENEMY, value);
    }
}
