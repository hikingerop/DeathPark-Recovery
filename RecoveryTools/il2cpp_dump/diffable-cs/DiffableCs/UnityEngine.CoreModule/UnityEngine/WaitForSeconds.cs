namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x200019D")]
public sealed class WaitForSeconds : YieldInstruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000616")]
	internal float m_Seconds; //Field offset: 0x10

	[Address(RVA = "0x1A39AE0", Offset = "0x1A39AE0", Length = "0x28")]
	[Token(Token = "0x6000B44")]
	public WaitForSeconds(float seconds) { }

}

