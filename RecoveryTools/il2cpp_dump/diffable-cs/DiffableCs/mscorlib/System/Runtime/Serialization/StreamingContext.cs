namespace System.Runtime.Serialization;

[ComVisible(True)]
[IsReadOnly]
[Token(Token = "0x20003D2")]
public struct StreamingContext
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000EE0")]
	internal readonly object m_additionalContext; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000EE1")]
	internal readonly StreamingContextStates m_state; //Field offset: 0x8

	[Token(Token = "0x170003D7")]
	public object Context
	{
		[Address(RVA = "0x11C1E00", Offset = "0x11C1E00", Length = "0x8")]
		[Token(Token = "0x6001DDB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D8")]
	public StreamingContextStates State
	{
		[Address(RVA = "0x11C1EC0", Offset = "0x11C1EC0", Length = "0x8")]
		[Token(Token = "0x6001DDE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11C1DE8", Offset = "0x11C1DE8", Length = "0xC")]
	[Token(Token = "0x6001DD9")]
	public StreamingContext(StreamingContextStates state) { }

	[Address(RVA = "0x11C1DF4", Offset = "0x11C1DF4", Length = "0xC")]
	[Token(Token = "0x6001DDA")]
	public StreamingContext(StreamingContextStates state, object additional) { }

	[Address(RVA = "0x11C1E08", Offset = "0x11C1E08", Length = "0xB0")]
	[Token(Token = "0x6001DDC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11C1E00", Offset = "0x11C1E00", Length = "0x8")]
	[Token(Token = "0x6001DDB")]
	public object get_Context() { }

	[Address(RVA = "0x11C1EC0", Offset = "0x11C1EC0", Length = "0x8")]
	[Token(Token = "0x6001DDE")]
	public StreamingContextStates get_State() { }

	[Address(RVA = "0x11C1EB8", Offset = "0x11C1EB8", Length = "0x8")]
	[Token(Token = "0x6001DDD")]
	public virtual int GetHashCode() { }

}

