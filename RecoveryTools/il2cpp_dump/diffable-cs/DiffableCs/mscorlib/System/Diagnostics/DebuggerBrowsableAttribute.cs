namespace System.Diagnostics;

[AttributeUsage(384, AllowMultiple = False)]
[ComVisible(True)]
[Token(Token = "0x200055D")]
public sealed class DebuggerBrowsableAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016BE")]
	private DebuggerBrowsableState state; //Field offset: 0x10

	[Address(RVA = "0x124288C", Offset = "0x124288C", Length = "0x78")]
	[Token(Token = "0x600280E")]
	public DebuggerBrowsableAttribute(DebuggerBrowsableState state) { }

}

