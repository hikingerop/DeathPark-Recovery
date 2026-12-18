namespace UnityEngine.Rendering;

[Token(Token = "0x2000070")]
public class DebugDisplaySettingsStats : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
{
	[DisplayInfo(name = "Display Stats", order = -2147483648)]
	[Token(Token = "0x2000071")]
	private class StatsPanel : DebugDisplaySettingsPanel
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400015C")]
		private readonly DebugDisplaySettingsStats<TProfileId> m_Data; //Field offset: 0x0

		[Token(Token = "0x17000050")]
		public virtual Flags Flags
		{
			[Address(RVA = "0x105D2F0", Offset = "0x105D2F0", Length = "0x8")]
			[Token(Token = "0x600051D")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x105D2F8", Offset = "0x105D2F8", Length = "0x230")]
		[Token(Token = "0x600051E")]
		public StatsPanel(DebugDisplaySettingsStats<TProfileId> displaySettingsStats) { }

		[Address(RVA = "0x105D528", Offset = "0x105D528", Length = "0x38")]
		[Token(Token = "0x600051F")]
		public virtual void Dispose() { }

		[Address(RVA = "0x105D2F0", Offset = "0x105D2F0", Length = "0x8")]
		[Token(Token = "0x600051D")]
		public virtual Flags get_Flags() { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400015B")]
	private readonly DebugDisplayStats<TProfileId> <debugDisplayStats>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700004F")]
	public override bool AreAnySettingsActive
	{
		[Address(RVA = "0xFB87C0", Offset = "0xFB87C0", Length = "0x8")]
		[Token(Token = "0x600051B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public DebugDisplayStats<TProfileId> debugDisplayStats
	{
		[Address(RVA = "0xFB8790", Offset = "0xFB8790", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000519")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xFB8798", Offset = "0xFB8798", Length = "0x28")]
	[Token(Token = "0x600051A")]
	public DebugDisplaySettingsStats`1(DebugDisplayStats<TProfileId> debugDisplayStats) { }

	[Address(RVA = "0xFB87C8", Offset = "0xFB87C8", Length = "0x64")]
	[Token(Token = "0x600051C")]
	public override IDebugDisplaySettingsPanelDisposable CreatePanel() { }

	[Address(RVA = "0xFB87C0", Offset = "0xFB87C0", Length = "0x8")]
	[Token(Token = "0x600051B")]
	public override bool get_AreAnySettingsActive() { }

	[Address(RVA = "0xFB8790", Offset = "0xFB8790", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000519")]
	public DebugDisplayStats<TProfileId> get_debugDisplayStats() { }

}

