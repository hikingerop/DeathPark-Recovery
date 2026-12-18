namespace System.Diagnostics;

[Token(Token = "0x20000BE")]
public abstract class Switch
{
	[Token(Token = "0x4000379")]
	private static List<WeakReference> switches; //Field offset: 0x0
	[Token(Token = "0x400037A")]
	private static int s_LastCollectionCount; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000375")]
	private readonly string description; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000376")]
	private readonly string displayName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000377")]
	private string switchValueString; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000378")]
	private string defaultValue; //Field offset: 0x28

	[Address(RVA = "0x16FEA68", Offset = "0x16FEA68", Length = "0x4B4")]
	[Token(Token = "0x6000479")]
	private static void _pruneCachedSwitches() { }

	[Address(RVA = "0x16FEF1C", Offset = "0x16FEF1C", Length = "0x8C")]
	[Token(Token = "0x600047A")]
	private static Switch() { }

	[Address(RVA = "0x16FE820", Offset = "0x16FE820", Length = "0x60")]
	[Token(Token = "0x6000477")]
	protected Switch(string displayName, string description) { }

	[Address(RVA = "0x16FE880", Offset = "0x16FE880", Length = "0x1E8")]
	[Token(Token = "0x6000478")]
	protected Switch(string displayName, string description, string defaultSwitchValue) { }

}

