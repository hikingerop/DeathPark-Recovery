namespace System.Threading;

[Token(Token = "0x20001F7")]
internal struct ExecutionContextSwitcher
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400094F")]
	internal Reader outerEC; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000950")]
	internal bool outerECBelongsToScope; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000951")]
	internal object hecsw; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000952")]
	internal Thread thread; //Field offset: 0x18

	[Address(RVA = "0x12FE008", Offset = "0x12FE008", Length = "0x88")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60011A6")]
	internal void Undo() { }

	[Address(RVA = "0x12FDF80", Offset = "0x12FDF80", Length = "0x88")]
	[HandleProcessCorruptedStateExceptions]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60011A5")]
	internal bool UndoNoThrow() { }

}

