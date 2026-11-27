// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/Gold.txt (ProgressManager.GetGoldObject/AddGoldObject inlined where noted).
using UnityEngine;

public class Gold : MonoBehaviour, IInteractiveItem, IInteractable
{
    private bool _isQuitting;

    public int amount;

    // VA 0xE31D64
    private void Start()
    {
        ProgressInfo info = ProgressManager.Instance.GetGoldObject(gameObject.name);
        if (info != null && info.Taken)
        {
            gameObject.SetActive(false);
        }
    }

    // VA 0xE31E50
    private void OnApplicationQuit()
    {
        _isQuitting = true;
    }

    // VA 0xE31E5C
    private void OnEnable()
    {
        GameManager.Instance.Gold.OnActivatedGoldsChanged += ActivatedGoldsChanged;
    }

    // VA 0xE31F40
    private void OnDisable()
    {
        if (!_isQuitting)
        {
            GameManager.Instance.Gold.OnActivatedGoldsChanged -= ActivatedGoldsChanged;
        }
    }

    // VA 0xE3202C
    public void Operate()
    {
        ProgressManager.Instance.AddGoldObject(gameObject.name, new ProgressInfo { Taken = true });
        GeneralProgressManager.Instance.AddCoins(amount);
        gameObject.SetActive(false);
        EventManager.Instance.SendEvent(EventsNames.Player.TAKE_GOLD, amount);
    }

    // VA 0xE32290
    private void ActivatedGoldsChanged()
    {
        if (ProgressManager.Instance.ActivatedGolds.ContainsKey(gameObject.name))
        {
            amount = ProgressManager.Instance.ActivatedGolds[gameObject.name];
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
