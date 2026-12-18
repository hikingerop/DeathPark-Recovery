namespace UnityEngine;

[NativeHeader("Runtime/Interfaces/IRaycast.h")]
[NativeHeader("PhysicsScriptingClasses.h")]
[NativeHeader("Modules/Physics/RaycastHit.h")]
[Token(Token = "0x2000017")]
[UsedByNativeCode]
public struct RaycastHit
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("point")]
	[Token(Token = "0x4000064")]
	internal Vector3 m_Point; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[NativeName("normal")]
	[Token(Token = "0x4000065")]
	internal Vector3 m_Normal; //Field offset: 0xC
	[FieldOffset(Offset = "0x18")]
	[NativeName("faceID")]
	[Token(Token = "0x4000066")]
	internal uint m_FaceID; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[NativeName("distance")]
	[Token(Token = "0x4000067")]
	internal float m_Distance; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[NativeName("uv")]
	[Token(Token = "0x4000068")]
	internal Vector2 m_UV; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[NativeName("collider")]
	[Token(Token = "0x4000069")]
	internal int m_Collider; //Field offset: 0x28

	[Token(Token = "0x17000020")]
	public Collider collider
	{
		[Address(RVA = "0x1AAC518", Offset = "0x1AAC518", Length = "0xAC")]
		[Token(Token = "0x6000084")]
		 get { } //Length: 172
	}

	[Token(Token = "0x17000023")]
	public float distance
	{
		[Address(RVA = "0x1AAC5DC", Offset = "0x1AAC5DC", Length = "0x8")]
		[Token(Token = "0x6000087")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000022")]
	public Vector3 normal
	{
		[Address(RVA = "0x1AAC5D0", Offset = "0x1AAC5D0", Length = "0xC")]
		[Token(Token = "0x6000086")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000021")]
	public Vector3 point
	{
		[Address(RVA = "0x1AAC5C4", Offset = "0x1AAC5C4", Length = "0xC")]
		[Token(Token = "0x6000085")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000025")]
	public Rigidbody rigidbody
	{
		[Address(RVA = "0x1AAC6BC", Offset = "0x1AAC6BC", Length = "0x94")]
		[Token(Token = "0x6000089")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000024")]
	public Transform transform
	{
		[Address(RVA = "0x1AAC5E4", Offset = "0x1AAC5E4", Length = "0xD8")]
		[Token(Token = "0x6000088")]
		 get { } //Length: 216
	}

	[Address(RVA = "0x1AAC518", Offset = "0x1AAC518", Length = "0xAC")]
	[Token(Token = "0x6000084")]
	public Collider get_collider() { }

	[Address(RVA = "0x1AAC5DC", Offset = "0x1AAC5DC", Length = "0x8")]
	[Token(Token = "0x6000087")]
	public float get_distance() { }

	[Address(RVA = "0x1AAC5D0", Offset = "0x1AAC5D0", Length = "0xC")]
	[Token(Token = "0x6000086")]
	public Vector3 get_normal() { }

	[Address(RVA = "0x1AAC5C4", Offset = "0x1AAC5C4", Length = "0xC")]
	[Token(Token = "0x6000085")]
	public Vector3 get_point() { }

	[Address(RVA = "0x1AAC6BC", Offset = "0x1AAC6BC", Length = "0x94")]
	[Token(Token = "0x6000089")]
	public Rigidbody get_rigidbody() { }

	[Address(RVA = "0x1AAC5E4", Offset = "0x1AAC5E4", Length = "0xD8")]
	[Token(Token = "0x6000088")]
	public Transform get_transform() { }

}

