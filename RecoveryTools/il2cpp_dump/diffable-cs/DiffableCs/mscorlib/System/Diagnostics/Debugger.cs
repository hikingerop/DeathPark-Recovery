namespace System.Diagnostics;

[ComVisible(True)]
[Token(Token = "0x2000560")]
public sealed class Debugger
{
	[Token(Token = "0x40016C3")]
	public static readonly string DefaultCategory; //Field offset: 0x0

	[Address(RVA = "0x1242A3C", Offset = "0x1242A3C", Length = "0x60")]
	[Token(Token = "0x6002814")]
	private static Debugger() { }

	[Address(RVA = "0x1242A38", Offset = "0x1242A38", Length = "0x4")]
	[Token(Token = "0x6002813")]
	public static void NotifyOfCrossThreadDependency() { }

}

