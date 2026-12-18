namespace UnityEngine.Events;

[Token(Token = "0x20001DA")]
public class UnityEvent : UnityEventBase
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400069F")]
	private Object[] m_InvokeArray; //Field offset: 0x0

	[Address(RVA = "0x107ED1C", Offset = "0x107ED1C", Length = "0xC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D15")]
	public UnityEvent`2() { }

	[Address(RVA = "0x107ED28", Offset = "0x107ED28", Length = "0x124")]
	[Token(Token = "0x6000D16")]
	protected virtual MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	[Address(RVA = "0x107EE4C", Offset = "0x107EE4C", Length = "0x60")]
	[Token(Token = "0x6000D17")]
	internal virtual BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

}

