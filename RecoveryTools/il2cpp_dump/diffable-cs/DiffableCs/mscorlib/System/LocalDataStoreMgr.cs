namespace System;

[Token(Token = "0x2000151")]
internal sealed class LocalDataStoreMgr
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004D4")]
	private Boolean[] m_SlotInfoTable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004D5")]
	private int m_FirstAvailableSlot; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004D6")]
	private List<LocalDataStore> m_ManagedLocalDataStores; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40004D7")]
	private Dictionary<String, LocalDataStoreSlot> m_KeyToSlotMap; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40004D8")]
	private long m_CookieGenerator; //Field offset: 0x30

	[Address(RVA = "0x12C1050", Offset = "0x12C1050", Length = "0xEC")]
	[Token(Token = "0x6000CFC")]
	public LocalDataStoreMgr() { }

	[Address(RVA = "0x12C0AB4", Offset = "0x12C0AB4", Length = "0x244")]
	[Token(Token = "0x6000CF5")]
	public LocalDataStoreSlot AllocateDataSlot() { }

	[Address(RVA = "0x12C0CF8", Offset = "0x12C0CF8", Length = "0x124")]
	[Token(Token = "0x6000CF6")]
	public LocalDataStoreSlot AllocateNamedDataSlot(string name) { }

	[Address(RVA = "0x12C0940", Offset = "0x12C0940", Length = "0x174")]
	[Token(Token = "0x6000CF3")]
	public LocalDataStoreHolder CreateLocalDataStore() { }

	[Address(RVA = "0x12C00A8", Offset = "0x12C00A8", Length = "0x10C")]
	[Token(Token = "0x6000CF4")]
	public void DeleteLocalDataStore(LocalDataStore store) { }

	[Address(RVA = "0x12C0798", Offset = "0x12C0798", Length = "0x1A8")]
	[Token(Token = "0x6000CF9")]
	internal void FreeDataSlot(int slot, long cookie) { }

	[Address(RVA = "0x12C0F44", Offset = "0x12C0F44", Length = "0x10C")]
	[Token(Token = "0x6000CF8")]
	public void FreeNamedDataSlot(string name) { }

	[Address(RVA = "0x12C0E1C", Offset = "0x12C0E1C", Length = "0x128")]
	[Token(Token = "0x6000CF7")]
	public LocalDataStoreSlot GetNamedDataSlot(string name) { }

	[Address(RVA = "0x12C0688", Offset = "0x12C0688", Length = "0x18")]
	[Token(Token = "0x6000CFB")]
	internal int GetSlotTableLength() { }

	[Address(RVA = "0x12C0278", Offset = "0x12C0278", Length = "0x6C")]
	[Token(Token = "0x6000CFA")]
	public void ValidateSlot(LocalDataStoreSlot slot) { }

}

