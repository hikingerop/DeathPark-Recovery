namespace System.Threading.Tasks;

[Token(Token = "0x2000225")]
public class TaskCanceledException : OperationCanceledException
{
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40009F7")]
	private readonly Task _canceledTask; //Field offset: 0x98

	[Address(RVA = "0x1307A64", Offset = "0x1307A64", Length = "0x4C")]
	[Token(Token = "0x60012ED")]
	public TaskCanceledException() { }

	[Address(RVA = "0x1307AB0", Offset = "0x1307AB0", Length = "0x80")]
	[Token(Token = "0x60012EE")]
	public TaskCanceledException(Task task) { }

	[Address(RVA = "0x1307B54", Offset = "0x1307B54", Length = "0x8")]
	[Token(Token = "0x60012EF")]
	protected TaskCanceledException(SerializationInfo info, StreamingContext context) { }

}

