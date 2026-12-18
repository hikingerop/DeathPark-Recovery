namespace System;

[Token(Token = "0x200014D")]
internal sealed class LocalDataStoreHolder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004CC")]
	private LocalDataStore m_Store; //Field offset: 0x10

	[Token(Token = "0x17000117")]
	public LocalDataStore Store
	{
		[Address(RVA = "0x12BFFF0", Offset = "0x12BFFF0", Length = "0x8")]
		[Token(Token = "0x6000CE3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12BFF20", Offset = "0x12BFF20", Length = "0x28")]
	[Token(Token = "0x6000CE1")]
	public LocalDataStoreHolder(LocalDataStore store) { }

	[Address(RVA = "0x12BFF48", Offset = "0x12BFF48", Length = "0x90")]
	[Token(Token = "0x6000CE2")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x12BFFF0", Offset = "0x12BFFF0", Length = "0x8")]
	[Token(Token = "0x6000CE3")]
	public LocalDataStore get_Store() { }

}

