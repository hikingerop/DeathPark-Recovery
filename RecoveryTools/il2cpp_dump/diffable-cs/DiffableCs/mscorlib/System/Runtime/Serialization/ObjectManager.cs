namespace System.Runtime.Serialization;

[ComVisible(True)]
[Token(Token = "0x20003C0")]
public class ObjectManager
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EA4")]
	private DeserializationEventHandler m_onDeserializationHandler; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EA5")]
	private SerializationEventHandler m_onDeserializedHandler; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000EA6")]
	internal ObjectHolder[] m_objects; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000EA7")]
	internal object m_topObject; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000EA8")]
	internal ObjectHolderList m_specialFixupObjects; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000EA9")]
	internal long m_fixupCount; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000EAA")]
	internal ISurrogateSelector m_selector; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000EAB")]
	internal StreamingContext m_context; //Field offset: 0x48

	[Token(Token = "0x170003A9")]
	internal ObjectHolderList SpecialFixupObjects
	{
		[Address(RVA = "0x11BBBB4", Offset = "0x11BBBB4", Length = "0x64")]
		[Token(Token = "0x6001D37")]
		internal get { } //Length: 100
	}

	[Token(Token = "0x170003A8")]
	internal object TopObject
	{
		[Address(RVA = "0x11BBBAC", Offset = "0x11BBBAC", Length = "0x8")]
		[Token(Token = "0x6001D36")]
		internal get { } //Length: 8
		[Address(RVA = "0x11BBBA4", Offset = "0x11BBBA4", Length = "0x8")]
		[Token(Token = "0x6001D35")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x11BBB1C", Offset = "0x11BBB1C", Length = "0x80")]
	[Token(Token = "0x6001D33")]
	internal ObjectManager(ISurrogateSelector selector, StreamingContext context, bool checkSecurity, bool isCrossAppDomain) { }

	[Address(RVA = "0x11BBD50", Offset = "0x11BBD50", Length = "0xFC")]
	[Token(Token = "0x6001D3A")]
	private void AddObjectHolder(ObjectHolder holder) { }

	[Address(RVA = "0x11BF1DC", Offset = "0x11BF1DC", Length = "0x80")]
	[Token(Token = "0x6001D4C")]
	internal override void AddOnDeserialization(DeserializationEventHandler handler) { }

	[Address(RVA = "0x11BF25C", Offset = "0x11BF25C", Length = "0x90")]
	[Token(Token = "0x6001D4D")]
	internal override void AddOnDeserialized(object obj) { }

	[Address(RVA = "0x11BBB9C", Offset = "0x11BBB9C", Length = "0x8")]
	[Token(Token = "0x6001D34")]
	private bool CanCallGetType(object obj) { }

	[Address(RVA = "0x11BC598", Offset = "0x11BC598", Length = "0x27C")]
	[Token(Token = "0x6001D44")]
	internal void CompleteISerializableObject(object obj, SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11BD100", Offset = "0x11BD100", Length = "0x5E4")]
	[Token(Token = "0x6001D3F")]
	internal void CompleteObject(ObjectHolder holder, bool bObjectFullyComplete) { }

	[Address(RVA = "0x11BE5CC", Offset = "0x11BE5CC", Length = "0x2F4")]
	[Token(Token = "0x6001D46")]
	public override void DoFixups() { }

	[Address(RVA = "0x11BCD9C", Offset = "0x11BCD9C", Length = "0xD8")]
	[Token(Token = "0x6001D40")]
	private void DoNewlyRegisteredObjectFixups(ObjectHolder holder) { }

	[Address(RVA = "0x11BC878", Offset = "0x11BC878", Length = "0x524")]
	[Token(Token = "0x6001D3E")]
	private bool DoValueTypeFixup(FieldInfo memberToFix, ObjectHolder holder, object value) { }

	[Address(RVA = "0x11BBC20", Offset = "0x11BBC20", Length = "0x60")]
	[Token(Token = "0x6001D38")]
	internal ObjectHolder FindObjectHolder(long objectID) { }

	[Address(RVA = "0x11BBC80", Offset = "0x11BBC80", Length = "0x9C")]
	[Token(Token = "0x6001D39")]
	internal ObjectHolder FindOrCreateObjectHolder(long objectID) { }

	[Address(RVA = "0x11BC10C", Offset = "0x11BC10C", Length = "0x230")]
	[Token(Token = "0x6001D3C")]
	private void FixupSpecialObject(ObjectHolder holder) { }

	[Address(RVA = "0x11BBBB4", Offset = "0x11BBBB4", Length = "0x64")]
	[Token(Token = "0x6001D37")]
	internal ObjectHolderList get_SpecialFixupObjects() { }

	[Address(RVA = "0x11BBBAC", Offset = "0x11BBBAC", Length = "0x8")]
	[Token(Token = "0x6001D36")]
	internal object get_TopObject() { }

	[Address(RVA = "0x11BBE4C", Offset = "0x11BBE4C", Length = "0x274")]
	[Token(Token = "0x6001D3B")]
	private bool GetCompletionInfo(FixupHolder fixup, out ObjectHolder holder, out object member, bool bThrowIfMissing) { }

	[Address(RVA = "0x11BE49C", Offset = "0x11BE49C", Length = "0x130")]
	[Token(Token = "0x6001D45")]
	internal static RuntimeConstructorInfo GetConstructor(RuntimeType t) { }

	[Address(RVA = "0x11BD8FC", Offset = "0x11BD8FC", Length = "0xB0")]
	[Token(Token = "0x6001D41")]
	public override object GetObject(long objectID) { }

	[Address(RVA = "0x11BF190", Offset = "0x11BF190", Length = "0x4C")]
	[Token(Token = "0x6001D4B")]
	public override void RaiseDeserializationEvent() { }

	[Address(RVA = "0x11BF2EC", Offset = "0x11BF2EC", Length = "0x84")]
	[Token(Token = "0x6001D4E")]
	internal override void RaiseOnDeserializedEvent(object obj) { }

	[Address(RVA = "0x11BF370", Offset = "0x11BF370", Length = "0x84")]
	[Token(Token = "0x6001D4F")]
	public void RaiseOnDeserializingEvent(object obj) { }

	[Address(RVA = "0x11BF03C", Offset = "0x11BF03C", Length = "0x154")]
	[Token(Token = "0x6001D4A")]
	public override void RecordArrayElementFixup(long arrayToBeFixed, Int32[] indices, long objectRequired) { }

	[Address(RVA = "0x11BEEE8", Offset = "0x11BEEE8", Length = "0x154")]
	[Token(Token = "0x6001D49")]
	public override void RecordDelayedFixup(long objectToBeFixed, string memberName, long objectRequired) { }

	[Address(RVA = "0x11BEC28", Offset = "0x11BEC28", Length = "0x284")]
	[Token(Token = "0x6001D48")]
	public override void RecordFixup(long objectToBeFixed, MemberInfo member, long objectRequired) { }

	[Address(RVA = "0x11BEA20", Offset = "0x11BEA20", Length = "0xD8")]
	[Token(Token = "0x6001D47")]
	private void RegisterFixup(FixupHolder fixup, long objectToBeFixed, long objectRequired) { }

	[Address(RVA = "0x11BDB80", Offset = "0x11BDB80", Length = "0x5A8")]
	[Token(Token = "0x6001D43")]
	public void RegisterObject(object obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member, Int32[] arrayIndex) { }

	[Address(RVA = "0x11BD9AC", Offset = "0x11BD9AC", Length = "0xF8")]
	[Token(Token = "0x6001D42")]
	internal void RegisterString(string obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member) { }

	[Address(RVA = "0x11BCE74", Offset = "0x11BCE74", Length = "0x27C")]
	[Token(Token = "0x6001D3D")]
	private bool ResolveObjectReference(ObjectHolder holder) { }

	[Address(RVA = "0x11BBBA4", Offset = "0x11BBBA4", Length = "0x8")]
	[Token(Token = "0x6001D35")]
	internal void set_TopObject(object value) { }

}

