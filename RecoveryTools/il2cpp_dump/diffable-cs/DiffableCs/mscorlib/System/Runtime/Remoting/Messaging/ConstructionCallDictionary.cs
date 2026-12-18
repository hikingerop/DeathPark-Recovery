namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000388")]
internal class ConstructionCallDictionary : MessageDictionary
{
	[Token(Token = "0x4000E2C")]
	public static String[] InternalKeys; //Field offset: 0x0

	[Address(RVA = "0x11B0B10", Offset = "0x11B0B10", Length = "0x200")]
	[Token(Token = "0x6001C07")]
	private static ConstructionCallDictionary() { }

	[Address(RVA = "0x11AED90", Offset = "0x11AED90", Length = "0x7C")]
	[Token(Token = "0x6001C04")]
	public ConstructionCallDictionary(IConstructionCallMessage message) { }

	[Address(RVA = "0x11AFC98", Offset = "0x11AFC98", Length = "0x3C4")]
	[Token(Token = "0x6001C05")]
	protected virtual object GetMethodProperty(string key) { }

	[Address(RVA = "0x11B05D4", Offset = "0x11B05D4", Length = "0x268")]
	[Token(Token = "0x6001C06")]
	protected virtual void SetMethodProperty(string key, object value) { }

}

