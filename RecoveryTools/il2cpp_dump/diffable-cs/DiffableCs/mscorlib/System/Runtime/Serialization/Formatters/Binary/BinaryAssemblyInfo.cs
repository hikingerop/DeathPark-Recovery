namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003E5")]
internal sealed class BinaryAssemblyInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F62")]
	internal string assemblyString; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F63")]
	private Assembly assembly; //Field offset: 0x18

	[Address(RVA = "0x11C3D30", Offset = "0x11C3D30", Length = "0x28")]
	[Token(Token = "0x6001DE7")]
	internal BinaryAssemblyInfo(string assemblyString) { }

	[Address(RVA = "0x11C3D58", Offset = "0x11C3D58", Length = "0x2C")]
	[Token(Token = "0x6001DE8")]
	internal BinaryAssemblyInfo(string assemblyString, Assembly assembly) { }

	[Address(RVA = "0x11C3D84", Offset = "0x11C3D84", Length = "0x11C")]
	[Token(Token = "0x6001DE9")]
	internal Assembly GetAssembly() { }

}

