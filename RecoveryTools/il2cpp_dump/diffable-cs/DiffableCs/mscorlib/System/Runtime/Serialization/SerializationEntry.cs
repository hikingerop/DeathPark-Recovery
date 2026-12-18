namespace System.Runtime.Serialization;

[IsReadOnly]
[Token(Token = "0x20003AE")]
public struct SerializationEntry
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000E80")]
	private readonly string _name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000E81")]
	private readonly object _value; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E82")]
	private readonly Type _type; //Field offset: 0x10

	[Token(Token = "0x1700039E")]
	public string Name
	{
		[Address(RVA = "0x11B77BC", Offset = "0x11B77BC", Length = "0x8")]
		[Token(Token = "0x6001CE0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039D")]
	public object Value
	{
		[Address(RVA = "0x11B77B4", Offset = "0x11B77B4", Length = "0x8")]
		[Token(Token = "0x6001CDF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11B77A8", Offset = "0x11B77A8", Length = "0xC")]
	[Token(Token = "0x6001CDE")]
	internal SerializationEntry(string entryName, object entryValue, Type entryType) { }

	[Address(RVA = "0x11B77BC", Offset = "0x11B77BC", Length = "0x8")]
	[Token(Token = "0x6001CE0")]
	public string get_Name() { }

	[Address(RVA = "0x11B77B4", Offset = "0x11B77B4", Length = "0x8")]
	[Token(Token = "0x6001CDF")]
	public object get_Value() { }

}

