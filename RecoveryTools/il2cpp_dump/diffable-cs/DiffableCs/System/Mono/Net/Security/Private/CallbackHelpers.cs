namespace Mono.Net.Security.Private;

[Token(Token = "0x2000065")]
internal static class CallbackHelpers
{
	[CompilerGenerated]
	[Token(Token = "0x2000066")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400012B")]
		public RemoteCertificateValidationCallback callback; //Field offset: 0x10

		[Address(RVA = "0x143315C", Offset = "0x143315C", Length = "0x8")]
		[Token(Token = "0x600016B")]
		public <>c__DisplayClass0_0() { }

		[Address(RVA = "0x143316C", Offset = "0x143316C", Length = "0x20")]
		[Token(Token = "0x600016C")]
		internal bool <PublicToMono>b__0(string h, X509Certificate c, X509Chain ch, MonoSslPolicyErrors e) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000067")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400012C")]
		public MonoLocalCertificateSelectionCallback callback; //Field offset: 0x10

		[Address(RVA = "0x1433164", Offset = "0x1433164", Length = "0x8")]
		[Token(Token = "0x600016D")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0x143318C", Offset = "0x143318C", Length = "0x20")]
		[Token(Token = "0x600016E")]
		internal X509Certificate <MonoToInternal>b__0(string t, X509CertificateCollection lc, X509Certificate rc, String[] ai) { }

	}


	[Address(RVA = "0x142D950", Offset = "0x142D950", Length = "0xAC")]
	[Token(Token = "0x600016A")]
	internal static LocalCertSelectionCallback MonoToInternal(MonoLocalCertificateSelectionCallback callback) { }

	[Address(RVA = "0x143266C", Offset = "0x143266C", Length = "0xAC")]
	[Token(Token = "0x6000169")]
	internal static MonoRemoteCertificateValidationCallback PublicToMono(RemoteCertificateValidationCallback callback) { }

}

