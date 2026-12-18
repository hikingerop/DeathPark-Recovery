namespace System.Xml;

[DefaultMember("Item")]
[Token(Token = "0x20000B2")]
internal class HWStack : ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004B0")]
	private Object[] stack; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004B1")]
	private int growthRate; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40004B2")]
	private int used; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004B3")]
	private int size; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40004B4")]
	private int limit; //Field offset: 0x24

	[Token(Token = "0x170002B5")]
	internal object Item
	{
		[Address(RVA = "0x164396C", Offset = "0x164396C", Length = "0x74")]
		[Token(Token = "0x60009D7")]
		internal get { } //Length: 116
		[Address(RVA = "0x16439E0", Offset = "0x16439E0", Length = "0xA8")]
		[Token(Token = "0x60009D8")]
		internal set { } //Length: 168
	}

	[Token(Token = "0x170002B6")]
	internal int Length
	{
		[Address(RVA = "0x1643A88", Offset = "0x1643A88", Length = "0x8")]
		[Token(Token = "0x60009D9")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x16436C0", Offset = "0x16436C0", Length = "0x8")]
	[Token(Token = "0x60009D1")]
	internal HWStack(int GrowthRate) { }

	[Address(RVA = "0x16436C8", Offset = "0x16436C8", Length = "0x74")]
	[Token(Token = "0x60009D2")]
	internal HWStack(int GrowthRate, int limit) { }

	[Address(RVA = "0x1643A90", Offset = "0x1643A90", Length = "0x44")]
	[Token(Token = "0x60009DA")]
	private HWStack(Object[] stack, int growthRate, int used, int size) { }

	[Address(RVA = "0x1643900", Offset = "0x1643900", Length = "0x6C")]
	[Token(Token = "0x60009D6")]
	internal void AddToTop(object o) { }

	[Address(RVA = "0x1643AD4", Offset = "0x1643AD4", Length = "0xDC")]
	[Token(Token = "0x60009DB")]
	public override object Clone() { }

	[Address(RVA = "0x164396C", Offset = "0x164396C", Length = "0x74")]
	[Token(Token = "0x60009D7")]
	internal object get_Item(int index) { }

	[Address(RVA = "0x1643A88", Offset = "0x1643A88", Length = "0x8")]
	[Token(Token = "0x60009D9")]
	internal int get_Length() { }

	[Address(RVA = "0x16438BC", Offset = "0x16438BC", Length = "0x44")]
	[Token(Token = "0x60009D5")]
	internal object Peek() { }

	[Address(RVA = "0x1643874", Offset = "0x1643874", Length = "0x48")]
	[Token(Token = "0x60009D4")]
	internal object Pop() { }

	[Address(RVA = "0x164373C", Offset = "0x164373C", Length = "0x138")]
	[Token(Token = "0x60009D3")]
	internal object Push() { }

	[Address(RVA = "0x16439E0", Offset = "0x16439E0", Length = "0xA8")]
	[Token(Token = "0x60009D8")]
	internal void set_Item(int index, object value) { }

}

