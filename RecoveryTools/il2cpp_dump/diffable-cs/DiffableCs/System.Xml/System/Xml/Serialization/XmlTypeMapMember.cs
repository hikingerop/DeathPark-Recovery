namespace System.Xml.Serialization;

[Token(Token = "0x2000138")]
internal class XmlTypeMapMember
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006B9")]
	private string _name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006BA")]
	private int _index; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40006BB")]
	private int _globalIndex; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006BC")]
	private int _specifiedGlobalIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006BD")]
	private TypeData _typeData; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006BE")]
	private MemberInfo _member; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006BF")]
	private MemberInfo _specifiedMember; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40006C0")]
	private MethodInfo _shouldSerialize; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40006C1")]
	private object _defaultValue; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40006C2")]
	private int _flags; //Field offset: 0x50

	[Token(Token = "0x1700037C")]
	public object DefaultValue
	{
		[Address(RVA = "0x1686F80", Offset = "0x1686F80", Length = "0x8")]
		[Token(Token = "0x6000DCB")]
		 get { } //Length: 8
		[Address(RVA = "0x1686F88", Offset = "0x1686F88", Length = "0x8")]
		[Token(Token = "0x6000DCC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700037F")]
	public int GlobalIndex
	{
		[Address(RVA = "0x1687600", Offset = "0x1687600", Length = "0x8")]
		[Token(Token = "0x6000DD7")]
		 get { } //Length: 8
		[Address(RVA = "0x1687608", Offset = "0x1687608", Length = "0x8")]
		[Token(Token = "0x6000DD8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700037E")]
	public int Index
	{
		[Address(RVA = "0x16875F0", Offset = "0x16875F0", Length = "0x8")]
		[Token(Token = "0x6000DD5")]
		 get { } //Length: 8
		[Address(RVA = "0x16875F8", Offset = "0x16875F8", Length = "0x8")]
		[Token(Token = "0x6000DD6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000380")]
	public bool IsOptionalValueType
	{
		[Address(RVA = "0x16838D0", Offset = "0x16838D0", Length = "0xC")]
		[Token(Token = "0x6000DD9")]
		 get { } //Length: 12
		[Address(RVA = "0x1687610", Offset = "0x1687610", Length = "0x10")]
		[Token(Token = "0x6000DDA")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000381")]
	public bool IsReturnValue
	{
		[Address(RVA = "0x1687620", Offset = "0x1687620", Length = "0xC")]
		[Token(Token = "0x6000DDB")]
		 get { } //Length: 12
		[Address(RVA = "0x168762C", Offset = "0x168762C", Length = "0x20")]
		[Token(Token = "0x6000DDC")]
		 set { } //Length: 32
	}

	[Token(Token = "0x1700037B")]
	public string Name
	{
		[Address(RVA = "0x1686F70", Offset = "0x1686F70", Length = "0x8")]
		[Token(Token = "0x6000DC9")]
		 get { } //Length: 8
		[Address(RVA = "0x1686F78", Offset = "0x1686F78", Length = "0x8")]
		[Token(Token = "0x6000DCA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700037D")]
	public TypeData TypeData
	{
		[Address(RVA = "0x16875E0", Offset = "0x16875E0", Length = "0x8")]
		[Token(Token = "0x6000DD3")]
		 get { } //Length: 8
		[Address(RVA = "0x16875E8", Offset = "0x16875E8", Length = "0x8")]
		[Token(Token = "0x6000DD4")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1686F00", Offset = "0x1686F00", Length = "0x70")]
	[Token(Token = "0x6000DC8")]
	public XmlTypeMapMember() { }

	[Address(RVA = "0x168764C", Offset = "0x168764C", Length = "0x7C")]
	[Token(Token = "0x6000DDD")]
	public void CheckOptionalValueType(Type type) { }

	[Address(RVA = "0x1686F80", Offset = "0x1686F80", Length = "0x8")]
	[Token(Token = "0x6000DCB")]
	public object get_DefaultValue() { }

	[Address(RVA = "0x1687600", Offset = "0x1687600", Length = "0x8")]
	[Token(Token = "0x6000DD7")]
	public int get_GlobalIndex() { }

	[Address(RVA = "0x16875F0", Offset = "0x16875F0", Length = "0x8")]
	[Token(Token = "0x6000DD5")]
	public int get_Index() { }

	[Address(RVA = "0x16838D0", Offset = "0x16838D0", Length = "0xC")]
	[Token(Token = "0x6000DD9")]
	public bool get_IsOptionalValueType() { }

	[Address(RVA = "0x1687620", Offset = "0x1687620", Length = "0xC")]
	[Token(Token = "0x6000DDB")]
	public bool get_IsReturnValue() { }

	[Address(RVA = "0x1686F70", Offset = "0x1686F70", Length = "0x8")]
	[Token(Token = "0x6000DC9")]
	public string get_Name() { }

	[Address(RVA = "0x16875E0", Offset = "0x16875E0", Length = "0x8")]
	[Token(Token = "0x6000DD3")]
	public TypeData get_TypeData() { }

	[Address(RVA = "0x1680598", Offset = "0x1680598", Length = "0x110")]
	[Token(Token = "0x6000DCF")]
	public object GetValue(object ob) { }

	[Address(RVA = "0x1687260", Offset = "0x1687260", Length = "0x11C")]
	[Token(Token = "0x6000DCE")]
	public static object GetValue(object ob, string name) { }

	[Address(RVA = "0x16838DC", Offset = "0x16838DC", Length = "0x230")]
	[Token(Token = "0x6000DDE")]
	public bool GetValueSpecified(object ob) { }

	[Address(RVA = "0x1687044", Offset = "0x1687044", Length = "0x21C")]
	[Token(Token = "0x6000DD2")]
	private void InitMember(Type type) { }

	[Address(RVA = "0x1686F90", Offset = "0x1686F90", Length = "0xB4")]
	[Token(Token = "0x6000DCD")]
	public bool IsReadOnly(Type type) { }

	[Address(RVA = "0x1686F88", Offset = "0x1686F88", Length = "0x8")]
	[Token(Token = "0x6000DCC")]
	public void set_DefaultValue(object value) { }

	[Address(RVA = "0x1687608", Offset = "0x1687608", Length = "0x8")]
	[Token(Token = "0x6000DD8")]
	public void set_GlobalIndex(int value) { }

	[Address(RVA = "0x16875F8", Offset = "0x16875F8", Length = "0x8")]
	[Token(Token = "0x6000DD6")]
	public void set_Index(int value) { }

	[Address(RVA = "0x1687610", Offset = "0x1687610", Length = "0x10")]
	[Token(Token = "0x6000DDA")]
	public void set_IsOptionalValueType(bool value) { }

	[Address(RVA = "0x168762C", Offset = "0x168762C", Length = "0x20")]
	[Token(Token = "0x6000DDC")]
	public void set_IsReturnValue(bool value) { }

	[Address(RVA = "0x1686F78", Offset = "0x1686F78", Length = "0x8")]
	[Token(Token = "0x6000DCA")]
	public void set_Name(string value) { }

	[Address(RVA = "0x16875E8", Offset = "0x16875E8", Length = "0x8")]
	[Token(Token = "0x6000DD4")]
	public void set_TypeData(TypeData value) { }

	[Address(RVA = "0x16874B0", Offset = "0x16874B0", Length = "0x130")]
	[Token(Token = "0x6000DD1")]
	public static void SetValue(object ob, string name, object value) { }

	[Address(RVA = "0x168737C", Offset = "0x168737C", Length = "0x134")]
	[Token(Token = "0x6000DD0")]
	public void SetValue(object ob, object value) { }

	[Address(RVA = "0x16876C8", Offset = "0x16876C8", Length = "0x270")]
	[Token(Token = "0x6000DDF")]
	public void SetValueSpecified(object ob, bool value) { }

}

