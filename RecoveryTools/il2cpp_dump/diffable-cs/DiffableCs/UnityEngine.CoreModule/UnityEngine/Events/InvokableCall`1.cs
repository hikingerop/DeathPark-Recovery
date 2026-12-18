namespace UnityEngine.Events;

[Token(Token = "0x20001CB")]
internal class InvokableCall : BaseInvokableCall
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000686")]
	private UnityAction<T1> Delegate; //Field offset: 0x0

	[Token(Token = "0x14000006")]
	protected event UnityAction<T1> Delegate
	{
		[Address(RVA = "0x1000D3C", Offset = "0x1000D3C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000CCB")]
		 add { } //Length: 176
		[Address(RVA = "0x1000DEC", Offset = "0x1000DEC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000CCC")]
		 remove { } //Length: 176
	}

	[Address(RVA = "0x1000E9C", Offset = "0x1000E9C", Length = "0xD4")]
	[Token(Token = "0x6000CCD")]
	public InvokableCall`1(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x1000F70", Offset = "0x1000F70", Length = "0x3C")]
	[Token(Token = "0x6000CCE")]
	public InvokableCall`1(UnityAction<T1> action) { }

	[Address(RVA = "0x1000D3C", Offset = "0x1000D3C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000CCB")]
	protected void add_Delegate(UnityAction<T1> value) { }

	[Address(RVA = "0x1001230", Offset = "0x1001230", Length = "0x4C")]
	[Token(Token = "0x6000CD1")]
	public virtual bool Find(object targetObj, MethodInfo method) { }

	[Address(RVA = "0x1000FAC", Offset = "0x1000FAC", Length = "0x190")]
	[Token(Token = "0x6000CCF")]
	public virtual void Invoke(Object[] args) { }

	[Address(RVA = "0x100113C", Offset = "0x100113C", Length = "0xF4")]
	[Token(Token = "0x6000CD0")]
	public override void Invoke(T1 args0) { }

	[Address(RVA = "0x1000DEC", Offset = "0x1000DEC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000CCC")]
	protected void remove_Delegate(UnityAction<T1> value) { }

}

