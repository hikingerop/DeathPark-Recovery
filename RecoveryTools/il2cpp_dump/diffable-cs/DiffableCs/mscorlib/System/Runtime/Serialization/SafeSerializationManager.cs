namespace System.Runtime.Serialization;

[Token(Token = "0x20003CA")]
internal sealed class SafeSerializationManager : IObjectReference, ISerializable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ECC")]
	private IList<Object> m_serializedStates; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ECD")]
	private SerializationInfo m_savedSerializationInfo; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ECE")]
	private object m_realObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000ECF")]
	private RuntimeType m_realType; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000ED0")]
	private EventHandler<SafeSerializationEventArgs> SerializeObjectState; //Field offset: 0x30

	[Token(Token = "0x170003C6")]
	internal bool IsActive
	{
		[Address(RVA = "0x11C0044", Offset = "0x11C0044", Length = "0x10")]
		[Token(Token = "0x6001D98")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x11BFB44", Offset = "0x11BFB44", Length = "0x8")]
	[Token(Token = "0x6001D96")]
	internal SafeSerializationManager() { }

	[Address(RVA = "0x11BFB4C", Offset = "0x11BFB4C", Length = "0x1D8")]
	[Token(Token = "0x6001D97")]
	private SafeSerializationManager(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11C0238", Offset = "0x11C0238", Length = "0x354")]
	[Token(Token = "0x6001D9A")]
	internal void CompleteDeserialization(object deserializedObject) { }

	[Address(RVA = "0x11C0054", Offset = "0x11C0054", Length = "0x168")]
	[Token(Token = "0x6001D99")]
	internal void CompleteSerialization(object serializedObject, SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11C0044", Offset = "0x11C0044", Length = "0x10")]
	[Token(Token = "0x6001D98")]
	internal bool get_IsActive() { }

	[Address(RVA = "0x11C08C4", Offset = "0x11C08C4", Length = "0x9C")]
	[OnDeserialized]
	[Token(Token = "0x6001D9D")]
	private void OnDeserialized(StreamingContext context) { }

	[Address(RVA = "0x11C0630", Offset = "0x11C0630", Length = "0x294")]
	[Token(Token = "0x6001D9C")]
	private override object System.Runtime.Serialization.IObjectReference.GetRealObject(StreamingContext context) { }

	[Address(RVA = "0x11C058C", Offset = "0x11C058C", Length = "0xA4")]
	[Token(Token = "0x6001D9B")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

