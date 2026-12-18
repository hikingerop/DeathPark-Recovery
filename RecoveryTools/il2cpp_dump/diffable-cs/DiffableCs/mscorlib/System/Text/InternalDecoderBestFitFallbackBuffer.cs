namespace System.Text;

[Token(Token = "0x200026F")]
internal sealed class InternalDecoderBestFitFallbackBuffer : DecoderFallbackBuffer
{
	[Token(Token = "0x4000AC9")]
	private static object s_InternalSyncObject; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AC5")]
	private char _cBestFit; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000AC6")]
	private int _iCount; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AC7")]
	private int _iSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AC8")]
	private InternalDecoderBestFitFallback _oFallback; //Field offset: 0x30

	[Token(Token = "0x17000202")]
	private static object InternalSyncObject
	{
		[Address(RVA = "0x1317508", Offset = "0x1317508", Length = "0x94")]
		[Token(Token = "0x60014B5")]
		private get { } //Length: 148
	}

	[Token(Token = "0x17000203")]
	public virtual int Remaining
	{
		[Address(RVA = "0x1317770", Offset = "0x1317770", Length = "0xC")]
		[Token(Token = "0x60014B9")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1317314", Offset = "0x1317314", Length = "0x128")]
	[Token(Token = "0x60014B6")]
	public InternalDecoderBestFitFallbackBuffer(InternalDecoderBestFitFallback fallback) { }

	[Address(RVA = "0x13175A4", Offset = "0x13175A4", Length = "0x40")]
	[Token(Token = "0x60014B7")]
	public virtual bool Fallback(Byte[] bytesUnknown, int index) { }

	[Address(RVA = "0x1317508", Offset = "0x1317508", Length = "0x94")]
	[Token(Token = "0x60014B5")]
	private static object get_InternalSyncObject() { }

	[Address(RVA = "0x1317770", Offset = "0x1317770", Length = "0xC")]
	[Token(Token = "0x60014B9")]
	public virtual int get_Remaining() { }

	[Address(RVA = "0x1317730", Offset = "0x1317730", Length = "0x40")]
	[Token(Token = "0x60014B8")]
	public virtual char GetNextChar() { }

	[Address(RVA = "0x131778C", Offset = "0x131778C", Length = "0x8")]
	[Token(Token = "0x60014BB")]
	internal virtual int InternalFallback(Byte[] bytes, Byte* pBytes) { }

	[Address(RVA = "0x131777C", Offset = "0x131777C", Length = "0x10")]
	[Token(Token = "0x60014BA")]
	public virtual void Reset() { }

	[Address(RVA = "0x13175E4", Offset = "0x13175E4", Length = "0x14C")]
	[Token(Token = "0x60014BC")]
	private char TryBestFit(Byte[] bytesCheck) { }

}

