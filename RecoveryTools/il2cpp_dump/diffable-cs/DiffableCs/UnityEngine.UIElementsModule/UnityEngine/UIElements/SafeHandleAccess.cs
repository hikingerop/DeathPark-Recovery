namespace UnityEngine.UIElements;

[Token(Token = "0x200029E")]
internal struct SafeHandleAccess
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A7B")]
	private IntPtr m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1CC0888", Offset = "0x1CC0888", Length = "0x8")]
	[Token(Token = "0x600123E")]
	public SafeHandleAccess(IntPtr ptr) { }

	[Address(RVA = "0x1CC0890", Offset = "0x1CC0890", Length = "0x10")]
	[Token(Token = "0x600123F")]
	public bool IsNull() { }

	[Address(RVA = "0x1CC08A0", Offset = "0x1CC08A0", Length = "0x40")]
	[Token(Token = "0x6001240")]
	public static IntPtr op_Implicit(SafeHandleAccess a) { }

}

