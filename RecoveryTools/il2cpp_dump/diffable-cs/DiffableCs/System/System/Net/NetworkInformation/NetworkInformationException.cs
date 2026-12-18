namespace System.Net.NetworkInformation;

[Token(Token = "0x2000289")]
public class NetworkInformationException : Win32Exception
{

	[Address(RVA = "0x16C1DB8", Offset = "0x16C1DB8", Length = "0x64")]
	[Token(Token = "0x60010CA")]
	public NetworkInformationException() { }

	[Address(RVA = "0x16C1E1C", Offset = "0x16C1E1C", Length = "0x8")]
	[Token(Token = "0x60010CB")]
	protected NetworkInformationException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

