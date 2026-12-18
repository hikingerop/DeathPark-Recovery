namespace System.Runtime.Serialization;

[Token(Token = "0x20003C6")]
internal class ObjectHolderListEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EC5")]
	private bool m_isFixupEnumerator; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EC6")]
	private ObjectHolderList m_list; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000EC7")]
	private int m_startingVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000EC8")]
	private int m_currPos; //Field offset: 0x24

	[Token(Token = "0x170003C3")]
	internal ObjectHolder Current
	{
		[Address(RVA = "0x11BE91C", Offset = "0x11BE91C", Length = "0x3C")]
		[Token(Token = "0x6001D90")]
		internal get { } //Length: 60
	}

	[Address(RVA = "0x11BF9FC", Offset = "0x11BF9FC", Length = "0x48")]
	[Token(Token = "0x6001D8E")]
	internal ObjectHolderListEnumerator(ObjectHolderList list, bool isFixupEnumerator) { }

	[Address(RVA = "0x11BE91C", Offset = "0x11BE91C", Length = "0x3C")]
	[Token(Token = "0x6001D90")]
	internal ObjectHolder get_Current() { }

	[Address(RVA = "0x11BE970", Offset = "0x11BE970", Length = "0xB0")]
	[Token(Token = "0x6001D8F")]
	internal bool MoveNext() { }

}

