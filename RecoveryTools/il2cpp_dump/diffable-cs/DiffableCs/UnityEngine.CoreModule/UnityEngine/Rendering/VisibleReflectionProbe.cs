namespace UnityEngine.Rendering;

[Token(Token = "0x200033F")]
[UsedByNativeCode]
public struct VisibleReflectionProbe : IEquatable<VisibleReflectionProbe>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A32")]
	private Bounds m_Bounds; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A33")]
	private Matrix4x4 m_LocalToWorldMatrix; //Field offset: 0x18
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A34")]
	private Vector4 m_HdrData; //Field offset: 0x58
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A35")]
	private Vector3 m_Center; //Field offset: 0x68
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000A36")]
	private float m_BlendDistance; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A37")]
	private int m_Importance; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000A38")]
	private int m_BoxProjection; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A39")]
	private int m_InstanceId; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000A3A")]
	private int m_TextureId; //Field offset: 0x84

	[Address(RVA = "0x1A6A374", Offset = "0x1A6A374", Length = "0x188")]
	[Token(Token = "0x600125D")]
	public override bool Equals(VisibleReflectionProbe other) { }

	[Address(RVA = "0x1A6A4FC", Offset = "0x1A6A4FC", Length = "0x90")]
	[Token(Token = "0x600125E")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A6A58C", Offset = "0x1A6A58C", Length = "0x1A8")]
	[Token(Token = "0x600125F")]
	public virtual int GetHashCode() { }

}

