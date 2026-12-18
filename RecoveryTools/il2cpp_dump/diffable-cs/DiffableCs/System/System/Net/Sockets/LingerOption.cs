namespace System.Net.Sockets;

[Token(Token = "0x20002A9")]
public class LingerOption
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BC0")]
	private bool enabled; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000BC1")]
	private int lingerTime; //Field offset: 0x14

	[Token(Token = "0x170003E6")]
	public bool Enabled
	{
		[Address(RVA = "0x16D332C", Offset = "0x16D332C", Length = "0x8")]
		[Token(Token = "0x60011E0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003E7")]
	public int LingerTime
	{
		[Address(RVA = "0x16D3334", Offset = "0x16D3334", Length = "0x8")]
		[Token(Token = "0x60011E1")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x16CE19C", Offset = "0x16CE19C", Length = "0x30")]
	[Token(Token = "0x60011DF")]
	public LingerOption(bool enable, int seconds) { }

	[Address(RVA = "0x16D332C", Offset = "0x16D332C", Length = "0x8")]
	[Token(Token = "0x60011E0")]
	public void set_Enabled(bool value) { }

	[Address(RVA = "0x16D3334", Offset = "0x16D3334", Length = "0x8")]
	[Token(Token = "0x60011E1")]
	public void set_LingerTime(int value) { }

}

