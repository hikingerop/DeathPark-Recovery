namespace Microsoft.Win32.SafeHandles;

[Token(Token = "0x2000059")]
internal sealed class SafePasswordHandle : SafeHandle
{

	[Token(Token = "0x1700002F")]
	public virtual bool IsInvalid
	{
		[Address(RVA = "0x1140F0C", Offset = "0x1140F0C", Length = "0x24")]
		[Token(Token = "0x60001E5")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1140E28", Offset = "0x1140E28", Length = "0x3C")]
	[Token(Token = "0x60001E2")]
	public SafePasswordHandle(string password) { }

	[Address(RVA = "0x1140D74", Offset = "0x1140D74", Length = "0x58")]
	[Token(Token = "0x60001E0")]
	private IntPtr CreateHandle(string password) { }

	[Address(RVA = "0x1140E9C", Offset = "0x1140E9C", Length = "0x70")]
	[Token(Token = "0x60001E4")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1140DCC", Offset = "0x1140DCC", Length = "0x5C")]
	[Token(Token = "0x60001E1")]
	private void FreeHandle() { }

	[Address(RVA = "0x1140F0C", Offset = "0x1140F0C", Length = "0x24")]
	[Token(Token = "0x60001E5")]
	public virtual bool get_IsInvalid() { }

	[Address(RVA = "0x1140F30", Offset = "0x1140F30", Length = "0x5C")]
	[Token(Token = "0x60001E6")]
	internal string Mono_DangerousGetString() { }

	[Address(RVA = "0x1140E64", Offset = "0x1140E64", Length = "0x38")]
	[Token(Token = "0x60001E3")]
	protected virtual bool ReleaseHandle() { }

}

