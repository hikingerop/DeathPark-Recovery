namespace System.Threading.Tasks;

[Token(Token = "0x200024F")]
internal sealed class ContinuationTaskFromResultTask : Task
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A7E")]
	private Task<TAntecedentResult> m_antecedent; //Field offset: 0x0

	[Address(RVA = "0xFB7544", Offset = "0xFB7544", Length = "0xBC")]
	[Token(Token = "0x600141F")]
	public ContinuationTaskFromResultTask`1(Task<TAntecedentResult> antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }

	[Address(RVA = "0xFB7600", Offset = "0xFB7600", Length = "0xF4")]
	[Token(Token = "0x6001420")]
	internal virtual void InnerInvoke() { }

}

