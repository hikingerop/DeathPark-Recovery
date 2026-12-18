namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x2000008")]
public class ControllerColliderHit
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000018")]
	internal CharacterController m_Controller; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000019")]
	internal Collider m_Collider; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001A")]
	internal Vector3 m_Point; //Field offset: 0x20
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400001B")]
	internal Vector3 m_Normal; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400001C")]
	internal Vector3 m_MoveDirection; //Field offset: 0x38
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400001D")]
	internal float m_MoveLength; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400001E")]
	internal int m_Push; //Field offset: 0x48

	[Token(Token = "0x17000004")]
	public Collider collider
	{
		[Address(RVA = "0x1AA82C0", Offset = "0x1AA82C0", Length = "0x8")]
		[Token(Token = "0x600000A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public Vector3 moveDirection
	{
		[Address(RVA = "0x1AA82C8", Offset = "0x1AA82C8", Length = "0xC")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1AA82C0", Offset = "0x1AA82C0", Length = "0x8")]
	[Token(Token = "0x600000A")]
	public Collider get_collider() { }

	[Address(RVA = "0x1AA82C8", Offset = "0x1AA82C8", Length = "0xC")]
	[Token(Token = "0x600000B")]
	public Vector3 get_moveDirection() { }

}

