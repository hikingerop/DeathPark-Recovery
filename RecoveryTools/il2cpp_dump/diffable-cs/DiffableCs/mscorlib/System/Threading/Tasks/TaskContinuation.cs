namespace System.Threading.Tasks;

[Token(Token = "0x2000251")]
internal abstract class TaskContinuation
{

	[Address(RVA = "0x1311B24", Offset = "0x1311B24", Length = "0x8")]
	[Token(Token = "0x6001425")]
	protected TaskContinuation() { }

	[Address(RVA = "0x13119E0", Offset = "0x13119E0", Length = "0x144")]
	[Token(Token = "0x6001424")]
	protected static void InlineIfPossibleOrElseQueue(Task task, bool needsProtection) { }

	[Token(Token = "0x6001423")]
	internal abstract void Run(Task completedTask, bool bCanInlineContinuationTask) { }

}

