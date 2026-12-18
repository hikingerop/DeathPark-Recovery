namespace System.Collections;

[Token(Token = "0x2000573")]
public struct DictionaryEntry
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001703")]
	private object _key; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001704")]
	private object _value; //Field offset: 0x8

	[Token(Token = "0x17000607")]
	public object Key
	{
		[Address(RVA = "0x1245108", Offset = "0x1245108", Length = "0x8")]
		[Token(Token = "0x600285A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000608")]
	public object Value
	{
		[Address(RVA = "0x1245110", Offset = "0x1245110", Length = "0x8")]
		[Token(Token = "0x600285B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1245100", Offset = "0x1245100", Length = "0x8")]
	[Token(Token = "0x6002859")]
	public DictionaryEntry(object key, object value) { }

	[Address(RVA = "0x1245108", Offset = "0x1245108", Length = "0x8")]
	[Token(Token = "0x600285A")]
	public object get_Key() { }

	[Address(RVA = "0x1245110", Offset = "0x1245110", Length = "0x8")]
	[Token(Token = "0x600285B")]
	public object get_Value() { }

}

