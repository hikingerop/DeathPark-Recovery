namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x2000315")]
public class RuStoreException : Exception
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000CB7")]
	private readonly RuStoreError <Error>k__BackingField; //Field offset: 0x90

	[Token(Token = "0x170002F8")]
	public RuStoreError Error
	{
		[Address(RVA = "0xEAF1D8", Offset = "0xEAF1D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010C5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xEAF1E0", Offset = "0xEAF1E0", Length = "0x15C")]
	[Token(Token = "0x60010C6")]
	public RuStoreException(RuStoreError error) { }

	[Address(RVA = "0xEAF468", Offset = "0xEAF468", Length = "0x130")]
	[Token(Token = "0x60010C7")]
	public RuStoreException(string name, RuStorePayErrorCode code) { }

	[Address(RVA = "0xEAF1D8", Offset = "0xEAF1D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010C5")]
	public RuStoreError get_Error() { }

	[Address(RVA = "0xEAF6EC", Offset = "0xEAF6EC", Length = "0xAC")]
	[Token(Token = "0x60010CB")]
	public string GetCancelledPurchaseId() { }

	[Address(RVA = "0xEAF33C", Offset = "0xEAF33C", Length = "0x12C")]
	[Token(Token = "0x60010CC")]
	private static string GetCode(RuStoreError error) { }

	[Address(RVA = "0xEAF5D8", Offset = "0xEAF5D8", Length = "0x84")]
	[Token(Token = "0x60010CD")]
	private static RuStorePayErrorCode GetPaymentErrorCode(RuStoreError error) { }

	[Address(RVA = "0xEAF798", Offset = "0xEAF798", Length = "0xDC")]
	[Token(Token = "0x60010CE")]
	private static RuStorePayErrorCode GetPaymentErrorCode(RuStorePaymentNetworkException exception) { }

	[Address(RVA = "0xEAF598", Offset = "0xEAF598", Length = "0x40")]
	[Token(Token = "0x60010C8")]
	public bool IsAlreadyPaidFailure() { }

	[Address(RVA = "0xEAF68C", Offset = "0xEAF68C", Length = "0x60")]
	[Token(Token = "0x60010CA")]
	public bool IsCancelled() { }

	[Address(RVA = "0xEAF65C", Offset = "0xEAF65C", Length = "0x30")]
	[Token(Token = "0x60010C9")]
	public bool IsNotAuthorized() { }

}

