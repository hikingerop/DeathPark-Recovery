namespace UnityEngine.Events;

[Token(Token = "0x20001D4")]
[UsedByNativeCode]
public abstract class UnityEventBase : ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400069A")]
	private InvokableCallList m_Calls; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("m_PersistentListeners")]
	[SerializeField]
	[Token(Token = "0x400069B")]
	private PersistentCallGroup m_PersistentCalls; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400069C")]
	private bool m_CallsDirty; //Field offset: 0x20

	[Address(RVA = "0x1A44048", Offset = "0x1A44048", Length = "0x98")]
	[Token(Token = "0x6000CF2")]
	protected UnityEventBase() { }

	[Address(RVA = "0x1A44590", Offset = "0x1A44590", Length = "0x14")]
	[Token(Token = "0x6000CFB")]
	internal void AddCall(BaseInvokableCall call) { }

	[Address(RVA = "0x1A440E4", Offset = "0x1A440E4", Length = "0x28")]
	[Token(Token = "0x6000CF9")]
	private void DirtyPersistentCalls() { }

	[Address(RVA = "0x1A430C4", Offset = "0x1A430C4", Length = "0x1C4")]
	[Token(Token = "0x6000CF7")]
	internal MethodInfo FindMethod(PersistentCall call) { }

	[Address(RVA = "0x1A44110", Offset = "0x1A44110", Length = "0x29C")]
	[Token(Token = "0x6000CF8")]
	internal MethodInfo FindMethod(string name, Type listenerType, PersistentListenerMode mode, Type argumentType) { }

	[Token(Token = "0x6000CF5")]
	protected abstract MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	[Token(Token = "0x6000CF6")]
	internal abstract BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	[Address(RVA = "0x1A443AC", Offset = "0x1A443AC", Length = "0x1B0")]
	[Token(Token = "0x6000D00")]
	public static MethodInfo GetValidMethodInfo(Type objectType, string functionName, Type[] argumentTypes) { }

	[Address(RVA = "0x1A445CC", Offset = "0x1A445CC", Length = "0x20")]
	[Token(Token = "0x6000CFE")]
	internal List<BaseInvokableCall> PrepareInvoke() { }

	[Address(RVA = "0x1A4455C", Offset = "0x1A4455C", Length = "0x34")]
	[Token(Token = "0x6000CFA")]
	private void RebuildPersistentCallsIfNeeded() { }

	[Address(RVA = "0x1A445B8", Offset = "0x1A445B8", Length = "0x14")]
	[Token(Token = "0x6000CFD")]
	public void RemoveAllListeners() { }

	[Address(RVA = "0x1A445A4", Offset = "0x1A445A4", Length = "0x14")]
	[Token(Token = "0x6000CFC")]
	protected void RemoveListener(object targetObj, MethodInfo method) { }

	[Address(RVA = "0x1A445EC", Offset = "0x1A445EC", Length = "0x84")]
	[Token(Token = "0x6000CFF")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A4410C", Offset = "0x1A4410C", Length = "0x4")]
	[Token(Token = "0x6000CF4")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x1A440E0", Offset = "0x1A440E0", Length = "0x4")]
	[Token(Token = "0x6000CF3")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

