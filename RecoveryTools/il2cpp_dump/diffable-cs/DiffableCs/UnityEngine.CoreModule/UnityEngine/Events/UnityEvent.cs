namespace UnityEngine.Events;

[Token(Token = "0x20001D6")]
public class UnityEvent : UnityEventBase
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400069D")]
	private Object[] m_InvokeArray; //Field offset: 0x28

	[Address(RVA = "0x1A4470C", Offset = "0x1A4470C", Length = "0x8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D03")]
	public UnityEvent() { }

	[Address(RVA = "0x1A44714", Offset = "0x1A44714", Length = "0x2C")]
	[Token(Token = "0x6000D04")]
	public void AddListener(UnityAction call) { }

	[Address(RVA = "0x1A447E8", Offset = "0x1A447E8", Length = "0x64")]
	[Token(Token = "0x6000D06")]
	protected virtual MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	[Address(RVA = "0x1A4484C", Offset = "0x1A4484C", Length = "0x68")]
	[Token(Token = "0x6000D07")]
	internal virtual BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x1A44740", Offset = "0x1A44740", Length = "0x64")]
	[Token(Token = "0x6000D08")]
	private static BaseInvokableCall GetDelegate(UnityAction action) { }

	[Address(RVA = "0x1A448B4", Offset = "0x1A448B4", Length = "0x19C")]
	[Token(Token = "0x6000D09")]
	public void Invoke() { }

	[Address(RVA = "0x1A447A4", Offset = "0x1A447A4", Length = "0x44")]
	[Token(Token = "0x6000D05")]
	public void RemoveListener(UnityAction call) { }

}

