namespace System.Xml.Schema;

[DefaultMember("Item")]
[Token(Token = "0x200015C")]
internal class KeySequence
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400074B")]
	private TypedObject[] ks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400074C")]
	private int dim; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400074D")]
	private int hashcode; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400074E")]
	private int posline; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400074F")]
	private int poscol; //Field offset: 0x24

	[Token(Token = "0x170003E0")]
	public object Item
	{
		[Address(RVA = "0x1691264", Offset = "0x1691264", Length = "0x30")]
		[Token(Token = "0x6000EDD")]
		 get { } //Length: 48
		[Address(RVA = "0x1691294", Offset = "0x1691294", Length = "0xF8")]
		[Token(Token = "0x6000EDE")]
		 set { } //Length: 248
	}

	[Token(Token = "0x170003DF")]
	public int PosCol
	{
		[Address(RVA = "0x169125C", Offset = "0x169125C", Length = "0x8")]
		[Token(Token = "0x6000EDC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003DE")]
	public int PosLine
	{
		[Address(RVA = "0x1691254", Offset = "0x1691254", Length = "0x8")]
		[Token(Token = "0x6000EDB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169085C", Offset = "0x169085C", Length = "0x88")]
	[Token(Token = "0x6000EDA")]
	internal KeySequence(int dim, int line, int col) { }

	[Address(RVA = "0x1691754", Offset = "0x1691754", Length = "0xF0")]
	[Token(Token = "0x6000EE1")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1691264", Offset = "0x1691264", Length = "0x30")]
	[Token(Token = "0x6000EDD")]
	public object get_Item(int index) { }

	[Address(RVA = "0x169125C", Offset = "0x169125C", Length = "0x8")]
	[Token(Token = "0x6000EDC")]
	public int get_PosCol() { }

	[Address(RVA = "0x1691254", Offset = "0x1691254", Length = "0x8")]
	[Token(Token = "0x6000EDB")]
	public int get_PosLine() { }

	[Address(RVA = "0x16913F4", Offset = "0x16913F4", Length = "0x360")]
	[Token(Token = "0x6000EE0")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x169138C", Offset = "0x169138C", Length = "0x68")]
	[Token(Token = "0x6000EDF")]
	internal bool IsQualified() { }

	[Address(RVA = "0x1691294", Offset = "0x1691294", Length = "0xF8")]
	[Token(Token = "0x6000EDE")]
	public void set_Item(int index, object value) { }

	[Address(RVA = "0x1691844", Offset = "0x1691844", Length = "0x12C")]
	[Token(Token = "0x6000EE2")]
	public virtual string ToString() { }

}

