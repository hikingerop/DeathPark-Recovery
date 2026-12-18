namespace System.Threading.Tasks;

[Token(Token = "0x2000250")]
internal sealed class ContinuationResultTaskFromResultTask : Task<TResult>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A7F")]
	private Task<TAntecedentResult> m_antecedent; //Field offset: 0x0

	[Address(RVA = "0xFB7004", Offset = "0xFB7004", Length = "0xF4")]
	[Token(Token = "0x6001421")]
	public ContinuationResultTaskFromResultTask`2(Task<TAntecedentResult> antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }

	[Address(RVA = "0xFB70F8", Offset = "0xFB70F8", Length = "0x1AC")]
	[Token(Token = "0x6001422")]
	internal virtual void InnerInvoke() { }

}

