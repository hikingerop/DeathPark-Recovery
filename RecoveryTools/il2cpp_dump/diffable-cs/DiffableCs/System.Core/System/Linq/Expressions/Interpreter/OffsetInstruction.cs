namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20000EA")]
internal abstract class OffsetInstruction : Instruction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400021D")]
	protected int _offset; //Field offset: 0x10

	[Token(Token = "0x17000157")]
	public abstract Instruction[] Cache
	{
		[Token(Token = "0x60005DB")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x13DF904", Offset = "0x13DF904", Length = "0x10")]
	[Token(Token = "0x60005DF")]
	protected OffsetInstruction() { }

	[Address(RVA = "0x13DF6F4", Offset = "0x13DF6F4", Length = "0x7C")]
	[Token(Token = "0x60005DC")]
	public Instruction Fixup(int offset) { }

	[Token(Token = "0x60005DB")]
	public abstract Instruction[] get_Cache() { }

	[Address(RVA = "0x13DF770", Offset = "0x13DF770", Length = "0xC8")]
	[Token(Token = "0x60005DD")]
	public virtual string ToDebugString(int instructionIndex, object cookie, Func<Int32, Int32> labelIndexer, IReadOnlyList<Object> objects) { }

	[Address(RVA = "0x13DF838", Offset = "0x13DF838", Length = "0xCC")]
	[Token(Token = "0x60005DE")]
	public virtual string ToString() { }

}

