namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002DB")]
public interface ICryptoTransform : IDisposable
{

	[Token(Token = "0x17000274")]
	public bool CanTransformMultipleBlocks
	{
		[Token(Token = "0x60017FF")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000272")]
	public int InputBlockSize
	{
		[Token(Token = "0x60017FD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000273")]
	public int OutputBlockSize
	{
		[Token(Token = "0x60017FE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60017FF")]
	public bool get_CanTransformMultipleBlocks() { }

	[Token(Token = "0x60017FD")]
	public int get_InputBlockSize() { }

	[Token(Token = "0x60017FE")]
	public int get_OutputBlockSize() { }

	[Token(Token = "0x6001800")]
	public int TransformBlock(Byte[] inputBuffer, int inputOffset, int inputCount, Byte[] outputBuffer, int outputOffset) { }

	[Token(Token = "0x6001801")]
	public Byte[] TransformFinalBlock(Byte[] inputBuffer, int inputOffset, int inputCount) { }

}

