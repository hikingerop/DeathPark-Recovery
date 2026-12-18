namespace System.Collections.Generic;

[IsReadOnly]
[Token(Token = "0x20005D1")]
public struct KeyValuePair
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017D5")]
	private readonly TKey key; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017D6")]
	private readonly TValue value; //Field offset: 0x0

	[Token(Token = "0x17000708")]
	public TKey Key
	{
		[Address(RVA = "0x1008C14", Offset = "0x1008C14", Length = "0x88")]
		[Token(Token = "0x6002BB9")]
		 get { } //Length: 136
	}

	[Token(Token = "0x17000709")]
	public TValue Value
	{
		[Address(RVA = "0x1008C9C", Offset = "0x1008C9C", Length = "0x8C")]
		[Token(Token = "0x6002BBA")]
		 get { } //Length: 140
	}

	[Address(RVA = "0x1008A24", Offset = "0x1008A24", Length = "0x1F0")]
	[Token(Token = "0x6002BB8")]
	public KeyValuePair`2(TKey key, TValue value) { }

	[Address(RVA = "0x1008F80", Offset = "0x1008F80", Length = "0x2B0")]
	[Token(Token = "0x6002BBC")]
	public void Deconstruct(out TKey key, out TValue value) { }

	[Address(RVA = "0x1008C14", Offset = "0x1008C14", Length = "0x88")]
	[Token(Token = "0x6002BB9")]
	public TKey get_Key() { }

	[Address(RVA = "0x1008C9C", Offset = "0x1008C9C", Length = "0x8C")]
	[Token(Token = "0x6002BBA")]
	public TValue get_Value() { }

	[Address(RVA = "0x1008D28", Offset = "0x1008D28", Length = "0x258")]
	[Token(Token = "0x6002BBB")]
	public virtual string ToString() { }

}

