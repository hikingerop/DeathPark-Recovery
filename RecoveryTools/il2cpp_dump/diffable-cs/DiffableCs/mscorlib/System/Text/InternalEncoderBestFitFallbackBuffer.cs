namespace System.Text;

[Token(Token = "0x200027A")]
internal sealed class InternalEncoderBestFitFallbackBuffer : EncoderFallbackBuffer
{
	[Token(Token = "0x4000AE0")]
	private static object s_InternalSyncObject; //Field offset: 0x0
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000ADC")]
	private char _cBestFit; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000ADD")]
	private InternalEncoderBestFitFallback _oFallback; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000ADE")]
	private int _iCount; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000ADF")]
	private int _iSize; //Field offset: 0x44

	[Token(Token = "0x17000213")]
	private static object InternalSyncObject
	{
		[Address(RVA = "0x1319C4C", Offset = "0x1319C4C", Length = "0x94")]
		[Token(Token = "0x6001505")]
		private get { } //Length: 148
	}

	[Token(Token = "0x17000214")]
	public virtual int Remaining
	{
		[Address(RVA = "0x1319FEC", Offset = "0x1319FEC", Length = "0xC")]
		[Token(Token = "0x600150B")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1319A3C", Offset = "0x1319A3C", Length = "0x128")]
	[Token(Token = "0x6001506")]
	public InternalEncoderBestFitFallbackBuffer(InternalEncoderBestFitFallback fallback) { }

	[Address(RVA = "0x1319CE8", Offset = "0x1319CE8", Length = "0x30")]
	[Token(Token = "0x6001507")]
	public virtual bool Fallback(char charUnknown, int index) { }

	[Address(RVA = "0x1319DEC", Offset = "0x1319DEC", Length = "0x194")]
	[Token(Token = "0x6001508")]
	public virtual bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	[Address(RVA = "0x1319C4C", Offset = "0x1319C4C", Length = "0x94")]
	[Token(Token = "0x6001505")]
	private static object get_InternalSyncObject() { }

	[Address(RVA = "0x1319FEC", Offset = "0x1319FEC", Length = "0xC")]
	[Token(Token = "0x600150B")]
	public virtual int get_Remaining() { }

	[Address(RVA = "0x1319F80", Offset = "0x1319F80", Length = "0x40")]
	[Token(Token = "0x6001509")]
	public virtual char GetNextChar() { }

	[Address(RVA = "0x1319FC0", Offset = "0x1319FC0", Length = "0x2C")]
	[Token(Token = "0x600150A")]
	public virtual bool MovePrevious() { }

	[Address(RVA = "0x1319FF8", Offset = "0x1319FF8", Length = "0x14")]
	[Token(Token = "0x600150C")]
	public virtual void Reset() { }

	[Address(RVA = "0x1319D18", Offset = "0x1319D18", Length = "0xD4")]
	[Token(Token = "0x600150D")]
	private char TryBestFit(char cUnknown) { }

}

