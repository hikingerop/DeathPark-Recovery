namespace System.ComponentModel;

[DefaultMember("Item")]
[Token(Token = "0x2000101")]
public sealed class EventHandlerList
{
	[Token(Token = "0x2000102")]
	private sealed class ListEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004B0")]
		internal ListEntry _next; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004B1")]
		internal object _key; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004B2")]
		internal Delegate _handler; //Field offset: 0x20

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004AE")]
	private ListEntry _head; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004AF")]
	private Component _parent; //Field offset: 0x18

	[Token(Token = "0x17000139")]
	public Delegate Item
	{
		[Address(RVA = "0x171352C", Offset = "0x171352C", Length = "0x5C")]
		[Token(Token = "0x6000636")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x1713594", Offset = "0x1713594", Length = "0x18")]
	[Token(Token = "0x6000637")]
	private ListEntry Find(object key) { }

	[Address(RVA = "0x171352C", Offset = "0x171352C", Length = "0x5C")]
	[Token(Token = "0x6000636")]
	public Delegate get_Item(object key) { }

}

