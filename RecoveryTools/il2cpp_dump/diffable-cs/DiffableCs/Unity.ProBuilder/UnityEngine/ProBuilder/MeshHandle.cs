namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000034")]
internal sealed class MeshHandle
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000AD")]
	private Transform m_Transform; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000AE")]
	private Mesh m_Mesh; //Field offset: 0x18

	[Token(Token = "0x17000041")]
	public Mesh mesh
	{
		[Address(RVA = "0x1804E80", Offset = "0x1804E80", Length = "0x8")]
		[Token(Token = "0x60001BD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1804E88", Offset = "0x1804E88", Length = "0x2C")]
	[Token(Token = "0x60001BE")]
	public MeshHandle(Transform transform, Mesh mesh) { }

	[Address(RVA = "0x1804EB4", Offset = "0x1804EB4", Length = "0x108")]
	[Token(Token = "0x60001BF")]
	public void DrawMeshNow(int submeshIndex) { }

	[Address(RVA = "0x1804E80", Offset = "0x1804E80", Length = "0x8")]
	[Token(Token = "0x60001BD")]
	public Mesh get_mesh() { }

}

