namespace System.Runtime.Remoting.Metadata;

[ComVisible(True)]
[Token(Token = "0x2000371")]
public class SoapAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DDD")]
	private bool _useAttribute; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DDE")]
	protected string ProtXmlNamespace; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DDF")]
	protected object ReflectInfo; //Field offset: 0x20

	[Token(Token = "0x17000315")]
	public override bool UseAttribute
	{
		[Address(RVA = "0x11A9400", Offset = "0x11A9400", Length = "0x8")]
		[Token(Token = "0x6001B86")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000316")]
	public override string XmlNamespace
	{
		[Address(RVA = "0x11A9408", Offset = "0x11A9408", Length = "0x8")]
		[Token(Token = "0x6001B87")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A93F8", Offset = "0x11A93F8", Length = "0x8")]
	[Token(Token = "0x6001B85")]
	public SoapAttribute() { }

	[Address(RVA = "0x11A9400", Offset = "0x11A9400", Length = "0x8")]
	[Token(Token = "0x6001B86")]
	public override bool get_UseAttribute() { }

	[Address(RVA = "0x11A9408", Offset = "0x11A9408", Length = "0x8")]
	[Token(Token = "0x6001B87")]
	public override string get_XmlNamespace() { }

	[Address(RVA = "0x11A9410", Offset = "0x11A9410", Length = "0x8")]
	[Token(Token = "0x6001B88")]
	internal override void SetReflectionObject(object reflectionObject) { }

}

