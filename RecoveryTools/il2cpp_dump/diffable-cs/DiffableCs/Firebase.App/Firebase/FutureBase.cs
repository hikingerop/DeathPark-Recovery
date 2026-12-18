namespace Firebase;

[Token(Token = "0x200000A")]
internal class FutureBase : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000019")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001A")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Address(RVA = "0xED3514", Offset = "0xED3514", Length = "0x54")]
	[Token(Token = "0x6000017")]
	internal FutureBase(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xED35F8", Offset = "0xED35F8", Length = "0x6C")]
	[Token(Token = "0x6000019")]
	public override void Dispose() { }

	[Address(RVA = "0xED3664", Offset = "0xED3664", Length = "0x1A0")]
	[Token(Token = "0x600001A")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xED3BD4", Offset = "0xED3BD4", Length = "0xC8")]
	[Token(Token = "0x600001C")]
	public int error() { }

	[Address(RVA = "0xED3D18", Offset = "0xED3D18", Length = "0xC8")]
	[Token(Token = "0x600001D")]
	public string error_message() { }

	[Address(RVA = "0xED3568", Offset = "0xED3568", Length = "0x90")]
	[Token(Token = "0x6000018")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xED3880", Offset = "0xED3880", Length = "0xC8")]
	[Token(Token = "0x600001B")]
	public FutureStatus status() { }

}

