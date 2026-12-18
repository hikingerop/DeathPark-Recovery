namespace System.Runtime.Serialization;

[AttributeUsage(384, Inherited = False, AllowMultiple = False)]
[Token(Token = "0x2000003")]
public sealed class DataMemberAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000002")]
	private string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000003")]
	private int order; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000004")]
	private bool isRequired; //Field offset: 0x1C
	[FieldOffset(Offset = "0x1D")]
	[Token(Token = "0x4000005")]
	private bool emitDefaultValue; //Field offset: 0x1D

	[Token(Token = "0x17000005")]
	public bool EmitDefaultValue
	{
		[Address(RVA = "0x1533454", Offset = "0x1533454", Length = "0x8")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public bool IsRequired
	{
		[Address(RVA = "0x153344C", Offset = "0x153344C", Length = "0x8")]
		[Token(Token = "0x6000006")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public string Name
	{
		[Address(RVA = "0x153343C", Offset = "0x153343C", Length = "0x8")]
		[Token(Token = "0x6000004")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public int Order
	{
		[Address(RVA = "0x1533444", Offset = "0x1533444", Length = "0x8")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1533424", Offset = "0x1533424", Length = "0x18")]
	[Token(Token = "0x6000003")]
	public DataMemberAttribute() { }

	[Address(RVA = "0x1533454", Offset = "0x1533454", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public bool get_EmitDefaultValue() { }

	[Address(RVA = "0x153344C", Offset = "0x153344C", Length = "0x8")]
	[Token(Token = "0x6000006")]
	public bool get_IsRequired() { }

	[Address(RVA = "0x153343C", Offset = "0x153343C", Length = "0x8")]
	[Token(Token = "0x6000004")]
	public string get_Name() { }

	[Address(RVA = "0x1533444", Offset = "0x1533444", Length = "0x8")]
	[Token(Token = "0x6000005")]
	public int get_Order() { }

}

