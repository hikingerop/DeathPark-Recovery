namespace System.Data;

[Token(Token = "0x2000069")]
internal interface IFilter
{

	[Token(Token = "0x60005D7")]
	public bool Invoke(DataRow row, DataRowVersion version) { }

}

