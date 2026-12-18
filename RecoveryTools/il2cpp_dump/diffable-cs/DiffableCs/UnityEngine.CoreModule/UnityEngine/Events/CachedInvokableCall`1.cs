namespace UnityEngine.Events;

[Token(Token = "0x20001CF")]
internal class CachedInvokableCall : InvokableCall<T>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400068A")]
	private readonly T m_Arg1; //Field offset: 0x0

	[Address(RVA = "0xFA1AB8", Offset = "0xFA1AB8", Length = "0xCC")]
	[Token(Token = "0x6000CDB")]
	public CachedInvokableCall`1(object target, MethodInfo theFunction, T argument) { }

	[Address(RVA = "0xFA1B84", Offset = "0xFA1B84", Length = "0x100")]
	[Token(Token = "0x6000CDC")]
	public virtual void Invoke(Object[] args) { }

	[Address(RVA = "0xFA1C84", Offset = "0xFA1C84", Length = "0x100")]
	[Token(Token = "0x6000CDD")]
	public virtual void Invoke(T arg0) { }

}

