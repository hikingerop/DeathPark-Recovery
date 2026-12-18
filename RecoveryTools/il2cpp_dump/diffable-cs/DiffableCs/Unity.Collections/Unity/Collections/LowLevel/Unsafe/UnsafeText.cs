namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility]
[Token(Token = "0x2000057")]
public struct UnsafeText : IDisposable, IUTF8Bytes, INativeList<Byte>, IIndexable<Byte>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C6")]
	internal UntypedUnsafeList m_UntypedListData; //Field offset: 0x0

	[Token(Token = "0x1700001C")]
	public bool IsCreated
	{
		[Address(RVA = "0x17AA2D8", Offset = "0x17AA2D8", Length = "0x64")]
		[IsReadOnly]
		[Token(Token = "0x60000A6")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700001D")]
	public override int Length
	{
		[Address(RVA = "0x17AA3AC", Offset = "0x17AA3AC", Length = "0x60")]
		[IsReadOnly]
		[Token(Token = "0x60000AA")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x17AA33C", Offset = "0x17AA33C", Length = "0x68")]
	[Token(Token = "0x60000A8")]
	public override void Dispose() { }

	[Address(RVA = "0x17A9B18", Offset = "0x17A9B18", Length = "0xA4")]
	[Token(Token = "0x60000A7")]
	internal static void Free(UnsafeText* data) { }

	[Address(RVA = "0x17AA2D8", Offset = "0x17AA2D8", Length = "0x64")]
	[IsReadOnly]
	[Token(Token = "0x60000A6")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x17AA3AC", Offset = "0x17AA3AC", Length = "0x60")]
	[IsReadOnly]
	[Token(Token = "0x60000AA")]
	public override int get_Length() { }

	[Address(RVA = "0x17AA3A4", Offset = "0x17AA3A4", Length = "0x8")]
	[Token(Token = "0x60000A9")]
	public override Byte* GetUnsafePtr() { }

	[Address(RVA = "0x17AA40C", Offset = "0x17AA40C", Length = "0xB8")]
	[ExcludeFromBurstCompatTesting("Returns managed string")]
	[Token(Token = "0x60000AB")]
	public virtual string ToString() { }

}

