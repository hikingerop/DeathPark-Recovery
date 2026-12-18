namespace System.Runtime.InteropServices;

[AttributeUsage(65, AllowMultiple = False)]
[ComVisible(False)]
[Token(Token = "0x200042B")]
public sealed class DefaultDllImportSearchPathsAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400116B")]
	internal DllImportSearchPath _paths; //Field offset: 0x10

	[Address(RVA = "0x11D7A8C", Offset = "0x11D7A8C", Length = "0x28")]
	[Token(Token = "0x6001F83")]
	public DefaultDllImportSearchPathsAttribute(DllImportSearchPath paths) { }

}

