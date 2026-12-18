namespace UnityEngine.Rendering;

[Token(Token = "0x2000121")]
internal struct ProbeDilationSettings
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000541")]
	public bool enableDilation; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000542")]
	public float dilationDistance; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000543")]
	public float dilationValidityThreshold; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000544")]
	public int dilationIterations; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000545")]
	public bool squaredDistWeighting; //Field offset: 0x10

	[Address(RVA = "0x191D450", Offset = "0x191D450", Length = "0x20")]
	[Token(Token = "0x6000990")]
	internal void SetDefaults() { }

	[Address(RVA = "0x191D470", Offset = "0x191D470", Length = "0x4")]
	[Token(Token = "0x6000991")]
	internal void UpgradeFromTo(SettingsVersion from, SettingsVersion to) { }

}

