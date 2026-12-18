namespace UnityEngine.UIElements.Layout;

[DefaultMember("Item")]
[Token(Token = "0x20005A2")]
internal struct FixedBuffer2
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400142E")]
	private T __0; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400142F")]
	private T __1; //Field offset: 0x0

	[Token(Token = "0x17000A21")]
	public T Item
	{
		[Address(RVA = "0xFEDCD4", Offset = "0xFEDCD4", Length = "0x98")]
		[Token(Token = "0x60027AB")]
		 get { } //Length: 152
	}

	[Address(RVA = "0xFEDCD4", Offset = "0xFEDCD4", Length = "0x98")]
	[Token(Token = "0x60027AB")]
	public T get_Item(int index) { }

}

