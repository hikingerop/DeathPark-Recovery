namespace System.Runtime.CompilerServices;

[AttributeUsage(71)]
[ComVisible(True)]
[Token(Token = "0x200047D")]
public class CompilationRelaxationsAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011E8")]
	private int m_relaxations; //Field offset: 0x10

	[Token(Token = "0x1700040B")]
	public int CompilationRelaxations
	{
		[Address(RVA = "0x11DCFF8", Offset = "0x11DCFF8", Length = "0x8")]
		[Token(Token = "0x600208F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DCFA8", Offset = "0x11DCFA8", Length = "0x28")]
	[Token(Token = "0x600208D")]
	public CompilationRelaxationsAttribute(int relaxations) { }

	[Address(RVA = "0x11DCFD0", Offset = "0x11DCFD0", Length = "0x28")]
	[Token(Token = "0x600208E")]
	public CompilationRelaxationsAttribute(CompilationRelaxations relaxations) { }

	[Address(RVA = "0x11DCFF8", Offset = "0x11DCFF8", Length = "0x8")]
	[Token(Token = "0x600208F")]
	public int get_CompilationRelaxations() { }

}

