namespace UnityEngine.Events;

[Token(Token = "0x20001CD")]
internal class InvokableCall : BaseInvokableCall
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000688")]
	private UnityAction<T1, T2, T3> Delegate; //Field offset: 0x0

	[Address(RVA = "0x10015FC", Offset = "0x10015FC", Length = "0x108")]
	[Token(Token = "0x6000CD5")]
	public InvokableCall`3(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x10019C4", Offset = "0x10019C4", Length = "0x4C")]
	[Token(Token = "0x6000CD7")]
	public virtual bool Find(object targetObj, MethodInfo method) { }

	[Address(RVA = "0x1001704", Offset = "0x1001704", Length = "0x2C0")]
	[Token(Token = "0x6000CD6")]
	public virtual void Invoke(Object[] args) { }

}

