namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Delegate (4096), AllowMultiple = False, Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x200041B")]
public sealed class UnmanagedFunctionPointerAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001100")]
	private CallingConvention m_callingConvention; //Field offset: 0x10

	[Address(RVA = "0x11D7974", Offset = "0x11D7974", Length = "0x28")]
	[Token(Token = "0x6001F78")]
	public UnmanagedFunctionPointerAttribute(CallingConvention callingConvention) { }

}

