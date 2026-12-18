namespace UnityEngine.Events;

[Token(Token = "0x20001D3")]
internal class InvokableCallList
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000696")]
	private readonly List<BaseInvokableCall> m_PersistentCalls; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000697")]
	private readonly List<BaseInvokableCall> m_RuntimeCalls; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000698")]
	private List<BaseInvokableCall> m_ExecutingCalls; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000699")]
	private bool m_NeedsUpdate; //Field offset: 0x28

	[Address(RVA = "0x1A43F94", Offset = "0x1A43F94", Length = "0xB4")]
	[Token(Token = "0x6000CF1")]
	public InvokableCallList() { }

	[Address(RVA = "0x1A43A38", Offset = "0x1A43A38", Length = "0x64")]
	[Token(Token = "0x6000CEC")]
	public void AddListener(BaseInvokableCall call) { }

	[Address(RVA = "0x1A439D4", Offset = "0x1A439D4", Length = "0x64")]
	[Token(Token = "0x6000CEB")]
	public void AddPersistentInvokableCall(BaseInvokableCall call) { }

	[Address(RVA = "0x1A43CD8", Offset = "0x1A43CD8", Length = "0xEC")]
	[Token(Token = "0x6000CEE")]
	public void Clear() { }

	[Address(RVA = "0x1A43DC4", Offset = "0x1A43DC4", Length = "0xEC")]
	[Token(Token = "0x6000CEF")]
	public void ClearPersistent() { }

	[Address(RVA = "0x1A43EB0", Offset = "0x1A43EB0", Length = "0xE4")]
	[Token(Token = "0x6000CF0")]
	public List<BaseInvokableCall> PrepareInvoke() { }

	[Address(RVA = "0x1A43A9C", Offset = "0x1A43A9C", Length = "0x23C")]
	[Token(Token = "0x6000CED")]
	public void RemoveListener(object targetObj, MethodInfo method) { }

}

