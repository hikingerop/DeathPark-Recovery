namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000054")]
internal class GoogleOrderInfo : OrderInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400005C")]
	private string <ObfuscatedAccountId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400005D")]
	private string <ObfuscatedProfileId>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x1700001B")]
	public override string ObfuscatedAccountId
	{
		[Address(RVA = "0x1884C38", Offset = "0x1884C38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public override string ObfuscatedProfileId
	{
		[Address(RVA = "0x1884C40", Offset = "0x1884C40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E6")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1884C48", Offset = "0x1884C48", Length = "0x28")]
	[Token(Token = "0x60000E7")]
	public GoogleOrderInfo(string receipt, string transactionID, string storeName, string obfuscatedAccountId, string obfuscatedProfileId) { }

	[Address(RVA = "0x1884C38", Offset = "0x1884C38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E5")]
	public override void set_ObfuscatedAccountId(string value) { }

	[Address(RVA = "0x1884C40", Offset = "0x1884C40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E6")]
	public override void set_ObfuscatedProfileId(string value) { }

}

