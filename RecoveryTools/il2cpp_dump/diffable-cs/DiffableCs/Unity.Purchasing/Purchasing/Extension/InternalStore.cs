namespace Purchasing.Extension;

[Token(Token = "0x200000B")]
internal abstract class InternalStore : Store, IInternalStore, IStore
{
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000003")]
	internal IStoreConnectionStateService StoreConnectionStateService; //Field offset: 0x58

	[Address(RVA = "0x187EC8C", Offset = "0x187EC8C", Length = "0x60")]
	[Token(Token = "0x600001B")]
	protected InternalStore() { }

	[Address(RVA = "0x187ED64", Offset = "0x187ED64", Length = "0xA0")]
	[Token(Token = "0x600001C")]
	public override ConnectionState GetStoreConnectionState() { }

	[Address(RVA = "0x187EE04", Offset = "0x187EE04", Length = "0xAC")]
	[Token(Token = "0x600001D")]
	public override void SetStoreConnectionState(ConnectionState connectionState) { }

}

