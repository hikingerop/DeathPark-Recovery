namespace UnityEngine.Rendering;

[Token(Token = "0x2000157")]
internal class DebugDisplaySettingsRenderGraph : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
{
	[DisplayInfo(name = "Render Graph", order = 10)]
	[Token(Token = "0x2000158")]
	private class SettingsPanel : DebugDisplaySettingsPanel
	{

		[Token(Token = "0x1700013B")]
		public virtual string PanelName
		{
			[Address(RVA = "0x192F550", Offset = "0x192F550", Length = "0x40")]
			[Token(Token = "0x6000A8F")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x192EEF4", Offset = "0x192EEF4", Length = "0x44C")]
		[Token(Token = "0x6000A90")]
		public SettingsPanel(DebugDisplaySettingsRenderGraph _) { }

		[Address(RVA = "0x192F550", Offset = "0x192F550", Length = "0x40")]
		[Token(Token = "0x6000A8F")]
		public virtual string get_PanelName() { }

	}


	[Token(Token = "0x1700013A")]
	public override bool AreAnySettingsActive
	{
		[Address(RVA = "0x192F340", Offset = "0x192F340", Length = "0x210")]
		[Token(Token = "0x6000A8E")]
		 get { } //Length: 528
	}

	[Address(RVA = "0x192EC84", Offset = "0x192EC84", Length = "0x220")]
	[Token(Token = "0x6000A8C")]
	public DebugDisplaySettingsRenderGraph() { }

	[Address(RVA = "0x192F340", Offset = "0x192F340", Length = "0x210")]
	[Token(Token = "0x6000A8E")]
	public override bool get_AreAnySettingsActive() { }

	[Address(RVA = "0x192EEA4", Offset = "0x192EEA4", Length = "0x50")]
	[Token(Token = "0x6000A8D")]
	private override IDebugDisplaySettingsPanelDisposable UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel() { }

}

