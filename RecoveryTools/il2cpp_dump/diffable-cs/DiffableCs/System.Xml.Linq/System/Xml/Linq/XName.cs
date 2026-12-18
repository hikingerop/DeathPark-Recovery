namespace System.Xml.Linq;

[Token(Token = "0x200001C")]
public sealed class XName : IEquatable<XName>, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000045")]
	private XNamespace _ns; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000046")]
	private string _localName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000047")]
	private int _hashCode; //Field offset: 0x20

	[Token(Token = "0x1700001D")]
	public string LocalName
	{
		[Address(RVA = "0x1549FF4", Offset = "0x1549FF4", Length = "0x8")]
		[Token(Token = "0x6000098")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public XNamespace Namespace
	{
		[Address(RVA = "0x1549FFC", Offset = "0x1549FFC", Length = "0x8")]
		[Token(Token = "0x6000099")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public string NamespaceName
	{
		[Address(RVA = "0x1543A30", Offset = "0x1543A30", Length = "0x18")]
		[Token(Token = "0x600009A")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1549F3C", Offset = "0x1549F3C", Length = "0xB8")]
	[Token(Token = "0x6000097")]
	internal XName(XNamespace ns, string localName) { }

	[Address(RVA = "0x154A6D0", Offset = "0x154A6D0", Length = "0x38")]
	[Token(Token = "0x60000A4")]
	internal XName() { }

	[Address(RVA = "0x154A678", Offset = "0x154A678", Length = "0xC")]
	[Token(Token = "0x600009F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x154A094", Offset = "0x154A094", Length = "0x148")]
	[Token(Token = "0x600009C")]
	public static XName Get(string expandedName) { }

	[Address(RVA = "0x154A648", Offset = "0x154A648", Length = "0x24")]
	[Token(Token = "0x600009D")]
	public static XName Get(string localName, string namespaceName) { }

	[Address(RVA = "0x1549FF4", Offset = "0x1549FF4", Length = "0x8")]
	[Token(Token = "0x6000098")]
	public string get_LocalName() { }

	[Address(RVA = "0x1549FFC", Offset = "0x1549FFC", Length = "0x8")]
	[Token(Token = "0x6000099")]
	public XNamespace get_Namespace() { }

	[Address(RVA = "0x1543A30", Offset = "0x1543A30", Length = "0x18")]
	[Token(Token = "0x600009A")]
	public string get_NamespaceName() { }

	[Address(RVA = "0x154A684", Offset = "0x154A684", Length = "0x8")]
	[Token(Token = "0x60000A0")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x154335C", Offset = "0x154335C", Length = "0xC")]
	[Token(Token = "0x60000A1")]
	public static bool op_Equality(XName left, XName right) { }

	[Address(RVA = "0x154A66C", Offset = "0x154A66C", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x600009E")]
	public static XName op_Implicit(string expandedName) { }

	[Address(RVA = "0x154A68C", Offset = "0x154A68C", Length = "0xC")]
	[Token(Token = "0x60000A2")]
	private override bool System.IEquatable<System.Xml.Linq.XName>.Equals(XName other) { }

	[Address(RVA = "0x154A698", Offset = "0x154A698", Length = "0x38")]
	[Token(Token = "0x60000A3")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x154A004", Offset = "0x154A004", Length = "0x90")]
	[Token(Token = "0x600009B")]
	public virtual string ToString() { }

}

