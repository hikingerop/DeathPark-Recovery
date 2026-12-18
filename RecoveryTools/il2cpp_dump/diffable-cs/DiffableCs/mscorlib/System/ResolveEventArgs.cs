namespace System;

[Token(Token = "0x2000100")]
public class ResolveEventArgs : EventArgs
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000397")]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000398")]
	private readonly Assembly <RequestingAssembly>k__BackingField; //Field offset: 0x18

	[Address(RVA = "0x12A9118", Offset = "0x12A9118", Length = "0x6C")]
	[Token(Token = "0x6000935")]
	public ResolveEventArgs(string name) { }

	[Address(RVA = "0x12A9184", Offset = "0x12A9184", Length = "0x70")]
	[Token(Token = "0x6000936")]
	public ResolveEventArgs(string name, Assembly requestingAssembly) { }

}

