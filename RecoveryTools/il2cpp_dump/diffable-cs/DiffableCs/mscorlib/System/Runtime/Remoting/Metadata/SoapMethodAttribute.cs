namespace System.Runtime.Remoting.Metadata;

[AttributeUsage(AttributeTargets::Method (64))]
[ComVisible(True)]
[Token(Token = "0x2000373")]
public sealed class SoapMethodAttribute : SoapAttribute
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DE2")]
	private string _responseElement; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DE3")]
	private string _responseNamespace; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000DE4")]
	private string _returnElement; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000DE5")]
	private string _soapAction; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000DE6")]
	private bool _useAttribute; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000DE7")]
	private string _namespace; //Field offset: 0x50

	[Token(Token = "0x17000318")]
	public virtual bool UseAttribute
	{
		[Address(RVA = "0x11A94DC", Offset = "0x11A94DC", Length = "0x8")]
		[Token(Token = "0x6001B8E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000319")]
	public virtual string XmlNamespace
	{
		[Address(RVA = "0x11A94E4", Offset = "0x11A94E4", Length = "0x8")]
		[Token(Token = "0x6001B8F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A94D4", Offset = "0x11A94D4", Length = "0x8")]
	[Token(Token = "0x6001B8D")]
	public SoapMethodAttribute() { }

	[Address(RVA = "0x11A94DC", Offset = "0x11A94DC", Length = "0x8")]
	[Token(Token = "0x6001B8E")]
	public virtual bool get_UseAttribute() { }

	[Address(RVA = "0x11A94E4", Offset = "0x11A94E4", Length = "0x8")]
	[Token(Token = "0x6001B8F")]
	public virtual string get_XmlNamespace() { }

	[Address(RVA = "0x11A94EC", Offset = "0x11A94EC", Length = "0x1C4")]
	[Token(Token = "0x6001B90")]
	internal virtual void SetReflectionObject(object reflectionObject) { }

}

