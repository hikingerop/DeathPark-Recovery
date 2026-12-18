namespace System.Runtime.Remoting.Metadata;

[AttributeUsage(AttributeTargets::Field (256))]
[ComVisible(True)]
[Token(Token = "0x2000372")]
public sealed class SoapFieldAttribute : SoapAttribute
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DE0")]
	private string _elementName; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DE1")]
	private bool _isElement; //Field offset: 0x30

	[Token(Token = "0x17000317")]
	public string XmlElementName
	{
		[Address(RVA = "0x11A9420", Offset = "0x11A9420", Length = "0x8")]
		[Token(Token = "0x6001B8A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A9418", Offset = "0x11A9418", Length = "0x8")]
	[Token(Token = "0x6001B89")]
	public SoapFieldAttribute() { }

	[Address(RVA = "0x11A9420", Offset = "0x11A9420", Length = "0x8")]
	[Token(Token = "0x6001B8A")]
	public string get_XmlElementName() { }

	[Address(RVA = "0x11A9428", Offset = "0x11A9428", Length = "0x8")]
	[Token(Token = "0x6001B8B")]
	public bool IsInteropXmlElement() { }

	[Address(RVA = "0x11A9430", Offset = "0x11A9430", Length = "0xA4")]
	[Token(Token = "0x6001B8C")]
	internal virtual void SetReflectionObject(object reflectionObject) { }

}

