namespace UnityEngine.Rendering;

[Token(Token = "0x2000332")]
[UsedByNativeCode]
public struct ShadowSplitData : IEquatable<ShadowSplitData>
{
	[CompilerGenerated]
	[Token(Token = "0x2000333")]
	[UnsafeValueType]
	internal struct <m_CullingPlanes>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D6")]
		public byte FixedElementField; //Field offset: 0x0

	}

	[Token(Token = "0x40009CF")]
	public static readonly int maximumCullingPlaneCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009D0")]
	private int m_CullingPlaneCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[FixedBuffer(typeof(byte), 160)]
	[Token(Token = "0x40009D1")]
	internal <m_CullingPlanes>e__FixedBuffer m_CullingPlanes; //Field offset: 0x4
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40009D2")]
	private Vector4 m_CullingSphere; //Field offset: 0xA4
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40009D3")]
	private float m_ShadowCascadeBlendCullingFactor; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40009D4")]
	private float m_CullingNearPlane; //Field offset: 0xB8
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x40009D5")]
	private Matrix4x4 m_CullingMatrix; //Field offset: 0xBC

	[Token(Token = "0x170002C9")]
	public int cullingPlaneCount
	{
		[Address(RVA = "0x1A69230", Offset = "0x1A69230", Length = "0x8")]
		[Token(Token = "0x6001223")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A6947C", Offset = "0x1A6947C", Length = "0x4C")]
	[Token(Token = "0x6001228")]
	private static ShadowSplitData() { }

	[Address(RVA = "0x1A68EB8", Offset = "0x1A68EB8", Length = "0x174")]
	[Token(Token = "0x6001225")]
	public override bool Equals(ShadowSplitData other) { }

	[Address(RVA = "0x1A69380", Offset = "0x1A69380", Length = "0xFC")]
	[Token(Token = "0x6001226")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A69230", Offset = "0x1A69230", Length = "0x8")]
	[Token(Token = "0x6001223")]
	public int get_cullingPlaneCount() { }

	[Address(RVA = "0x1A69238", Offset = "0x1A69238", Length = "0x148")]
	[Token(Token = "0x6001224")]
	public Plane GetCullingPlane(int index) { }

	[Address(RVA = "0x1A691B4", Offset = "0x1A691B4", Length = "0x7C")]
	[Token(Token = "0x6001227")]
	public virtual int GetHashCode() { }

}

