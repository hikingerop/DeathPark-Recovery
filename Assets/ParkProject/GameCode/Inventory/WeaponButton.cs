// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/WeaponButton.txt.
using Events.EventsParams.Game;
using MoreMountains.NiceVibrations;
using UnityEngine;
using UnityEngine.UI;

public class WeaponButton : MonoBehaviour
{
    private Button _button;

    public WeaponType weaponType;

    public Text shellsCount;

    public bool isMeleeWeapon;

    // VA 0xE5B388
    private void Start()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnButtonClick);
    }

    // VA 0xE5B44C
    private void OnButtonClick()
    {
        EventManager.Instance.SendEvent(EventsNames.Player.SET_WEAPON, weaponType);
        EventManager.Instance.SendEvent(EventsNames.Game.VIBRATION, new HapticVibration(HapticTypes.LightImpact, 0f));
        if (!isMeleeWeapon)
        {
            EventManager.Instance.SendEvent(EventsNames.UI.VISIBLE_ATTACK_BUTTON, true);
        }
        else
        {
            EventManager.Instance.SendEvent(EventsNames.Player.ATTACK);
        }
    }

    // VA 0xE5B728
    public void SetShellsCount(int count)
    {
        shellsCount.text = count.ToString();
    }
}
