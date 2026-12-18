namespace UnityEngine.Experimental.GlobalIllumination;

[Token(Token = "0x2000379")]
[UsedByNativeCode]
public struct LightDataGI
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BBF")]
	public int instanceID; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000BC0")]
	public int cookieID; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000BC1")]
	public float cookieScale; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000BC2")]
	public LinearColor color; //Field offset: 0xC
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000BC3")]
	public LinearColor indirectColor; //Field offset: 0x1C
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000BC4")]
	public Quaternion orientation; //Field offset: 0x2C
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000BC5")]
	public Vector3 position; //Field offset: 0x3C
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000BC6")]
	public float range; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000BC7")]
	public float coneAngle; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BC8")]
	public float innerConeAngle; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000BC9")]
	public float shape0; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BCA")]
	public float shape1; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000BCB")]
	public LightType type; //Field offset: 0x5C
	[FieldOffset(Offset = "0x5D")]
	[Token(Token = "0x4000BCC")]
	public LightMode mode; //Field offset: 0x5D
	[FieldOffset(Offset = "0x5E")]
	[Token(Token = "0x4000BCD")]
	public byte shadow; //Field offset: 0x5E
	[FieldOffset(Offset = "0x5F")]
	[Token(Token = "0x4000BCE")]
	public FalloffType falloff; //Field offset: 0x5F

	[Address(RVA = "0x1A6E228", Offset = "0x1A6E228", Length = "0x70")]
	[Token(Token = "0x60012BF")]
	public void Init(ref DirectionalLight light, ref Cookie cookie) { }

	[Address(RVA = "0x1A6E298", Offset = "0x1A6E298", Length = "0x78")]
	[Token(Token = "0x60012C0")]
	public void Init(ref PointLight light, ref Cookie cookie) { }

	[Address(RVA = "0x1A6E310", Offset = "0x1A6E310", Length = "0x7C")]
	[Token(Token = "0x60012C1")]
	public void Init(ref SpotLight light, ref Cookie cookie) { }

	[Address(RVA = "0x1A6E38C", Offset = "0x1A6E38C", Length = "0x74")]
	[Token(Token = "0x60012C2")]
	public void Init(ref RectangleLight light, ref Cookie cookie) { }

	[Address(RVA = "0x1A6E400", Offset = "0x1A6E400", Length = "0x78")]
	[Token(Token = "0x60012C3")]
	public void Init(ref DiscLight light, ref Cookie cookie) { }

	[Address(RVA = "0x1A6E478", Offset = "0x1A6E478", Length = "0x10")]
	[Token(Token = "0x60012C4")]
	public void InitNoBake(int lightInstanceID) { }

}

