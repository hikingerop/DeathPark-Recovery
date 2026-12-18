namespace UnityEngine.Events;

[Token(Token = "0x20001CE")]
internal class InvokableCall : BaseInvokableCall
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000689")]
	private UnityAction<T1, T2, T3, T4> Delegate; //Field offset: 0x0

	[Address(RVA = "0x1001A10", Offset = "0x1001A10", Length = "0x108")]
	[Token(Token = "0x6000CD8")]
	public InvokableCall`4(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x1001E74", Offset = "0x1001E74", Length = "0x4C")]
	[Token(Token = "0x6000CDA")]
	public virtual bool Find(object targetObj, MethodInfo method) { }

	[Address(RVA = "0x1001B18", Offset = "0x1001B18", Length = "0x35C")]
	[Token(Token = "0x6000CD9")]
	public virtual void Invoke(Object[] args) { }

}

