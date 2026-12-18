namespace UnityEngine.Events;

[Token(Token = "0x20001D2")]
internal class PersistentCallGroup
{
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("m_Listeners")]
	[SerializeField]
	[Token(Token = "0x4000695")]
	private List<PersistentCall> m_Calls; //Field offset: 0x10

	[Address(RVA = "0x1A43750", Offset = "0x1A43750", Length = "0x80")]
	[Token(Token = "0x6000CE9")]
	public PersistentCallGroup() { }

	[Address(RVA = "0x1A437D0", Offset = "0x1A437D0", Length = "0x204")]
	[Token(Token = "0x6000CEA")]
	public void Initialize(InvokableCallList invokableList, UnityEventBase unityEventBase) { }

}

