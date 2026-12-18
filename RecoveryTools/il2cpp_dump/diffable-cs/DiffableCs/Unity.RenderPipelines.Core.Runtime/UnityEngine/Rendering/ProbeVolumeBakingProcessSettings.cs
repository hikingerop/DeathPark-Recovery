namespace UnityEngine.Rendering;

[Token(Token = "0x2000123")]
internal struct ProbeVolumeBakingProcessSettings
{
	[Token(Token = "0x2000124")]
	public enum SettingsVersion
	{
		Initial = 0,
		ThreadedVirtualOffset = 1,
		Max = 2,
		Current = 1,
	}

	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x400054C")]
	private SettingsVersion m_Version; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400054D")]
	public ProbeDilationSettings dilationSettings; //Field offset: 0x4
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400054E")]
	public VirtualOffsetSettings virtualOffsetSettings; //Field offset: 0x18

	[Token(Token = "0x17000117")]
	internal static ProbeVolumeBakingProcessSettings Default
	{
		[Address(RVA = "0x191D4E4", Offset = "0x191D4E4", Length = "0x5C")]
		[Token(Token = "0x6000994")]
		internal get { } //Length: 92
	}

	[Address(RVA = "0x191D590", Offset = "0x191D590", Length = "0x2C")]
	[Token(Token = "0x6000995")]
	internal ProbeVolumeBakingProcessSettings(ProbeDilationSettings dilationSettings, VirtualOffsetSettings virtualOffsetSettings) { }

	[Address(RVA = "0x191D4E4", Offset = "0x191D4E4", Length = "0x5C")]
	[Token(Token = "0x6000994")]
	internal static ProbeVolumeBakingProcessSettings get_Default() { }

	[Address(RVA = "0x191D540", Offset = "0x191D540", Length = "0x50")]
	[Token(Token = "0x6000996")]
	internal void SetDefaults() { }

	[Address(RVA = "0x191D5BC", Offset = "0x191D5BC", Length = "0x48")]
	[Token(Token = "0x6000997")]
	internal void Upgrade() { }

}

