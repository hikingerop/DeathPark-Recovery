namespace System.Net.Sockets;

[Token(Token = "0x20002B5")]
internal sealed class SafeSocketHandle : SafeHandleMinusOneIsInvalid
{
	[Token(Token = "0x4000C6E")]
	private static bool THROW_ON_ABORT_RETRIES; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C6B")]
	private List<Thread> blocking_threads; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C6C")]
	private Dictionary<Thread, StackTrace> threads_stacktraces; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C6D")]
	private bool in_cleanup; //Field offset: 0x30

	[Address(RVA = "0x16D4AE8", Offset = "0x16D4AE8", Length = "0x94")]
	[Token(Token = "0x60011F4")]
	private static SafeSocketHandle() { }

	[Address(RVA = "0x16C7654", Offset = "0x16C7654", Length = "0xC4")]
	[Token(Token = "0x60011F0")]
	public SafeSocketHandle(IntPtr preexistingHandle, bool ownsHandle) { }

	[Address(RVA = "0x16CAC14", Offset = "0x16CAC14", Length = "0x140")]
	[Token(Token = "0x60011F2")]
	public void RegisterForBlockingSyscall() { }

	[Address(RVA = "0x16D4274", Offset = "0x16D4274", Length = "0x688")]
	[Token(Token = "0x60011F1")]
	protected virtual bool ReleaseHandle() { }

	[Address(RVA = "0x16D48FC", Offset = "0x16D48FC", Length = "0x1EC")]
	[Token(Token = "0x60011F3")]
	public void UnRegisterForBlockingSyscall() { }

}

