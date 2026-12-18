namespace System.Runtime.Serialization;

[AttributeUsage(28, Inherited = False, AllowMultiple = False)]
[Token(Token = "0x2000002")]
public sealed class DataContractAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private bool isReference; //Field offset: 0x10

	[Token(Token = "0x17000001")]
	public bool IsReference
	{
		[Address(RVA = "0x153341C", Offset = "0x153341C", Length = "0x8")]
		[Token(Token = "0x6000002")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1533414", Offset = "0x1533414", Length = "0x8")]
	[Token(Token = "0x6000001")]
	public DataContractAttribute() { }

	[Address(RVA = "0x153341C", Offset = "0x153341C", Length = "0x8")]
	[Token(Token = "0x6000002")]
	public bool get_IsReference() { }

}

