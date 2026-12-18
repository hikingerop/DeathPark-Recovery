namespace UnityEngine.Events;

[Token(Token = "0x20001C9")]
internal abstract class BaseInvokableCall
{

	[Address(RVA = "0x1A42820", Offset = "0x1A42820", Length = "0x8")]
	[Token(Token = "0x6000CBE")]
	protected BaseInvokableCall() { }

	[Address(RVA = "0x1A42828", Offset = "0x1A42828", Length = "0xF4")]
	[Token(Token = "0x6000CBF")]
	protected BaseInvokableCall(object target, MethodInfo function) { }

	[Address(RVA = "0x1A4291C", Offset = "0x1A4291C", Length = "0xA4")]
	[Token(Token = "0x6000CC2")]
	protected static bool AllowInvoke(Delegate delegate) { }

	[Token(Token = "0x6000CC3")]
	public abstract bool Find(object targetObj, MethodInfo method) { }

	[Token(Token = "0x6000CC0")]
	public abstract void Invoke(Object[] args) { }

	[Address(RVA = "0xF02FB8", Offset = "0xF02FB8", Length = "0x144")]
	[Token(Token = "0x6000CC1")]
	protected static void ThrowOnInvalidArg(object arg) { }

}

