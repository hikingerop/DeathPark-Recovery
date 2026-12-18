// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/MessageManager.txt. "VA" = virtual address in libil2cpp.so.
using Lean.Localization;

public class MessageManager
{
    public static MessageManager Instance
    {
        // VA 0xE6CD30
        get;
    } = new MessageManager(); // .cctor VA 0xE6D010

    // .ctor VA 0xE6D000: 2.5f
    private float _defaultDuration = 2.5f;

    // VA 0xE534A0
    public string GetMessageByPhraseName(string phraseName)
    {
        return LeanLocalization.GetTranslationText(phraseName, null);
    }

    // VA 0xE6CD88
    public void ShowMessageWithDuration(string phraseName, float duration)
    {
        MessageInfo info = new MessageInfo();
        info.Message = GetMessageByPhraseName(phraseName);
        info.Duration = duration;
        EventManager.Instance.SendEvent(EventsNames.UI.SHOW_MESSAGE_WITH_DURATION, info);
    }

    // VA 0xE543A4
    public void ShowMessageWithDuration(string phraseName)
    {
        ShowMessageWithDuration(phraseName, _defaultDuration);
    }

    // VA 0xE6CEC4
    public void ShowBigMessageWithDuration(string phraseName, float duration)
    {
        MessageInfo info = new MessageInfo();
        info.Message = GetMessageByPhraseName(phraseName);
        info.Duration = duration;
        EventManager.Instance.SendEvent(EventsNames.UI.SHOW_BIG_MESSAGE_WITH_DURATION, info);
    }

    // VA 0xE55D04
    public void ShowMessage(string phraseName)
    {
        EventManager.Instance.SendEvent(EventsNames.UI.SHOW_MESSAGE, GetMessageByPhraseName(phraseName));
    }

    // VA 0xE55C34
    public void HideMessage()
    {
        EventManager.Instance.SendEvent(EventsNames.UI.HIDE_MESSAGE);
    }
}
