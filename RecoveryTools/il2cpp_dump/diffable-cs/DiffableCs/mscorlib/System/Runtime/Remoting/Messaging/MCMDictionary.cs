namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000396")]
internal class MCMDictionary : MessageDictionary
{
	[Token(Token = "0x4000E3A")]
	public static String[] InternalKeys; //Field offset: 0x0

	[Address(RVA = "0x11B2464", Offset = "0x11B2464", Length = "0x14C")]
	[Token(Token = "0x6001C4C")]
	private static MCMDictionary() { }

	[Address(RVA = "0x11B20F4", Offset = "0x11B20F4", Length = "0x7C")]
	[Token(Token = "0x6001C4B")]
	public MCMDictionary(IMethodMessage message) { }

}

