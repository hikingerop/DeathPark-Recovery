namespace System.Security;

[MonoTODO("work in progress - encryption is missing")]
[Token(Token = "0x20002A7")]
public sealed class SecureString : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B73")]
	private int length; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000B74")]
	private bool disposed; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B75")]
	private Byte[] data; //Field offset: 0x18

	[Token(Token = "0x1700024F")]
	public int Length
	{
		[Address(RVA = "0x11659C0", Offset = "0x11659C0", Length = "0x5C")]
		[Token(Token = "0x6001714")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x11656E4", Offset = "0x11656E4", Length = "0x24")]
	[Token(Token = "0x6001712")]
	public SecureString() { }

	[Address(RVA = "0x1165884", Offset = "0x1165884", Length = "0x138")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001713")]
	public SecureString(Char* value, int length) { }

	[Address(RVA = "0x1165708", Offset = "0x1165708", Length = "0x17C")]
	[Token(Token = "0x6001718")]
	private void Alloc(int length, bool realloc) { }

	[Address(RVA = "0x1165A54", Offset = "0x1165A54", Length = "0x4")]
	[Token(Token = "0x6001717")]
	private void Decrypt() { }

	[Address(RVA = "0x1165A1C", Offset = "0x1165A1C", Length = "0x38")]
	[Token(Token = "0x6001715")]
	public override void Dispose() { }

	[Address(RVA = "0x11659BC", Offset = "0x11659BC", Length = "0x4")]
	[Token(Token = "0x6001716")]
	private void Encrypt() { }

	[Address(RVA = "0x11659C0", Offset = "0x11659C0", Length = "0x5C")]
	[Token(Token = "0x6001714")]
	public int get_Length() { }

	[Address(RVA = "0x1165A58", Offset = "0x1165A58", Length = "0xB0")]
	[Token(Token = "0x6001719")]
	internal Byte[] GetBuffer() { }

}

