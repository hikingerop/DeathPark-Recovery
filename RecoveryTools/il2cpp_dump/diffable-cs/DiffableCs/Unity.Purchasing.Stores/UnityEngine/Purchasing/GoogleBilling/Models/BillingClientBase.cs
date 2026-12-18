namespace UnityEngine.Purchasing.GoogleBilling.Models;

[Token(Token = "0x2000096")]
internal abstract class BillingClientBase : IBillingClientBase
{
	[Token(Token = "0x400019F")]
	private static AndroidJavaClass s_BillingClientClass; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400019C")]
	private AndroidJavaObject <m_BillingClient>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400019D")]
	protected string m_ObfuscatedAccountId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400019E")]
	protected string m_ObfuscatedProfileId; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001A0")]
	private readonly IUtil <m_Util>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001A1")]
	private readonly ITelemetryDiagnostics <m_TelemetryDiagnostics>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x17000016")]
	protected AndroidJavaObject m_BillingClient
	{
		[Address(RVA = "0x18D1C60", Offset = "0x18D1C60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000287")]
		 get { } //Length: 8
		[Address(RVA = "0x18D1C68", Offset = "0x18D1C68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000288")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	protected ITelemetryDiagnostics m_TelemetryDiagnostics
	{
		[Address(RVA = "0x18D1C78", Offset = "0x18D1C78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600028A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	protected IUtil m_Util
	{
		[Address(RVA = "0x18D1C70", Offset = "0x18D1C70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000289")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18CE774", Offset = "0x18CE774", Length = "0x2C")]
	[Token(Token = "0x600028B")]
	protected BillingClientBase(IUtil util, ITelemetryDiagnostics telemetryDiagnostics) { }

	[Address(RVA = "0x18D1C60", Offset = "0x18D1C60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000287")]
	protected AndroidJavaObject get_m_BillingClient() { }

	[Address(RVA = "0x18D1C78", Offset = "0x18D1C78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600028A")]
	protected ITelemetryDiagnostics get_m_TelemetryDiagnostics() { }

	[Address(RVA = "0x18D1C70", Offset = "0x18D1C70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000289")]
	protected IUtil get_m_Util() { }

	[Address(RVA = "0x18CE7A0", Offset = "0x18CE7A0", Length = "0xA4")]
	[Token(Token = "0x600028D")]
	internal static AndroidJavaClass GetBillingClientClass() { }

	[Address(RVA = "0x18D1C68", Offset = "0x18D1C68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000288")]
	protected void set_m_BillingClient(AndroidJavaObject value) { }

	[Address(RVA = "0x18D1C80", Offset = "0x18D1C80", Length = "0xC4")]
	[Token(Token = "0x600028C")]
	public override void StartConnection(IBillingClientStateListener billingClientStateListener) { }

}

