namespace UnityEngine.Rendering;

[Token(Token = "0x2000072")]
public class DebugDisplaySettingsUI : IDebugData
{
	[CompilerGenerated]
	[Token(Token = "0x2000073")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400015F")]
		public DebugManager debugManager; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000160")]
		public List<IDebugDisplaySettingsPanelDisposable> panels; //Field offset: 0x18

		[Address(RVA = "0x18E7BE4", Offset = "0x18E7BE4", Length = "0x8")]
		[Token(Token = "0x6000525")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x18E7C70", Offset = "0x18E7C70", Length = "0x2C4")]
		[Token(Token = "0x6000526")]
		internal void <RegisterDebug>b__0(IDebugDisplaySettingsData data) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400015D")]
	private IEnumerable<IDebugDisplaySettingsPanelDisposable> m_DisposablePanels; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400015E")]
	private IDebugDisplaySettings m_Settings; //Field offset: 0x18

	[Address(RVA = "0x18E7C68", Offset = "0x18E7C68", Length = "0x8")]
	[Token(Token = "0x6000524")]
	public DebugDisplaySettingsUI() { }

	[Address(RVA = "0x18E7BEC", Offset = "0x18E7BEC", Length = "0x7C")]
	[Token(Token = "0x6000523")]
	public override Action GetReset() { }

	[Address(RVA = "0x18E799C", Offset = "0x18E799C", Length = "0x248")]
	[Token(Token = "0x6000521")]
	public void RegisterDebug(IDebugDisplaySettings settings) { }

	[Address(RVA = "0x18E73F0", Offset = "0x18E73F0", Length = "0xF8")]
	[Token(Token = "0x6000520")]
	private void Reset() { }

	[Address(RVA = "0x18E74E8", Offset = "0x18E74E8", Length = "0x4B4")]
	[Token(Token = "0x6000522")]
	public void UnregisterDebug() { }

}

