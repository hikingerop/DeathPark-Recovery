namespace System.Security.Cryptography;

[Token(Token = "0x2000304")]
public sealed class RNGCryptoServiceProvider : RandomNumberGenerator
{
	[Token(Token = "0x4000CCC")]
	private static object _lock; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CCD")]
	private IntPtr _handle; //Field offset: 0x10

	[Address(RVA = "0x1184A00", Offset = "0x1184A00", Length = "0x78")]
	[Token(Token = "0x600191C")]
	private static RNGCryptoServiceProvider() { }

	[Address(RVA = "0x117DD08", Offset = "0x117DD08", Length = "0x74")]
	[Token(Token = "0x600191D")]
	public RNGCryptoServiceProvider() { }

	[Address(RVA = "0x1184A80", Offset = "0x1184A80", Length = "0x64")]
	[Token(Token = "0x600191E")]
	private void Check() { }

	[Address(RVA = "0x1184DE4", Offset = "0x1184DE4", Length = "0x8")]
	[Token(Token = "0x6001925")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1184D0C", Offset = "0x1184D0C", Length = "0xD8")]
	[Token(Token = "0x6001924")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1184AEC", Offset = "0x1184AEC", Length = "0x220")]
	[Token(Token = "0x6001923")]
	public virtual void GetBytes(Byte[] data) { }

	[Address(RVA = "0x1184AE8", Offset = "0x1184AE8", Length = "0x4")]
	[Token(Token = "0x6001922")]
	private static void RngClose(IntPtr handle) { }

	[Address(RVA = "0x1184AE4", Offset = "0x1184AE4", Length = "0x4")]
	[Token(Token = "0x6001921")]
	private static IntPtr RngGetBytes(IntPtr handle, Byte* data, IntPtr data_length) { }

	[Address(RVA = "0x1184A7C", Offset = "0x1184A7C", Length = "0x4")]
	[Token(Token = "0x6001920")]
	private static IntPtr RngInitialize(Byte* seed, IntPtr seed_length) { }

	[Address(RVA = "0x1184A78", Offset = "0x1184A78", Length = "0x4")]
	[Token(Token = "0x600191F")]
	private static bool RngOpen() { }

}

