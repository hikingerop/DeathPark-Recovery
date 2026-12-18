namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E0")]
public abstract class RandomNumberGenerator : IDisposable
{

	[Address(RVA = "0x11721DC", Offset = "0x11721DC", Length = "0x8")]
	[Token(Token = "0x600181B")]
	protected RandomNumberGenerator() { }

	[Address(RVA = "0x11721E4", Offset = "0x11721E4", Length = "0x54")]
	[Token(Token = "0x600181C")]
	public static RandomNumberGenerator Create() { }

	[Address(RVA = "0x1172238", Offset = "0x1172238", Length = "0x6C")]
	[Token(Token = "0x600181D")]
	public override void Dispose() { }

	[Address(RVA = "0x11722A4", Offset = "0x11722A4", Length = "0x4")]
	[Token(Token = "0x600181E")]
	protected override void Dispose(bool disposing) { }

	[Token(Token = "0x600181F")]
	public abstract void GetBytes(Byte[] data) { }

}

