namespace System;

[ComVisible(True)]
[Token(Token = "0x2000150")]
public sealed class LocalDataStoreSlot
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004D1")]
	private LocalDataStoreMgr m_mgr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004D2")]
	private int m_slot; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004D3")]
	private long m_cookie; //Field offset: 0x20

	[Token(Token = "0x1700011C")]
	internal long Cookie
	{
		[Address(RVA = "0x12C06F0", Offset = "0x12C06F0", Length = "0x8")]
		[Token(Token = "0x6000CF1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700011A")]
	internal LocalDataStoreMgr Manager
	{
		[Address(RVA = "0x12C06E0", Offset = "0x12C06E0", Length = "0x8")]
		[Token(Token = "0x6000CEF")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700011B")]
	internal int Slot
	{
		[Address(RVA = "0x12C06E8", Offset = "0x12C06E8", Length = "0x8")]
		[Token(Token = "0x6000CF0")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x12C06A0", Offset = "0x12C06A0", Length = "0x40")]
	[Token(Token = "0x6000CEE")]
	internal LocalDataStoreSlot(LocalDataStoreMgr mgr, int slot, long cookie) { }

	[Address(RVA = "0x12C06F8", Offset = "0x12C06F8", Length = "0xA0")]
	[Token(Token = "0x6000CF2")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x12C06F0", Offset = "0x12C06F0", Length = "0x8")]
	[Token(Token = "0x6000CF1")]
	internal long get_Cookie() { }

	[Address(RVA = "0x12C06E0", Offset = "0x12C06E0", Length = "0x8")]
	[Token(Token = "0x6000CEF")]
	internal LocalDataStoreMgr get_Manager() { }

	[Address(RVA = "0x12C06E8", Offset = "0x12C06E8", Length = "0x8")]
	[Token(Token = "0x6000CF0")]
	internal int get_Slot() { }

}

