namespace System.Threading.Tasks;

[Token(Token = "0x2000227")]
public class TaskSchedulerException : Exception
{

	[Address(RVA = "0x1307B5C", Offset = "0x1307B5C", Length = "0x70")]
	[Token(Token = "0x60012FD")]
	public TaskSchedulerException() { }

	[Address(RVA = "0x1307BCC", Offset = "0x1307BCC", Length = "0x80")]
	[Token(Token = "0x60012FE")]
	public TaskSchedulerException(Exception innerException) { }

	[Address(RVA = "0x1307C4C", Offset = "0x1307C4C", Length = "0x80")]
	[Token(Token = "0x60012FF")]
	protected TaskSchedulerException(SerializationInfo info, StreamingContext context) { }

}

