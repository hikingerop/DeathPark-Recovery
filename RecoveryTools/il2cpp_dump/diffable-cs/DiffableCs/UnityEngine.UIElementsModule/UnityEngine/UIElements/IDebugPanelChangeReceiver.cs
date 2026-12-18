namespace UnityEngine.UIElements;

[Token(Token = "0x200028E")]
public interface IDebugPanelChangeReceiver
{

	[Token(Token = "0x6001170")]
	public void OnVisualElementChange(VisualElement element, VersionChangeType changeType) { }

}

