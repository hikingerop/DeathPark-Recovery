namespace UnityEngine.TextCore.Text;

[DefaultMember("Item")]
[Token(Token = "0x2000050")]
internal struct TextBackingContainer
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002ED")]
	private UInt32[] m_Array; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002EE")]
	private int m_Count; //Field offset: 0x8

	[Token(Token = "0x1700005E")]
	public int Capacity
	{
		[Address(RVA = "0x1AFC574", Offset = "0x1AFC574", Length = "0x18")]
		[Token(Token = "0x60001F0")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700005F")]
	public int Count
	{
		[Address(RVA = "0x1AFC58C", Offset = "0x1AFC58C", Length = "0x8")]
		[Token(Token = "0x60001F1")]
		 get { } //Length: 8
		[Address(RVA = "0x1AFC594", Offset = "0x1AFC594", Length = "0x8")]
		[Token(Token = "0x60001F2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	public uint Item
	{
		[Address(RVA = "0x1AFC59C", Offset = "0x1AFC59C", Length = "0x30")]
		[Token(Token = "0x60001F3")]
		 get { } //Length: 48
		[Address(RVA = "0x1AFC5CC", Offset = "0x1AFC5CC", Length = "0x60")]
		[Token(Token = "0x60001F4")]
		 set { } //Length: 96
	}

	[Address(RVA = "0x1AFC698", Offset = "0x1AFC698", Length = "0x60")]
	[Token(Token = "0x60001F5")]
	public TextBackingContainer(int size) { }

	[Address(RVA = "0x1AFC574", Offset = "0x1AFC574", Length = "0x18")]
	[Token(Token = "0x60001F0")]
	public int get_Capacity() { }

	[Address(RVA = "0x1AFC58C", Offset = "0x1AFC58C", Length = "0x8")]
	[Token(Token = "0x60001F1")]
	public int get_Count() { }

	[Address(RVA = "0x1AFC59C", Offset = "0x1AFC59C", Length = "0x30")]
	[Token(Token = "0x60001F3")]
	public uint get_Item(int index) { }

	[Address(RVA = "0x1AFC62C", Offset = "0x1AFC62C", Length = "0x6C")]
	[Token(Token = "0x60001F6")]
	public void Resize(int size) { }

	[Address(RVA = "0x1AFC594", Offset = "0x1AFC594", Length = "0x8")]
	[Token(Token = "0x60001F2")]
	public void set_Count(int value) { }

	[Address(RVA = "0x1AFC5CC", Offset = "0x1AFC5CC", Length = "0x60")]
	[Token(Token = "0x60001F4")]
	public void set_Item(int index, uint value) { }

}

