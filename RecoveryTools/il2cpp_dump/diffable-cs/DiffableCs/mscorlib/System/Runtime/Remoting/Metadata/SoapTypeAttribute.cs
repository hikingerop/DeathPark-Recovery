namespace System.Runtime.Remoting.Metadata;

[AttributeUsage(1052)]
[ComVisible(True)]
[Token(Token = "0x2000375")]
public sealed class SoapTypeAttribute : SoapAttribute
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DE8")]
	private bool _useAttribute; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000DE9")]
	private string _xmlElementName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000DEA")]
	private string _xmlNamespace; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000DEB")]
	private string _xmlTypeName; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000DEC")]
	private string _xmlTypeNamespace; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000DED")]
	private bool _isType; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x4000DEE")]
	private bool _isElement; //Field offset: 0x51

	[Token(Token = "0x1700031F")]
	internal bool IsInteropXmlElement
	{
		[Address(RVA = "0x11A96E8", Offset = "0x11A96E8", Length = "0x8")]
		[Token(Token = "0x6001B98")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000320")]
	internal bool IsInteropXmlType
	{
		[Address(RVA = "0x11A96F0", Offset = "0x11A96F0", Length = "0x8")]
		[Token(Token = "0x6001B99")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700031A")]
	public virtual bool UseAttribute
	{
		[Address(RVA = "0x11A96C0", Offset = "0x11A96C0", Length = "0x8")]
		[Token(Token = "0x6001B93")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031B")]
	public string XmlElementName
	{
		[Address(RVA = "0x11A96C8", Offset = "0x11A96C8", Length = "0x8")]
		[Token(Token = "0x6001B94")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031C")]
	public virtual string XmlNamespace
	{
		[Address(RVA = "0x11A96D0", Offset = "0x11A96D0", Length = "0x8")]
		[Token(Token = "0x6001B95")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031D")]
	public string XmlTypeName
	{
		[Address(RVA = "0x11A96D8", Offset = "0x11A96D8", Length = "0x8")]
		[Token(Token = "0x6001B96")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031E")]
	public string XmlTypeNamespace
	{
		[Address(RVA = "0x11A96E0", Offset = "0x11A96E0", Length = "0x8")]
		[Token(Token = "0x6001B97")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A96B8", Offset = "0x11A96B8", Length = "0x8")]
	[Token(Token = "0x6001B92")]
	public SoapTypeAttribute() { }

	[Address(RVA = "0x11A96E8", Offset = "0x11A96E8", Length = "0x8")]
	[Token(Token = "0x6001B98")]
	internal bool get_IsInteropXmlElement() { }

	[Address(RVA = "0x11A96F0", Offset = "0x11A96F0", Length = "0x8")]
	[Token(Token = "0x6001B99")]
	internal bool get_IsInteropXmlType() { }

	[Address(RVA = "0x11A96C0", Offset = "0x11A96C0", Length = "0x8")]
	[Token(Token = "0x6001B93")]
	public virtual bool get_UseAttribute() { }

	[Address(RVA = "0x11A96C8", Offset = "0x11A96C8", Length = "0x8")]
	[Token(Token = "0x6001B94")]
	public string get_XmlElementName() { }

	[Address(RVA = "0x11A96D0", Offset = "0x11A96D0", Length = "0x8")]
	[Token(Token = "0x6001B95")]
	public virtual string get_XmlNamespace() { }

	[Address(RVA = "0x11A96D8", Offset = "0x11A96D8", Length = "0x8")]
	[Token(Token = "0x6001B96")]
	public string get_XmlTypeName() { }

	[Address(RVA = "0x11A96E0", Offset = "0x11A96E0", Length = "0x8")]
	[Token(Token = "0x6001B97")]
	public string get_XmlTypeNamespace() { }

	[Address(RVA = "0x11A96F8", Offset = "0x11A96F8", Length = "0x200")]
	[Token(Token = "0x6001B9A")]
	internal virtual void SetReflectionObject(object reflectionObject) { }

}

