namespace UnityEngine;

[Token(Token = "0x2000002")]
public struct ContactPoint
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	internal Vector3 m_Point; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000002")]
	internal Vector3 m_Normal; //Field offset: 0xC
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000003")]
	internal Vector3 m_Impulse; //Field offset: 0x18
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000004")]
	internal int m_ThisColliderInstanceID; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000005")]
	internal int m_OtherColliderInstanceID; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000006")]
	internal float m_Separation; //Field offset: 0x2C

}

