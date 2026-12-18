namespace UnityEngine.Events;

[Token(Token = "0x20001CA")]
internal class InvokableCall : BaseInvokableCall
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000685")]
	private UnityAction Delegate; //Field offset: 0x10

	[Token(Token = "0x14000005")]
	private event UnityAction Delegate
	{
		[Address(RVA = "0x1A429C0", Offset = "0x1A429C0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000CC4")]
		private add { } //Length: 156
		[Address(RVA = "0x1A42A5C", Offset = "0x1A42A5C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000CC5")]
		private remove { } //Length: 156
	}

	[Address(RVA = "0x1A42AF8", Offset = "0x1A42AF8", Length = "0xD4")]
	[Token(Token = "0x6000CC6")]
	public InvokableCall(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x1A42BCC", Offset = "0x1A42BCC", Length = "0x2C")]
	[Token(Token = "0x6000CC7")]
	public InvokableCall(UnityAction action) { }

	[Address(RVA = "0x1A429C0", Offset = "0x1A429C0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000CC4")]
	private void add_Delegate(UnityAction value) { }

	[Address(RVA = "0x1A42C70", Offset = "0x1A42C70", Length = "0x4C")]
	[Token(Token = "0x6000CCA")]
	public virtual bool Find(object targetObj, MethodInfo method) { }

	[Address(RVA = "0x1A42BF8", Offset = "0x1A42BF8", Length = "0x3C")]
	[Token(Token = "0x6000CC8")]
	public virtual void Invoke(Object[] args) { }

	[Address(RVA = "0x1A42C34", Offset = "0x1A42C34", Length = "0x3C")]
	[Token(Token = "0x6000CC9")]
	public void Invoke() { }

	[Address(RVA = "0x1A42A5C", Offset = "0x1A42A5C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000CC5")]
	private void remove_Delegate(UnityAction value) { }

}

