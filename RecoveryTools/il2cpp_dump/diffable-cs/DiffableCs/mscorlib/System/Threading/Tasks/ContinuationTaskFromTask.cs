namespace System.Threading.Tasks;

[Token(Token = "0x200024D")]
internal sealed class ContinuationTaskFromTask : Task
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A7C")]
	private Task m_antecedent; //Field offset: 0x50

	[Address(RVA = "0x130EDF8", Offset = "0x130EDF8", Length = "0xB4")]
	[Token(Token = "0x600141B")]
	public ContinuationTaskFromTask(Task antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }

	[Address(RVA = "0x1311910", Offset = "0x1311910", Length = "0xD0")]
	[Token(Token = "0x600141C")]
	internal virtual void InnerInvoke() { }

}

