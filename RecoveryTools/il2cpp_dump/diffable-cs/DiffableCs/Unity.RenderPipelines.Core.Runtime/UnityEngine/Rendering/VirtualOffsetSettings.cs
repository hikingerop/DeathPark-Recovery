namespace UnityEngine.Rendering;

[Token(Token = "0x2000122")]
internal struct VirtualOffsetSettings
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000546")]
	public bool useVirtualOffset; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Range(0, 0.95)]
	[Token(Token = "0x4000547")]
	public float validityThreshold; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Range(0, 1)]
	[Token(Token = "0x4000548")]
	public float outOfGeoOffset; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Range(0, 2)]
	[Token(Token = "0x4000549")]
	public float searchMultiplier; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Range(-0.05, 0)]
	[Token(Token = "0x400054A")]
	public float rayOriginBias; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400054B")]
	public LayerMask collisionMask; //Field offset: 0x14

	[Address(RVA = "0x191D474", Offset = "0x191D474", Length = "0x34")]
	[Token(Token = "0x6000992")]
	internal void SetDefaults() { }

	[Address(RVA = "0x191D4A8", Offset = "0x191D4A8", Length = "0x3C")]
	[Token(Token = "0x6000993")]
	internal void UpgradeFromTo(SettingsVersion from, SettingsVersion to) { }

}

