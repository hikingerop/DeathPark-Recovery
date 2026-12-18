namespace System.Threading.Tasks;

[Token(Token = "0x200025F")]
public class UnobservedTaskExceptionEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A9F")]
	private AggregateException m_exception; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AA0")]
	internal bool m_observed; //Field offset: 0x18

	[Address(RVA = "0x1312DF8", Offset = "0x1312DF8", Length = "0x6C")]
	[Token(Token = "0x6001475")]
	public UnobservedTaskExceptionEventArgs(AggregateException exception) { }

}

