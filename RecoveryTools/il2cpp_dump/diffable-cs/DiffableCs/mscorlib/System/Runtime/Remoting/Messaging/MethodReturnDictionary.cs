namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200039A")]
internal class MethodReturnDictionary : MessageDictionary
{
	[Token(Token = "0x4000E51")]
	public static String[] InternalReturnKeys; //Field offset: 0x0
	[Token(Token = "0x4000E52")]
	public static String[] InternalExceptionKeys; //Field offset: 0x8

	[Address(RVA = "0x11B4E0C", Offset = "0x11B4E0C", Length = "0x19C")]
	[Token(Token = "0x6001C85")]
	private static MethodReturnDictionary() { }

	[Address(RVA = "0x11B47A0", Offset = "0x11B47A0", Length = "0x108")]
	[Token(Token = "0x6001C84")]
	public MethodReturnDictionary(IMethodReturnMessage message) { }

}

