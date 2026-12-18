namespace System.Security.Principal;

[ComVisible(True)]
[Token(Token = "0x2000315")]
public class WindowsImpersonationContext : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D09")]
	private IntPtr _token; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D0A")]
	private bool undo; //Field offset: 0x18

	[Address(RVA = "0x1187F74", Offset = "0x1187F74", Length = "0x88")]
	[Token(Token = "0x600198E")]
	internal WindowsImpersonationContext(IntPtr token) { }

	[Address(RVA = "0x11885A8", Offset = "0x11885A8", Length = "0x4")]
	[Token(Token = "0x6001991")]
	private static bool CloseToken(IntPtr token) { }

	[Address(RVA = "0x11884D4", Offset = "0x11884D4", Length = "0x10")]
	[ComVisible(False)]
	[Token(Token = "0x600198F")]
	public override void Dispose() { }

	[Address(RVA = "0x11884CC", Offset = "0x11884CC", Length = "0x4")]
	[Token(Token = "0x6001992")]
	private static IntPtr DuplicateToken(IntPtr token) { }

	[Address(RVA = "0x11885A4", Offset = "0x11885A4", Length = "0x4")]
	[Token(Token = "0x6001994")]
	private static bool RevertToSelf() { }

	[Address(RVA = "0x11884D0", Offset = "0x11884D0", Length = "0x4")]
	[Token(Token = "0x6001993")]
	private static bool SetCurrentToken(IntPtr token) { }

	[Address(RVA = "0x11884E4", Offset = "0x11884E4", Length = "0xC0")]
	[Token(Token = "0x6001990")]
	public void Undo() { }

}

