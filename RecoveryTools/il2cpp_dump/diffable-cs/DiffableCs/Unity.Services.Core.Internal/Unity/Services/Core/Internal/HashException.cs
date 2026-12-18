namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000025")]
internal class HashException : Exception
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000032")]
	private readonly int <Hash>k__BackingField; //Field offset: 0x8C

	[Token(Token = "0x1700000F")]
	public int Hash
	{
		[Address(RVA = "0x199FA8C", Offset = "0x199FA8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x199FA94", Offset = "0x199FA94", Length = "0x6C")]
	[Token(Token = "0x600005C")]
	public HashException(int hash, string message) { }

	[Address(RVA = "0x199FB00", Offset = "0x199FB00", Length = "0x84")]
	[Token(Token = "0x600005D")]
	public HashException(int hash, string message, Exception inner) { }

	[Address(RVA = "0x199FA8C", Offset = "0x199FA8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005B")]
	public int get_Hash() { }

}

