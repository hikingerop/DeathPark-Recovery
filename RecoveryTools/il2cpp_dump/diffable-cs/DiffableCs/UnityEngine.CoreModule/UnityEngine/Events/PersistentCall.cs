namespace UnityEngine.Events;

[Token(Token = "0x20001D1")]
internal class PersistentCall : ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("instance")]
	[SerializeField]
	[Token(Token = "0x400068F")]
	private object m_Target; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000690")]
	private string m_TargetAssemblyTypeName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("methodName")]
	[SerializeField]
	[Token(Token = "0x4000691")]
	private string m_MethodName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("mode")]
	[SerializeField]
	[Token(Token = "0x4000692")]
	private PersistentListenerMode m_Mode; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("arguments")]
	[SerializeField]
	[Token(Token = "0x4000693")]
	private ArgumentCache m_Arguments; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[FormerlySerializedAs("enabled")]
	[FormerlySerializedAs("m_Enabled")]
	[SerializeField]
	[Token(Token = "0x4000694")]
	private UnityEventCallState m_CallState; //Field offset: 0x38

	[Token(Token = "0x1700023D")]
	public ArgumentCache arguments
	{
		[Address(RVA = "0x1A42D80", Offset = "0x1A42D80", Length = "0x8")]
		[Token(Token = "0x6000CE2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023B")]
	public string methodName
	{
		[Address(RVA = "0x1A42D70", Offset = "0x1A42D70", Length = "0x8")]
		[Token(Token = "0x6000CE0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023C")]
	public PersistentListenerMode mode
	{
		[Address(RVA = "0x1A42D78", Offset = "0x1A42D78", Length = "0x8")]
		[Token(Token = "0x6000CE1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000239")]
	public object target
	{
		[Address(RVA = "0x1A42CBC", Offset = "0x1A42CBC", Length = "0x8")]
		[Token(Token = "0x6000CDE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023A")]
	public string targetAssemblyTypeName
	{
		[Address(RVA = "0x1A42CC4", Offset = "0x1A42CC4", Length = "0xAC")]
		[Token(Token = "0x6000CDF")]
		 get { } //Length: 172
	}

	[Address(RVA = "0x1A436E4", Offset = "0x1A436E4", Length = "0x6C")]
	[Token(Token = "0x6000CE8")]
	public PersistentCall() { }

	[Address(RVA = "0x1A42D80", Offset = "0x1A42D80", Length = "0x8")]
	[Token(Token = "0x6000CE2")]
	public ArgumentCache get_arguments() { }

	[Address(RVA = "0x1A42D70", Offset = "0x1A42D70", Length = "0x8")]
	[Token(Token = "0x6000CE0")]
	public string get_methodName() { }

	[Address(RVA = "0x1A42D78", Offset = "0x1A42D78", Length = "0x8")]
	[Token(Token = "0x6000CE1")]
	public PersistentListenerMode get_mode() { }

	[Address(RVA = "0x1A42CBC", Offset = "0x1A42CBC", Length = "0x8")]
	[Token(Token = "0x6000CDE")]
	public object get_target() { }

	[Address(RVA = "0x1A42CC4", Offset = "0x1A42CC4", Length = "0xAC")]
	[Token(Token = "0x6000CDF")]
	public string get_targetAssemblyTypeName() { }

	[Address(RVA = "0x1A43288", Offset = "0x1A43288", Length = "0x424")]
	[Token(Token = "0x6000CE5")]
	private static BaseInvokableCall GetObjectCall(object target, MethodInfo method, ArgumentCache arguments) { }

	[Address(RVA = "0x1A42DC4", Offset = "0x1A42DC4", Length = "0x300")]
	[Token(Token = "0x6000CE4")]
	public BaseInvokableCall GetRuntimeCall(UnityEventBase theEvent) { }

	[Address(RVA = "0x1A42D88", Offset = "0x1A42D88", Length = "0x3C")]
	[Token(Token = "0x6000CE3")]
	public bool IsValid() { }

	[Address(RVA = "0x1A436C8", Offset = "0x1A436C8", Length = "0x1C")]
	[Token(Token = "0x6000CE7")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x1A436AC", Offset = "0x1A436AC", Length = "0x1C")]
	[Token(Token = "0x6000CE6")]
	public override void OnBeforeSerialize() { }

}

