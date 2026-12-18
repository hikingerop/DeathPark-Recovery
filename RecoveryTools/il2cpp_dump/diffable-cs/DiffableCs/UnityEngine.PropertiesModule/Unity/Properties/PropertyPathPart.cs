namespace Unity.Properties;

[IsReadOnly]
[Token(Token = "0x200001A")]
public struct PropertyPathPart : IEquatable<PropertyPathPart>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000028")]
	private readonly PropertyPathPartKind m_Kind; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000029")]
	private readonly string m_Name; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002A")]
	private readonly int m_Index; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002B")]
	private readonly object m_Key; //Field offset: 0x18

	[Token(Token = "0x17000010")]
	public int Index
	{
		[Address(RVA = "0x1AAD5EC", Offset = "0x1AAD5EC", Length = "0x4C")]
		[Token(Token = "0x6000045")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700000D")]
	public bool IsIndex
	{
		[Address(RVA = "0x1AAD58C", Offset = "0x1AAD58C", Length = "0x10")]
		[Token(Token = "0x6000042")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700000C")]
	public bool IsName
	{
		[Address(RVA = "0x1AAD57C", Offset = "0x1AAD57C", Length = "0x10")]
		[Token(Token = "0x6000041")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000011")]
	public object Key
	{
		[Address(RVA = "0x1AAD638", Offset = "0x1AAD638", Length = "0x4C")]
		[Token(Token = "0x6000046")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700000E")]
	public PropertyPathPartKind Kind
	{
		[Address(RVA = "0x1AAD59C", Offset = "0x1AAD59C", Length = "0x8")]
		[Token(Token = "0x6000043")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public string Name
	{
		[Address(RVA = "0x1AAD5A4", Offset = "0x1AAD5A4", Length = "0x48")]
		[Token(Token = "0x6000044")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1AAD684", Offset = "0x1AAD684", Length = "0x18")]
	[Token(Token = "0x6000047")]
	public PropertyPathPart(string name) { }

	[Address(RVA = "0x1AAD69C", Offset = "0x1AAD69C", Length = "0x2C")]
	[Token(Token = "0x6000048")]
	public PropertyPathPart(int index) { }

	[Address(RVA = "0x1AAD6C8", Offset = "0x1AAD6C8", Length = "0x30")]
	[Token(Token = "0x6000049")]
	public PropertyPathPart(object key) { }

	[Address(RVA = "0x1AAD6F8", Offset = "0x1AAD6F8", Length = "0x48")]
	[Token(Token = "0x600004A")]
	private void CheckKind(PropertyPathPartKind type) { }

	[Address(RVA = "0x1AAD868", Offset = "0x1AAD868", Length = "0x6C")]
	[Token(Token = "0x600004C")]
	public override bool Equals(PropertyPathPart other) { }

	[Address(RVA = "0x1AAD8D4", Offset = "0x1AAD8D4", Length = "0x88")]
	[Token(Token = "0x600004D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AAD5EC", Offset = "0x1AAD5EC", Length = "0x4C")]
	[Token(Token = "0x6000045")]
	public int get_Index() { }

	[Address(RVA = "0x1AAD58C", Offset = "0x1AAD58C", Length = "0x10")]
	[Token(Token = "0x6000042")]
	public bool get_IsIndex() { }

	[Address(RVA = "0x1AAD57C", Offset = "0x1AAD57C", Length = "0x10")]
	[Token(Token = "0x6000041")]
	public bool get_IsName() { }

	[Address(RVA = "0x1AAD638", Offset = "0x1AAD638", Length = "0x4C")]
	[Token(Token = "0x6000046")]
	public object get_Key() { }

	[Address(RVA = "0x1AAD59C", Offset = "0x1AAD59C", Length = "0x8")]
	[Token(Token = "0x6000043")]
	public PropertyPathPartKind get_Kind() { }

	[Address(RVA = "0x1AAD5A4", Offset = "0x1AAD5A4", Length = "0x48")]
	[Token(Token = "0x6000044")]
	public string get_Name() { }

	[Address(RVA = "0x1AAD95C", Offset = "0x1AAD95C", Length = "0xA8")]
	[Token(Token = "0x600004E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1AAD740", Offset = "0x1AAD740", Length = "0x128")]
	[Token(Token = "0x600004B")]
	public virtual string ToString() { }

}

