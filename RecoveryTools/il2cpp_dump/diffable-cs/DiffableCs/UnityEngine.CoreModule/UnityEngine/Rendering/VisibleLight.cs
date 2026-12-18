namespace UnityEngine.Rendering;

[Token(Token = "0x200033D")]
[UsedByNativeCode]
public struct VisibleLight : IEquatable<VisibleLight>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A26")]
	private LightType m_LightType; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000A27")]
	private Color m_FinalColor; //Field offset: 0x4
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000A28")]
	private Rect m_ScreenRect; //Field offset: 0x14
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000A29")]
	private Matrix4x4 m_LocalToWorldMatrix; //Field offset: 0x24
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000A2A")]
	private float m_Range; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A2B")]
	private float m_SpotAngle; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000A2C")]
	private int m_InstanceId; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000A2D")]
	private VisibleLightFlags m_Flags; //Field offset: 0x70

	[Address(RVA = "0x1A6A044", Offset = "0x1A6A044", Length = "0x1A4")]
	[Token(Token = "0x600125A")]
	public override bool Equals(VisibleLight other) { }

	[Address(RVA = "0x1A6A1E8", Offset = "0x1A6A1E8", Length = "0x90")]
	[Token(Token = "0x600125B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A6A278", Offset = "0x1A6A278", Length = "0xFC")]
	[Token(Token = "0x600125C")]
	public virtual int GetHashCode() { }

}

