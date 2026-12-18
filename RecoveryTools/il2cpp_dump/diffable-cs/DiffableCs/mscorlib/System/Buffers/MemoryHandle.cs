namespace System.Buffers;

[Token(Token = "0x20005FE")]
public struct MemoryHandle : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001816")]
	private Void* _pointer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001817")]
	private GCHandle _handle; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001818")]
	private IPinnable _pinnable; //Field offset: 0x10

	[CLSCompliant(False)]
	[Token(Token = "0x17000730")]
	public Void* Pointer
	{
		[Address(RVA = "0x12554E8", Offset = "0x12554E8", Length = "0x8")]
		[Token(Token = "0x6002CF5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12554DC", Offset = "0x12554DC", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002CF4")]
	public MemoryHandle(Void* pointer, GCHandle handle = null, IPinnable pinnable = null) { }

	[Address(RVA = "0x12554F0", Offset = "0x12554F0", Length = "0xBC")]
	[Token(Token = "0x6002CF6")]
	public override void Dispose() { }

	[Address(RVA = "0x12554E8", Offset = "0x12554E8", Length = "0x8")]
	[Token(Token = "0x6002CF5")]
	public Void* get_Pointer() { }

}

