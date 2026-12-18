namespace UnityEngine.Purchasing.Registration;

[Token(Token = "0x200007A")]
internal class IapCoreInitializeCallback : IInitializablePackage
{
	[CompilerGenerated]
	[Token(Token = "0x200007B")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000179")]
		public CoreRegistry registry; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400017A")]
		public ITelemetryMetricsInstanceWrapper metricsInstanceWrapper; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400017B")]
		public ITelemetryDiagnosticsInstanceWrapper diagnosticsInstanceWrapper; //Field offset: 0x20

		[Address(RVA = "0x18C99F4", Offset = "0x18C99F4", Length = "0x8")]
		[Token(Token = "0x6000221")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x18C9E88", Offset = "0x18C9E88", Length = "0x1C")]
		[Token(Token = "0x6000222")]
		internal void <Initialize>b__0() { }

	}


	[Address(RVA = "0x18C97D4", Offset = "0x18C97D4", Length = "0x8")]
	[Token(Token = "0x6000220")]
	public IapCoreInitializeCallback() { }

	[Address(RVA = "0x18C99FC", Offset = "0x18C99FC", Length = "0x2C")]
	[Token(Token = "0x600021D")]
	private static void CacheInitializedEnvironment(CoreRegistry registry) { }

	[Address(RVA = "0x18C9A28", Offset = "0x18C9A28", Length = "0x174")]
	[Token(Token = "0x600021E")]
	private static string GetCurrentEnvironment(CoreRegistry registry) { }

	[Address(RVA = "0x18C97DC", Offset = "0x18C97DC", Length = "0x218")]
	[Token(Token = "0x600021C")]
	public override Task Initialize(CoreRegistry registry) { }

	[Address(RVA = "0x18C9B9C", Offset = "0x18C9B9C", Length = "0x2EC")]
	[Token(Token = "0x600021F")]
	private static void InitializeTelemetryComponents(ITelemetryMetricsInstanceWrapper metricsInstanceWrapper, ITelemetryDiagnosticsInstanceWrapper diagnosticsInstanceWrapper) { }

	[Address(RVA = "0x18C9640", Offset = "0x18C9640", Length = "0x194")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x600021B")]
	private static void Register() { }

}

