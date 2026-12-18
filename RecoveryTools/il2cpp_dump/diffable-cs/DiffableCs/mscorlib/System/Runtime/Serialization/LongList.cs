namespace System.Runtime.Serialization;

[Token(Token = "0x20003C4")]
internal class LongList
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EBF")]
	private Int64[] m_values; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EC0")]
	private int m_count; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000EC1")]
	private int m_totalItems; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000EC2")]
	private int m_currentItem; //Field offset: 0x20

	[Token(Token = "0x170003BF")]
	internal int Count
	{
		[Address(RVA = "0x11BF88C", Offset = "0x11BF88C", Length = "0x8")]
		[Token(Token = "0x6001D81")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003C0")]
	internal long Current
	{
		[Address(RVA = "0x11BD83C", Offset = "0x11BD83C", Length = "0x34")]
		[Token(Token = "0x6001D84")]
		internal get { } //Length: 52
	}

	[Address(RVA = "0x11BF514", Offset = "0x11BF514", Length = "0x8")]
	[Token(Token = "0x6001D7E")]
	internal LongList() { }

	[Address(RVA = "0x11BF798", Offset = "0x11BF798", Length = "0x6C")]
	[Token(Token = "0x6001D7F")]
	internal LongList(int startingSize) { }

	[Address(RVA = "0x11BF51C", Offset = "0x11BF51C", Length = "0x80")]
	[Token(Token = "0x6001D80")]
	internal void Add(long value) { }

	[Address(RVA = "0x11BF804", Offset = "0x11BF804", Length = "0x88")]
	[Token(Token = "0x6001D86")]
	private void EnlargeArray() { }

	[Address(RVA = "0x11BF88C", Offset = "0x11BF88C", Length = "0x8")]
	[Token(Token = "0x6001D81")]
	internal int get_Count() { }

	[Address(RVA = "0x11BD83C", Offset = "0x11BD83C", Length = "0x34")]
	[Token(Token = "0x6001D84")]
	internal long get_Current() { }

	[Address(RVA = "0x11BD87C", Offset = "0x11BD87C", Length = "0x80")]
	[Token(Token = "0x6001D83")]
	internal bool MoveNext() { }

	[Address(RVA = "0x11BF464", Offset = "0x11BF464", Length = "0x90")]
	[Token(Token = "0x6001D85")]
	internal bool RemoveElement(long value) { }

	[Address(RVA = "0x11BD830", Offset = "0x11BD830", Length = "0xC")]
	[Token(Token = "0x6001D82")]
	internal void StartEnumeration() { }

}

