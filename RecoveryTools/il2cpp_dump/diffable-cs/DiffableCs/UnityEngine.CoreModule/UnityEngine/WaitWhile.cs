namespace UnityEngine;

[Token(Token = "0x20001A0")]
public sealed class WaitWhile : CustomYieldInstruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400061C")]
	private readonly Func<Boolean> m_Predicate; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400061D")]
	private readonly Action m_TimeoutCallback; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400061E")]
	private readonly WaitTimeoutMode m_TimeoutMode; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400061F")]
	private readonly double m_MaxExecutionTime; //Field offset: 0x28

	[Token(Token = "0x170001CC")]
	public virtual bool keepWaiting
	{
		[Address(RVA = "0x1A39C18", Offset = "0x1A39C18", Length = "0xF0")]
		[Token(Token = "0x6000B4A")]
		 get { } //Length: 240
	}

	[Address(RVA = "0x1A39D08", Offset = "0x1A39D08", Length = "0x30")]
	[Token(Token = "0x6000B4B")]
	public WaitWhile(Func<Boolean> predicate) { }

	[Address(RVA = "0x1A39C18", Offset = "0x1A39C18", Length = "0xF0")]
	[Token(Token = "0x6000B4A")]
	public virtual bool get_keepWaiting() { }

	[Address(RVA = "0x1A39D38", Offset = "0x1A39D38", Length = "0x54")]
	[Token(Token = "0x6000B4C")]
	private double GetTime() { }

}

