namespace System.Diagnostics;

[AttributeUsage(13, AllowMultiple = True)]
[ComVisible(True)]
[Token(Token = "0x200055E")]
public sealed class DebuggerTypeProxyAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016BF")]
	private string typeName; //Field offset: 0x10

	[Address(RVA = "0x1242904", Offset = "0x1242904", Length = "0xB8")]
	[Token(Token = "0x600280F")]
	public DebuggerTypeProxyAttribute(Type type) { }

}

