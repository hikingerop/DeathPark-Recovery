namespace UnityEngine.Events;

[Token(Token = "0x20001CC")]
internal class InvokableCall : BaseInvokableCall
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000687")]
	private UnityAction<T1, T2> Delegate; //Field offset: 0x0

	[Address(RVA = "0x100127C", Offset = "0x100127C", Length = "0x108")]
	[Token(Token = "0x6000CD2")]
	public InvokableCall`2(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x10015B0", Offset = "0x10015B0", Length = "0x4C")]
	[Token(Token = "0x6000CD4")]
	public virtual bool Find(object targetObj, MethodInfo method) { }

	[Address(RVA = "0x1001384", Offset = "0x1001384", Length = "0x22C")]
	[Token(Token = "0x6000CD3")]
	public virtual void Invoke(Object[] args) { }

}

