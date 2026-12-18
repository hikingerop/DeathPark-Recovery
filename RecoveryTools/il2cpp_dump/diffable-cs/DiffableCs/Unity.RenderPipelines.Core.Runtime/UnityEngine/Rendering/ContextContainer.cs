namespace UnityEngine.Rendering;

[Token(Token = "0x200002E")]
public class ContextContainer : IDisposable
{
	[Token(Token = "0x2000030")]
	private struct Item
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B3")]
		public ContextItem storage; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000B4")]
		public bool isSet; //Field offset: 0x8

	}

	[Token(Token = "0x200002F")]
	private static class TypeId
	{
		[Token(Token = "0x40000B2")]
		public static uint value; //Field offset: 0x0

		[Address(RVA = "0x107AEF4", Offset = "0x107AEF4", Length = "0x84")]
		[Token(Token = "0x60003F7")]
		private static TypeId`1() { }

	}

	[Token(Token = "0x40000B1")]
	private static uint s_TypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000AF")]
	private Item[] m_Items; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000B0")]
	private List<UInt32> m_ActiveItemIndices; //Field offset: 0x18

	[Address(RVA = "0x18E2F84", Offset = "0x18E2F84", Length = "0xA4")]
	[Token(Token = "0x60003F6")]
	public ContextContainer() { }

	[Address(RVA = "0xF09128", Offset = "0xF09128", Length = "0xAC")]
	[Token(Token = "0x60003F2")]
	public bool Contains() { }

	[Address(RVA = "0x18E2CD4", Offset = "0x18E2CD4", Length = "0x4C")]
	[Token(Token = "0x60003F3")]
	private bool Contains(uint typeId) { }

	[Address(RVA = "0xF091D4", Offset = "0xF091D4", Length = "0x150")]
	[Token(Token = "0x60003F0")]
	public T Create() { }

	[Address(RVA = "0xF09324", Offset = "0xF09324", Length = "0x1D0")]
	[Token(Token = "0x60003F4")]
	private T CreateAndGetData(uint typeId) { }

	[Address(RVA = "0x18E2D20", Offset = "0x18E2D20", Length = "0x264")]
	[Token(Token = "0x60003F5")]
	public override void Dispose() { }

	[Address(RVA = "0xF094F4", Offset = "0xF094F4", Length = "0x194")]
	[Token(Token = "0x60003EF")]
	public T Get() { }

	[Address(RVA = "0xF09688", Offset = "0xF09688", Length = "0x108")]
	[Token(Token = "0x60003F1")]
	public T GetOrCreate() { }

}

