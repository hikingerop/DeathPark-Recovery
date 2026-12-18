namespace UnityEngine.Events;

[Token(Token = "0x20001D8")]
public class UnityEvent : UnityEventBase
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400069E")]
	private Object[] m_InvokeArray; //Field offset: 0x0

	[Address(RVA = "0x107E76C", Offset = "0x107E76C", Length = "0xC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D0C")]
	public UnityEvent`1() { }

	[Address(RVA = "0x107E778", Offset = "0x107E778", Length = "0x3C")]
	[Token(Token = "0x6000D0D")]
	public void AddListener(UnityAction<T0> call) { }

	[Address(RVA = "0x107E7F8", Offset = "0x107E7F8", Length = "0xE4")]
	[Token(Token = "0x6000D0F")]
	protected virtual MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	[Address(RVA = "0x107E8DC", Offset = "0x107E8DC", Length = "0x60")]
	[Token(Token = "0x6000D10")]
	internal virtual BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x107E93C", Offset = "0x107E93C", Length = "0x8C")]
	[Token(Token = "0x6000D11")]
	private static BaseInvokableCall GetDelegate(UnityAction<T0> action) { }

	[Address(RVA = "0x107E9C8", Offset = "0x107E9C8", Length = "0x354")]
	[Token(Token = "0x6000D12")]
	public void Invoke(T0 arg0) { }

	[Address(RVA = "0x107E7B4", Offset = "0x107E7B4", Length = "0x44")]
	[Token(Token = "0x6000D0E")]
	public void RemoveListener(UnityAction<T0> call) { }

}

