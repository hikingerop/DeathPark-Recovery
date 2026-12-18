namespace System.Xml.Serialization;

[Token(Token = "0x2000145")]
internal class EnumMap : ObjectMap
{
	[Token(Token = "0x2000146")]
	internal class EnumMapMember
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006F0")]
		private readonly string _xmlName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006F1")]
		private readonly string _enumName; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006F2")]
		private readonly long _value; //Field offset: 0x20

		[Token(Token = "0x170003AC")]
		public string EnumName
		{
			[Address(RVA = "0x168B028", Offset = "0x168B028", Length = "0x8")]
			[Token(Token = "0x6000E3C")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170003AD")]
		public long Value
		{
			[Address(RVA = "0x168B030", Offset = "0x168B030", Length = "0x8")]
			[Token(Token = "0x6000E3D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170003AB")]
		public string XmlName
		{
			[Address(RVA = "0x168B020", Offset = "0x168B020", Length = "0x8")]
			[Token(Token = "0x6000E3B")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x168AFE4", Offset = "0x168AFE4", Length = "0x3C")]
		[Token(Token = "0x6000E3A")]
		public EnumMapMember(string xmlName, string enumName, long value) { }

		[Address(RVA = "0x168B028", Offset = "0x168B028", Length = "0x8")]
		[Token(Token = "0x6000E3C")]
		public string get_EnumName() { }

		[Address(RVA = "0x168B030", Offset = "0x168B030", Length = "0x8")]
		[Token(Token = "0x6000E3D")]
		public long get_Value() { }

		[Address(RVA = "0x168B020", Offset = "0x168B020", Length = "0x8")]
		[Token(Token = "0x6000E3B")]
		public string get_XmlName() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006EB")]
	private readonly EnumMapMember[] _members; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006EC")]
	private readonly bool _isFlags; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006ED")]
	private readonly String[] _enumNames; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006EE")]
	private readonly String[] _xmlNames; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006EF")]
	private readonly Int64[] _values; //Field offset: 0x30

	[Token(Token = "0x170003A8")]
	public String[] EnumNames
	{
		[Address(RVA = "0x168ACFC", Offset = "0x168ACFC", Length = "0x8")]
		[Token(Token = "0x6000E35")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A7")]
	public bool IsFlags
	{
		[Address(RVA = "0x168ACF4", Offset = "0x168ACF4", Length = "0x8")]
		[Token(Token = "0x6000E34")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003AA")]
	public Int64[] Values
	{
		[Address(RVA = "0x168AD0C", Offset = "0x168AD0C", Length = "0x8")]
		[Token(Token = "0x6000E37")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A9")]
	public String[] XmlNames
	{
		[Address(RVA = "0x168AD04", Offset = "0x168AD04", Length = "0x8")]
		[Token(Token = "0x6000E36")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x168ABA4", Offset = "0x168ABA4", Length = "0x150")]
	[Token(Token = "0x6000E33")]
	public EnumMap(EnumMapMember[] members, bool isFlags) { }

	[Address(RVA = "0x168ACFC", Offset = "0x168ACFC", Length = "0x8")]
	[Token(Token = "0x6000E35")]
	public String[] get_EnumNames() { }

	[Address(RVA = "0x168ACF4", Offset = "0x168ACF4", Length = "0x8")]
	[Token(Token = "0x6000E34")]
	public bool get_IsFlags() { }

	[Address(RVA = "0x168AD0C", Offset = "0x168AD0C", Length = "0x8")]
	[Token(Token = "0x6000E37")]
	public Int64[] get_Values() { }

	[Address(RVA = "0x168AD04", Offset = "0x168AD04", Length = "0x8")]
	[Token(Token = "0x6000E36")]
	public String[] get_XmlNames() { }

	[Address(RVA = "0x168AD14", Offset = "0x168AD14", Length = "0x2D0")]
	[Token(Token = "0x6000E39")]
	public string GetEnumName(string typeName, string xmlName) { }

	[Address(RVA = "0x168520C", Offset = "0x168520C", Length = "0x364")]
	[Token(Token = "0x6000E38")]
	public string GetXmlName(string typeName, object enumValue) { }

}

