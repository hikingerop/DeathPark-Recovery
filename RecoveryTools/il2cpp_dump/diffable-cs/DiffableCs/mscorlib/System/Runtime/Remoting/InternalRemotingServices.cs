namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000325")]
public class InternalRemotingServices
{
	[Token(Token = "0x4000D38")]
	private static Hashtable _soapAttributes; //Field offset: 0x0

	[Address(RVA = "0x118D2CC", Offset = "0x118D2CC", Length = "0x70")]
	[Token(Token = "0x60019EB")]
	private static InternalRemotingServices() { }

	[Address(RVA = "0x118CDC4", Offset = "0x118CDC4", Length = "0x508")]
	[Token(Token = "0x60019EA")]
	public static SoapAttribute GetCachedSoapAttribute(object reflectionObject) { }

}

