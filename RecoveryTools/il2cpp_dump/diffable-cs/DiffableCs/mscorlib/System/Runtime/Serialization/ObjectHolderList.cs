namespace System.Runtime.Serialization;

[Token(Token = "0x20003C5")]
internal class ObjectHolderList
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EC3")]
	internal ObjectHolder[] m_values; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EC4")]
	internal int m_count; //Field offset: 0x18

	[Token(Token = "0x170003C2")]
	internal int Count
	{
		[Address(RVA = "0x11BFA4C", Offset = "0x11BFA4C", Length = "0x8")]
		[Token(Token = "0x6001D8D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003C1")]
	internal int Version
	{
		[Address(RVA = "0x11BFA44", Offset = "0x11BFA44", Length = "0x8")]
		[Token(Token = "0x6001D8C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11BBC18", Offset = "0x11BBC18", Length = "0x8")]
	[Token(Token = "0x6001D87")]
	internal ObjectHolderList() { }

	[Address(RVA = "0x11BF894", Offset = "0x11BF894", Length = "0x6C")]
	[Token(Token = "0x6001D88")]
	internal ObjectHolderList(int startingSize) { }

	[Address(RVA = "0x11BF900", Offset = "0x11BF900", Length = "0x74")]
	[Token(Token = "0x6001D89")]
	internal override void Add(ObjectHolder value) { }

	[Address(RVA = "0x11BF974", Offset = "0x11BF974", Length = "0x88")]
	[Token(Token = "0x6001D8B")]
	private void EnlargeArray() { }

	[Address(RVA = "0x11BFA4C", Offset = "0x11BFA4C", Length = "0x8")]
	[Token(Token = "0x6001D8D")]
	internal int get_Count() { }

	[Address(RVA = "0x11BFA44", Offset = "0x11BFA44", Length = "0x8")]
	[Token(Token = "0x6001D8C")]
	internal int get_Version() { }

	[Address(RVA = "0x11BE8C0", Offset = "0x11BE8C0", Length = "0x5C")]
	[Token(Token = "0x6001D8A")]
	internal ObjectHolderListEnumerator GetFixupEnumerator() { }

}

