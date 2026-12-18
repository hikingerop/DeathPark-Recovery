namespace System.Threading.Tasks;

[Token(Token = "0x200024E")]
internal sealed class ContinuationResultTaskFromTask : Task<TResult>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A7D")]
	private Task m_antecedent; //Field offset: 0x0

	[Address(RVA = "0xFB72A4", Offset = "0xFB72A4", Length = "0xF4")]
	[Token(Token = "0x600141D")]
	public ContinuationResultTaskFromTask`1(Task antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }

	[Address(RVA = "0xFB7398", Offset = "0xFB7398", Length = "0x1AC")]
	[Token(Token = "0x600141E")]
	internal virtual void InnerInvoke() { }

}

