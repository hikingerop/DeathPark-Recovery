namespace UnityEngine;

[NativeHeader("Modules/Animation/AnimatorInfo.h")]
[RequiredByNativeCode]
[Token(Token = "0x200000E")]
public struct AnimatorStateInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000026")]
	private int m_Name; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000027")]
	private int m_Path; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000028")]
	private int m_FullPath; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000029")]
	private float m_NormalizedTime; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002A")]
	private float m_Length; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400002B")]
	private float m_Speed; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002C")]
	private float m_SpeedMultiplier; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400002D")]
	private int m_Tag; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002E")]
	private int m_Loop; //Field offset: 0x20

}

