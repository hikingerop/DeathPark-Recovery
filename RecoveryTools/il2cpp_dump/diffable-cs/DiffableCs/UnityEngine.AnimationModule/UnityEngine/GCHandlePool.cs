namespace UnityEngine;

[Token(Token = "0x200000B")]
internal class GCHandlePool
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001E")]
	private GCHandle[] m_handles; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001F")]
	private int m_current; //Field offset: 0x18

	[Address(RVA = "0x19E3CC0", Offset = "0x19E3CC0", Length = "0x5C")]
	[Token(Token = "0x6000034")]
	public GCHandlePool() { }

	[Address(RVA = "0x19E3D1C", Offset = "0x19E3D1C", Length = "0xEC")]
	[Token(Token = "0x6000035")]
	public void Free(GCHandle h) { }

}

