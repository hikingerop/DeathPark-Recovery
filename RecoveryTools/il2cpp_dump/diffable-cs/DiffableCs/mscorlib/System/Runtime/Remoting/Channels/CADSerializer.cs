namespace System.Runtime.Remoting.Channels;

[Token(Token = "0x200035E")]
internal class CADSerializer
{

	[Address(RVA = "0x11A78C4", Offset = "0x11A78C4", Length = "0x38")]
	[Token(Token = "0x6001B56")]
	internal static IMessage DeserializeMessage(MemoryStream mem, IMethodCallMessage msg) { }

	[Address(RVA = "0x11A7C68", Offset = "0x11A7C68", Length = "0x88")]
	[Token(Token = "0x6001B5A")]
	internal static object DeserializeObject(MemoryStream mem) { }

	[Address(RVA = "0x118D590", Offset = "0x118D590", Length = "0x9C")]
	[Token(Token = "0x6001B58")]
	internal static object DeserializeObjectSafe(Byte[] mem) { }

	[Address(RVA = "0x11A7368", Offset = "0x11A7368", Length = "0xEC")]
	[Token(Token = "0x6001B57")]
	internal static MemoryStream SerializeMessage(IMessage msg) { }

	[Address(RVA = "0x118D6A0", Offset = "0x118D6A0", Length = "0xEC")]
	[Token(Token = "0x6001B59")]
	internal static MemoryStream SerializeObject(object obj) { }

}

