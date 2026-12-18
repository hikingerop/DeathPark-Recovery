namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002C9")]
public sealed class KeySizes
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C1E")]
	private int m_minSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000C1F")]
	private int m_maxSize; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C20")]
	private int m_skipSize; //Field offset: 0x18

	[Token(Token = "0x1700026A")]
	public int MaxSize
	{
		[Address(RVA = "0x116DF88", Offset = "0x116DF88", Length = "0x8")]
		[Token(Token = "0x60017B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000269")]
	public int MinSize
	{
		[Address(RVA = "0x116DF80", Offset = "0x116DF80", Length = "0x8")]
		[Token(Token = "0x60017B3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700026B")]
	public int SkipSize
	{
		[Address(RVA = "0x116DF90", Offset = "0x116DF90", Length = "0x8")]
		[Token(Token = "0x60017B5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x116DD30", Offset = "0x116DD30", Length = "0x3C")]
	[Token(Token = "0x60017B6")]
	public KeySizes(int minSize, int maxSize, int skipSize) { }

	[Address(RVA = "0x116DF88", Offset = "0x116DF88", Length = "0x8")]
	[Token(Token = "0x60017B4")]
	public int get_MaxSize() { }

	[Address(RVA = "0x116DF80", Offset = "0x116DF80", Length = "0x8")]
	[Token(Token = "0x60017B3")]
	public int get_MinSize() { }

	[Address(RVA = "0x116DF90", Offset = "0x116DF90", Length = "0x8")]
	[Token(Token = "0x60017B5")]
	public int get_SkipSize() { }

	[Address(RVA = "0x116DF98", Offset = "0x116DF98", Length = "0x44")]
	[Token(Token = "0x60017B7")]
	internal bool IsLegal(int keySize) { }

	[Address(RVA = "0x116DFDC", Offset = "0x116DFDC", Length = "0x94")]
	[Token(Token = "0x60017B8")]
	internal static bool IsLegalKeySize(KeySizes[] legalKeys, int size) { }

}

