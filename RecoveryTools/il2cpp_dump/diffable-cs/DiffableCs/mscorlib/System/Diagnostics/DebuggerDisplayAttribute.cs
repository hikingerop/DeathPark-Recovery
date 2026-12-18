namespace System.Diagnostics;

[AttributeUsage(4509, AllowMultiple = True)]
[ComVisible(True)]
[Token(Token = "0x200055F")]
public sealed class DebuggerDisplayAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40016C0")]
	private string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40016C1")]
	private string value; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40016C2")]
	private string type; //Field offset: 0x20

	[Token(Token = "0x170005FA")]
	public string Name
	{
		[Address(RVA = "0x1242A28", Offset = "0x1242A28", Length = "0x8")]
		[Token(Token = "0x6002811")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005FB")]
	public string Type
	{
		[Address(RVA = "0x1242A30", Offset = "0x1242A30", Length = "0x8")]
		[Token(Token = "0x6002812")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x12429BC", Offset = "0x12429BC", Length = "0x6C")]
	[Token(Token = "0x6002810")]
	public DebuggerDisplayAttribute(string value) { }

	[Address(RVA = "0x1242A28", Offset = "0x1242A28", Length = "0x8")]
	[Token(Token = "0x6002811")]
	public void set_Name(string value) { }

	[Address(RVA = "0x1242A30", Offset = "0x1242A30", Length = "0x8")]
	[Token(Token = "0x6002812")]
	public void set_Type(string value) { }

}

