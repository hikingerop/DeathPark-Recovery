namespace UnityEngine.Rendering;

[Token(Token = "0x20000CC")]
public interface IDebugDisplaySettingsData : IDebugDisplaySettingsQuery
{

	[Token(Token = "0x60006DA")]
	public IDebugDisplaySettingsPanelDisposable CreatePanel() { }

}

