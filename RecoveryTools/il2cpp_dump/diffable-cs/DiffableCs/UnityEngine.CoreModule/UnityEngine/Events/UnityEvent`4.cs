namespace UnityEngine.Events;

[Token(Token = "0x20001DE")]
public class UnityEvent : UnityEventBase
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006A1")]
	private Object[] m_InvokeArray; //Field offset: 0x0

	[Address(RVA = "0x107F07C", Offset = "0x107F07C", Length = "0xC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D1F")]
	public UnityEvent`4() { }

	[Address(RVA = "0x107F088", Offset = "0x107F088", Length = "0x1A4")]
	[Token(Token = "0x6000D20")]
	protected virtual MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	[Address(RVA = "0x107F22C", Offset = "0x107F22C", Length = "0x60")]
	[Token(Token = "0x6000D21")]
	internal virtual BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

}

