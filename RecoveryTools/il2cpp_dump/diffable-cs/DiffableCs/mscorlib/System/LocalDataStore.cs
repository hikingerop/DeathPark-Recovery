namespace System;

[Token(Token = "0x200014F")]
internal sealed class LocalDataStore
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004CF")]
	private LocalDataStoreElement[] m_DataTable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004D0")]
	private LocalDataStoreMgr m_Manager; //Field offset: 0x18

	[Address(RVA = "0x12C0038", Offset = "0x12C0038", Length = "0x70")]
	[Token(Token = "0x6000CE8")]
	public LocalDataStore(LocalDataStoreMgr mgr, int InitialCapacity) { }

	[Address(RVA = "0x12BFFD8", Offset = "0x12BFFD8", Length = "0x18")]
	[Token(Token = "0x6000CE9")]
	internal void Dispose() { }

	[Address(RVA = "0x12C0640", Offset = "0x12C0640", Length = "0x48")]
	[Token(Token = "0x6000CEC")]
	internal void FreeData(int slot, long cookie) { }

	[Address(RVA = "0x12C01B4", Offset = "0x12C01B4", Length = "0xC4")]
	[Token(Token = "0x6000CEA")]
	public object GetData(LocalDataStoreSlot slot) { }

	[Address(RVA = "0x12C03B4", Offset = "0x12C03B4", Length = "0x28C")]
	[Token(Token = "0x6000CED")]
	private LocalDataStoreElement PopulateElement(LocalDataStoreSlot slot) { }

	[Address(RVA = "0x12C02E4", Offset = "0x12C02E4", Length = "0xD0")]
	[Token(Token = "0x6000CEB")]
	public void SetData(LocalDataStoreSlot slot, object data) { }

}

