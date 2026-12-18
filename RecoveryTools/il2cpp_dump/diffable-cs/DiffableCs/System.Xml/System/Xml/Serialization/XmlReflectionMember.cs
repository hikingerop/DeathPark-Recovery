namespace System.Xml.Serialization;

[Token(Token = "0x200011C")]
public class XmlReflectionMember
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400064D")]
	private bool isReturnValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400064E")]
	private string memberName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400064F")]
	private Type memberType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000650")]
	private XmlAttributes xmlAttributes; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000651")]
	private Type declaringType; //Field offset: 0x30

	[Token(Token = "0x17000350")]
	internal Type DeclaringType
	{
		[Address(RVA = "0x1672184", Offset = "0x1672184", Length = "0x8")]
		[Token(Token = "0x6000CB3")]
		internal get { } //Length: 8
		[Address(RVA = "0x167218C", Offset = "0x167218C", Length = "0x8")]
		[Token(Token = "0x6000CB4")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700034C")]
	public bool IsReturnValue
	{
		[Address(RVA = "0x167216C", Offset = "0x167216C", Length = "0x8")]
		[Token(Token = "0x6000CAF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700034D")]
	public string MemberName
	{
		[Address(RVA = "0x1672174", Offset = "0x1672174", Length = "0x8")]
		[Token(Token = "0x6000CB0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700034E")]
	public Type MemberType
	{
		[Address(RVA = "0x167217C", Offset = "0x167217C", Length = "0x8")]
		[Token(Token = "0x6000CB1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700034F")]
	public XmlAttributes XmlAttributes
	{
		[Address(RVA = "0x166F664", Offset = "0x166F664", Length = "0x60")]
		[Token(Token = "0x6000CB2")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x167024C", Offset = "0x167024C", Length = "0x3C")]
	[Token(Token = "0x6000CAE")]
	internal XmlReflectionMember(string name, Type type, XmlAttributes attributes) { }

	[Address(RVA = "0x1672184", Offset = "0x1672184", Length = "0x8")]
	[Token(Token = "0x6000CB3")]
	internal Type get_DeclaringType() { }

	[Address(RVA = "0x167216C", Offset = "0x167216C", Length = "0x8")]
	[Token(Token = "0x6000CAF")]
	public bool get_IsReturnValue() { }

	[Address(RVA = "0x1672174", Offset = "0x1672174", Length = "0x8")]
	[Token(Token = "0x6000CB0")]
	public string get_MemberName() { }

	[Address(RVA = "0x167217C", Offset = "0x167217C", Length = "0x8")]
	[Token(Token = "0x6000CB1")]
	public Type get_MemberType() { }

	[Address(RVA = "0x166F664", Offset = "0x166F664", Length = "0x60")]
	[Token(Token = "0x6000CB2")]
	public XmlAttributes get_XmlAttributes() { }

	[Address(RVA = "0x167218C", Offset = "0x167218C", Length = "0x8")]
	[Token(Token = "0x6000CB4")]
	internal void set_DeclaringType(Type value) { }

}

