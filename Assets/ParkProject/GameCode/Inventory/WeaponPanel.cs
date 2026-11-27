// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/WeaponPanel.txt. Delegate targets read from the disassembly.
using System.Linq;
using UnityEngine;

public class WeaponPanel : MonoBehaviour
{
    private bool _isQuitting;

    public WeaponButton[] weaponButtons;

    // VA 0xE5B778
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE5B784
    private void OnEnable()
    {
        EventManager.Instance.StartListening<bool>(EventsNames.Player.ACTIVE, OnActivePanel);
        EventManager.Instance.StartListening<bool>(EventsNames.UI.VISIBLE_ATTACK_BUTTON, OnVisibleAttackButton);
        EventManager.Instance.StartListening<bool>(EventsNames.UI.VISIBLE_WEAPON_PANEL, OnVisiblePanel);
        EventManager.Instance.StartListening(EventsNames.Player.TAKE_FIREWORK, UpdatePanel);
    }

    // VA 0xE5BAA0
    private void OnDisable()
    {
        if (_isQuitting)
        {
            return;
        }
        EventManager.Instance.StopListening<bool>(EventsNames.Player.ACTIVE, OnActivePanel);
        EventManager.Instance.StopListening<bool>(EventsNames.UI.VISIBLE_ATTACK_BUTTON, OnVisibleAttackButton);
        EventManager.Instance.StopListening<bool>(EventsNames.UI.VISIBLE_WEAPON_PANEL, OnVisiblePanel);
        EventManager.Instance.StopListening(EventsNames.Player.TAKE_FIREWORK, UpdatePanel);
    }

    // VA 0xE5BDDC
    private void OnActivePanel(bool isActive)
    {
        if (isActive)
        {
            UpdatePanel();
        }
    }

    // VA 0xE5BDE8 (closure <>c__DisplayClass8_0, lambdas <>c.<UpdatePanel>b__8_0 VA 0xE5C708: x => x.WeaponType,
    // b__1 VA 0xE5C71C: x => x.weaponType == weaponType; GeneralProgressManager.GetWeapons() and
    // PlayerManager.GetPlayer() inlined)
    private void UpdatePanel()
    {
        SetActiveButtons(false);
        if (ProgressManager.Instance.PlayerInfo.FinalBattleStart)
        {
            return;
        }
        if (GameManager.Instance.Level.CurrentLevel != null && GameManager.Instance.Level.CurrentLevel.Level == LevelInfo.Labyrinth)
        {
            return;
        }
        if (GameManager.Instance.Player.GetPlayer().Weapon != null)
        {
            return;
        }
        foreach (WeaponType weaponType in GeneralProgressManager.Instance.GetWeapons().Select(x => x.WeaponType))
        {
            WeaponButton button = weaponButtons.FirstOrDefault(x => x.weaponType == weaponType);
            if (button != null)
            {
                button.gameObject.SetActive(true);
                button.SetShellsCount(GeneralProgressManager.Instance.GetShellsCount(weaponType));
            }
        }
    }

    // VA 0xE5C450
    private void OnVisibleAttackButton(bool isVisible)
    {
        if (isVisible)
        {
            SetActiveButtons(false);
            return;
        }
        UpdatePanel();
    }

    // VA 0xE5C460
    private void SetActiveButtons(bool isActive)
    {
        foreach (WeaponButton button in weaponButtons)
        {
            button.gameObject.SetActive(isActive);
        }
    }

    // VA 0xE5C4DC
    private void OnVisiblePanel(bool isVisible)
    {
        if (isVisible)
        {
            UpdatePanel();
            return;
        }
        SetActiveButtons(false);
    }
}
