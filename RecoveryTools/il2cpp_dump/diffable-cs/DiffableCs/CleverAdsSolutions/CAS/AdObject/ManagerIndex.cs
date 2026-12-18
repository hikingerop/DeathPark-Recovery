namespace CAS.AdObject;

[Token(Token = "0x2000027")]
public struct ManagerIndex
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40000CC")]
	private int android; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[SerializeField]
	[Token(Token = "0x40000CD")]
	private int ios; //Field offset: 0x4

	[Token(Token = "0x1700004F")]
	public int index
	{
		[Address(RVA = "0xED0FD4", Offset = "0xED0FD4", Length = "0x8")]
		[Token(Token = "0x60001A9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xED0FD4", Offset = "0xED0FD4", Length = "0x8")]
	[Token(Token = "0x60001A9")]
	public int get_index() { }

}

