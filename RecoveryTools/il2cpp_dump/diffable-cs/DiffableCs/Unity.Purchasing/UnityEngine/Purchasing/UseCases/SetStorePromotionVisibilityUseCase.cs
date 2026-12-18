namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000131")]
internal class SetStorePromotionVisibilityUseCase : ISetStorePromotionVisibilityUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A6")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002A7")]
	private readonly ITelemetryDiagnostics m_TelemetryDiagnostics; //Field offset: 0x18

	[Address(RVA = "0x18D5868", Offset = "0x18D5868", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x60003AC")]
	internal SetStorePromotionVisibilityUseCase(INativeAppleStore nativeStore, ITelemetryDiagnostics telemetryDiagnostics) { }

}

