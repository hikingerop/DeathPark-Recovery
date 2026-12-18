namespace System;

[Token(Token = "0x2000133")]
public sealed class ConsoleCancelEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003FA")]
	private readonly ConsoleSpecialKey _type; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003FB")]
	private bool <Cancel>k__BackingField; //Field offset: 0x14

	[Token(Token = "0x170000FF")]
	public bool Cancel
	{
		[Address(RVA = "0x12B78E4", Offset = "0x12B78E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BC2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12B7878", Offset = "0x12B7878", Length = "0x6C")]
	[Token(Token = "0x6000BC1")]
	internal ConsoleCancelEventArgs(ConsoleSpecialKey type) { }

	[Address(RVA = "0x12B78EC", Offset = "0x12B78EC", Length = "0x38")]
	[Token(Token = "0x6000BC3")]
	internal ConsoleCancelEventArgs() { }

	[Address(RVA = "0x12B78E4", Offset = "0x12B78E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BC2")]
	public bool get_Cancel() { }

}

