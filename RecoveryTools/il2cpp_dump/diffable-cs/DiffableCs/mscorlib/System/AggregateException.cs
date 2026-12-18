namespace System;

[DebuggerDisplay("Count = {InnerExceptionCount}")]
[Token(Token = "0x2000087")]
public class AggregateException : Exception
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001DA")]
	private ReadOnlyCollection<Exception> m_innerExceptions; //Field offset: 0x90

	[Token(Token = "0x1700004D")]
	public ReadOnlyCollection<Exception> InnerExceptions
	{
		[Address(RVA = "0x1225488", Offset = "0x1225488", Length = "0x8")]
		[Token(Token = "0x6000397")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public virtual string Message
	{
		[Address(RVA = "0x1225794", Offset = "0x1225794", Length = "0x198")]
		[Token(Token = "0x6000399")]
		 get { } //Length: 408
	}

	[Address(RVA = "0x12244E4", Offset = "0x12244E4", Length = "0x12C")]
	[Token(Token = "0x600038B")]
	public AggregateException() { }

	[Address(RVA = "0x1224610", Offset = "0x1224610", Length = "0x58")]
	[Token(Token = "0x600038C")]
	public AggregateException(IEnumerable<Exception> innerExceptions) { }

	[Address(RVA = "0x1224724", Offset = "0x1224724", Length = "0x58")]
	[Token(Token = "0x600038D")]
	public AggregateException(Exception[] innerExceptions) { }

	[Address(RVA = "0x1224668", Offset = "0x1224668", Length = "0xBC")]
	[Token(Token = "0x600038E")]
	public AggregateException(string message, IEnumerable<Exception> innerExceptions) { }

	[Address(RVA = "0x122477C", Offset = "0x122477C", Length = "0x4")]
	[Token(Token = "0x600038F")]
	public AggregateException(string message, Exception[] innerExceptions) { }

	[Address(RVA = "0x1224780", Offset = "0x1224780", Length = "0x3CC")]
	[Token(Token = "0x6000390")]
	private AggregateException(string message, IList<Exception> innerExceptions) { }

	[Address(RVA = "0x1224B70", Offset = "0x1224B70", Length = "0x58")]
	[Token(Token = "0x6000391")]
	internal AggregateException(IEnumerable<ExceptionDispatchInfo> innerExceptionInfos) { }

	[Address(RVA = "0x1224BC8", Offset = "0x1224BC8", Length = "0xBC")]
	[Token(Token = "0x6000392")]
	internal AggregateException(string message, IEnumerable<ExceptionDispatchInfo> innerExceptionInfos) { }

	[Address(RVA = "0x1224C84", Offset = "0x1224C84", Length = "0x44C")]
	[Token(Token = "0x6000393")]
	private AggregateException(string message, IList<ExceptionDispatchInfo> innerExceptionInfos) { }

	[Address(RVA = "0x12250D0", Offset = "0x12250D0", Length = "0x1CC")]
	[Token(Token = "0x6000394")]
	protected AggregateException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1225490", Offset = "0x1225490", Length = "0x304")]
	[Token(Token = "0x6000398")]
	public AggregateException Flatten() { }

	[Address(RVA = "0x1225488", Offset = "0x1225488", Length = "0x8")]
	[Token(Token = "0x6000397")]
	public ReadOnlyCollection<Exception> get_InnerExceptions() { }

	[Address(RVA = "0x1225794", Offset = "0x1225794", Length = "0x198")]
	[Token(Token = "0x6000399")]
	public virtual string get_Message() { }

	[Address(RVA = "0x12253DC", Offset = "0x12253DC", Length = "0xAC")]
	[Token(Token = "0x6000396")]
	public virtual Exception GetBaseException() { }

	[Address(RVA = "0x122529C", Offset = "0x122529C", Length = "0x140")]
	[Token(Token = "0x6000395")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x122592C", Offset = "0x122592C", Length = "0x210")]
	[Token(Token = "0x600039A")]
	public virtual string ToString() { }

}

