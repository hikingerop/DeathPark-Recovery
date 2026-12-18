namespace UnityEngine.Events;

[Token(Token = "0x20001DC")]
public class UnityEvent : UnityEventBase
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006A0")]
	private Object[] m_InvokeArray; //Field offset: 0x0

	[Address(RVA = "0x107EEAC", Offset = "0x107EEAC", Length = "0xC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D1A")]
	public UnityEvent`3() { }

	[Address(RVA = "0x107EEB8", Offset = "0x107EEB8", Length = "0x164")]
	[Token(Token = "0x6000D1B")]
	protected virtual MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	[Address(RVA = "0x107F01C", Offset = "0x107F01C", Length = "0x60")]
	[Token(Token = "0x6000D1C")]
	internal virtual BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

}

