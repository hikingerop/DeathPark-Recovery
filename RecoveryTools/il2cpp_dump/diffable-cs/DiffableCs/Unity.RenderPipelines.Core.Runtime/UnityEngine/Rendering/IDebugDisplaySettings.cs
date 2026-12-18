namespace UnityEngine.Rendering;

[Token(Token = "0x20000CB")]
public interface IDebugDisplaySettings
{

	[Address(RVA = "0x18F9068", Offset = "0x18F9068", Length = "0x8")]
	[Token(Token = "0x60006D9")]
	public IDebugDisplaySettingsData Add(IDebugDisplaySettingsData newData) { }

	[Token(Token = "0x60006D8")]
	public void ForEach(Action<IDebugDisplaySettingsData> onExecute) { }

	[Token(Token = "0x60006D7")]
	public void Reset() { }

}

