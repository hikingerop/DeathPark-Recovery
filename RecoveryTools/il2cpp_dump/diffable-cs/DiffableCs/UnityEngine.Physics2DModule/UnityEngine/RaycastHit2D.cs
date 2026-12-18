namespace UnityEngine;

[NativeClass("RaycastHit2D", "struct RaycastHit2D;")]
[NativeHeader("Runtime/Interfaces/IPhysics2D.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000008")]
public struct RaycastHit2D
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("centroid")]
	[Token(Token = "0x4000027")]
	private Vector2 m_Centroid; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[NativeName("point")]
	[Token(Token = "0x4000028")]
	private Vector2 m_Point; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[NativeName("normal")]
	[Token(Token = "0x4000029")]
	private Vector2 m_Normal; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[NativeName("distance")]
	[Token(Token = "0x400002A")]
	private float m_Distance; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[NativeName("fraction")]
	[Token(Token = "0x400002B")]
	private float m_Fraction; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[NativeName("collider")]
	[Token(Token = "0x400002C")]
	private int m_Collider; //Field offset: 0x20

	[Token(Token = "0x1700000A")]
	public Collider2D collider
	{
		[Address(RVA = "0x1AA7710", Offset = "0x1AA7710", Length = "0xAC")]
		[Token(Token = "0x6000031")]
		 get { } //Length: 172
	}

	[Token(Token = "0x17000009")]
	public float distance
	{
		[Address(RVA = "0x1AA7708", Offset = "0x1AA7708", Length = "0x8")]
		[Token(Token = "0x6000030")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public Vector2 normal
	{
		[Address(RVA = "0x1AA7700", Offset = "0x1AA7700", Length = "0x8")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public Vector2 point
	{
		[Address(RVA = "0x1AA76F8", Offset = "0x1AA76F8", Length = "0x8")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AA7710", Offset = "0x1AA7710", Length = "0xAC")]
	[Token(Token = "0x6000031")]
	public Collider2D get_collider() { }

	[Address(RVA = "0x1AA7708", Offset = "0x1AA7708", Length = "0x8")]
	[Token(Token = "0x6000030")]
	public float get_distance() { }

	[Address(RVA = "0x1AA7700", Offset = "0x1AA7700", Length = "0x8")]
	[Token(Token = "0x600002F")]
	public Vector2 get_normal() { }

	[Address(RVA = "0x1AA76F8", Offset = "0x1AA76F8", Length = "0x8")]
	[Token(Token = "0x600002E")]
	public Vector2 get_point() { }

}

