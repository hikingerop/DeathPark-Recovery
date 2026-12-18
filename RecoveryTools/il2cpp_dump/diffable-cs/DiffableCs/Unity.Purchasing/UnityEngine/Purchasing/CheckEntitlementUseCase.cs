namespace UnityEngine.Purchasing;

[Token(Token = "0x2000077")]
internal class CheckEntitlementUseCase : ICheckEntitlementUseCase, IStoreCheckEntitlementCallback
{
	[CompilerGenerated]
	[Token(Token = "0x2000078")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000BE")]
		public ProductDefinition productDefinition; //Field offset: 0x10

		[Address(RVA = "0x188C6A0", Offset = "0x188C6A0", Length = "0x8")]
		[Token(Token = "0x6000179")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x188C6A8", Offset = "0x188C6A8", Length = "0x3C")]
		[Token(Token = "0x600017A")]
		internal bool <GetMatchingRequest>b__0(CheckEntitlementRequest request) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000BC")]
	private readonly IStore m_Store; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000BD")]
	private readonly List<CheckEntitlementRequest> m_OngoingRequests; //Field offset: 0x18

	[Address(RVA = "0x188C2A4", Offset = "0x188C2A4", Length = "0x100")]
	[Preserve]
	[Token(Token = "0x6000176")]
	internal CheckEntitlementUseCase(IStore storeResponsible) { }

	[Address(RVA = "0x188C5B8", Offset = "0x188C5B8", Length = "0xE8")]
	[Token(Token = "0x6000178")]
	private CheckEntitlementRequest GetMatchingRequest(ProductDefinition productDefinition) { }

	[Address(RVA = "0x188C3A4", Offset = "0x188C3A4", Length = "0x214")]
	[Token(Token = "0x6000177")]
	public override void OnCheckEntitlement(ProductDefinition productDefinition, EntitlementStatus status, string message = null) { }

}

