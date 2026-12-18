namespace UnityEngine;

[Token(Token = "0x200000E")]
public class AndroidJavaClass : AndroidJavaObject
{

	[Address(RVA = "0x19E02C8", Offset = "0x19E02C8", Length = "0xF0")]
	[Token(Token = "0x60001F9")]
	private void _AndroidJavaClass(string className) { }

	[Address(RVA = "0x19DC750", Offset = "0x19DC750", Length = "0x2C")]
	[Token(Token = "0x60001F8")]
	public AndroidJavaClass(string className) { }

	[Address(RVA = "0x19DFD38", Offset = "0x19DFD38", Length = "0xB4")]
	[Token(Token = "0x60001FA")]
	internal AndroidJavaClass(IntPtr jclass) { }

}

