namespace UnityEngine.Rendering;

[Token(Token = "0x200031F")]
public struct LODParameters : IEquatable<LODParameters>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000968")]
	private int m_IsOrthographic; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000969")]
	private Vector3 m_CameraPosition; //Field offset: 0x4
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400096A")]
	private float m_FieldOfView; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400096B")]
	private float m_OrthoSize; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400096C")]
	private int m_CameraPixelHeight; //Field offset: 0x18

	[Address(RVA = "0x1A63114", Offset = "0x1A63114", Length = "0xA4")]
	[Token(Token = "0x6001190")]
	public override bool Equals(LODParameters other) { }

	[Address(RVA = "0x1A644E4", Offset = "0x1A644E4", Length = "0x90")]
	[Token(Token = "0x6001191")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A634F0", Offset = "0x1A634F0", Length = "0x94")]
	[Token(Token = "0x6001192")]
	public virtual int GetHashCode() { }

}

