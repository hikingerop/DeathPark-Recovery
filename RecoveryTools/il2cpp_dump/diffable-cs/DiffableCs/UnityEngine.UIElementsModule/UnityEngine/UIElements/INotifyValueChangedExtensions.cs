namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x20000DE")]
public static class INotifyValueChangedExtensions
{

	[Address(RVA = "0xF2A838", Offset = "0xF2A838", Length = "0xA4")]
	[Extension]
	[Token(Token = "0x60006BB")]
	public static bool RegisterValueChangedCallback(INotifyValueChanged<T> control, EventCallback<ChangeEvent`1<T>> callback) { }

	[Address(RVA = "0xF2A8DC", Offset = "0xF2A8DC", Length = "0xA4")]
	[Extension]
	[Token(Token = "0x60006BC")]
	public static bool UnregisterValueChangedCallback(INotifyValueChanged<T> control, EventCallback<ChangeEvent`1<T>> callback) { }

}

