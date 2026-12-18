namespace UnityEngine.Purchasing;

[Token(Token = "0x20000A6")]
internal class StoreConnectionStateService : IStoreConnectionStateService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000105")]
	private Nullable<ConnectionState> m_StoreConnectionState; //Field offset: 0x10

	[Address(RVA = "0x187ECEC", Offset = "0x187ECEC", Length = "0x78")]
	[Token(Token = "0x60001F0")]
	public StoreConnectionStateService() { }

	[Address(RVA = "0x188FA8C", Offset = "0x188FA8C", Length = "0x114")]
	[Token(Token = "0x60001F1")]
	public override ConnectionState GetConnectionState() { }

	[Address(RVA = "0x188FBA0", Offset = "0x188FBA0", Length = "0x70")]
	[Token(Token = "0x60001F2")]
	public override void SetConnectionState(ConnectionState connectionState) { }

}

