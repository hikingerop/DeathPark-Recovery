namespace UnityEngine.Purchasing.Models;

[Token(Token = "0x2000081")]
internal class GoogleBillingResult : IGoogleBillingResult
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000180")]
	private readonly GoogleBillingResponseCode <responseCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000181")]
	private readonly string <debugMessage>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000007")]
	public override string debugMessage
	{
		[Address(RVA = "0x18CDA48", Offset = "0x18CDA48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000233")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	public override GoogleBillingResponseCode responseCode
	{
		[Address(RVA = "0x18CDA40", Offset = "0x18CDA40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000232")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18CDA50", Offset = "0x18CDA50", Length = "0x19C")]
	[Token(Token = "0x6000234")]
	internal GoogleBillingResult(AndroidJavaObject billingResult) { }

	[Address(RVA = "0x18CDA48", Offset = "0x18CDA48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000233")]
	public override string get_debugMessage() { }

	[Address(RVA = "0x18CDA40", Offset = "0x18CDA40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000232")]
	public override GoogleBillingResponseCode get_responseCode() { }

}

