namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200051A")]
internal class DetachedAllocator : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010CF")]
	private TempAllocator<Vertex> m_VertsPool; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010D0")]
	private TempAllocator<UInt16> m_IndexPool; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010D1")]
	private List<MeshWriteData> m_MeshWriteDataPool; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010D2")]
	private int m_MeshWriteDataCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40010D3")]
	private bool m_Disposed; //Field offset: 0x2C

	[Address(RVA = "0x1BC687C", Offset = "0x1BC687C", Length = "0x130")]
	[Token(Token = "0x6002493")]
	public DetachedAllocator() { }

	[Address(RVA = "0x1BC69AC", Offset = "0x1BC69AC", Length = "0x64")]
	[Token(Token = "0x6002494")]
	public override void Dispose() { }

	[Address(RVA = "0x1BC6A10", Offset = "0x1BC6A10", Length = "0x90")]
	[Token(Token = "0x6002495")]
	protected void Dispose(bool disposing) { }

}

