namespace UnityEngine.Events;

[Token(Token = "0x20001C8")]
internal class ArgumentCache : ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("objectArgument")]
	[SerializeField]
	[Token(Token = "0x400067F")]
	private object m_ObjectArgument; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("objectArgumentAssemblyTypeName")]
	[SerializeField]
	[Token(Token = "0x4000680")]
	private string m_ObjectArgumentAssemblyTypeName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("intArgument")]
	[SerializeField]
	[Token(Token = "0x4000681")]
	private int m_IntArgument; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[FormerlySerializedAs("floatArgument")]
	[SerializeField]
	[Token(Token = "0x4000682")]
	private float m_FloatArgument; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("stringArgument")]
	[SerializeField]
	[Token(Token = "0x4000683")]
	private string m_StringArgument; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000684")]
	private bool m_BoolArgument; //Field offset: 0x30

	[Token(Token = "0x17000238")]
	public bool boolArgument
	{
		[Address(RVA = "0x1A427D8", Offset = "0x1A427D8", Length = "0x8")]
		[Token(Token = "0x6000CBA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000236")]
	public float floatArgument
	{
		[Address(RVA = "0x1A427C8", Offset = "0x1A427C8", Length = "0x8")]
		[Token(Token = "0x6000CB8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000235")]
	public int intArgument
	{
		[Address(RVA = "0x1A427C0", Offset = "0x1A427C0", Length = "0x8")]
		[Token(Token = "0x6000CB7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000237")]
	public string stringArgument
	{
		[Address(RVA = "0x1A427D0", Offset = "0x1A427D0", Length = "0x8")]
		[Token(Token = "0x6000CB9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000233")]
	public object unityObjectArgument
	{
		[Address(RVA = "0x1A427B0", Offset = "0x1A427B0", Length = "0x8")]
		[Token(Token = "0x6000CB5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000234")]
	public string unityObjectArgumentAssemblyTypeName
	{
		[Address(RVA = "0x1A427B8", Offset = "0x1A427B8", Length = "0x8")]
		[Token(Token = "0x6000CB6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A42818", Offset = "0x1A42818", Length = "0x8")]
	[Token(Token = "0x6000CBD")]
	public ArgumentCache() { }

	[Address(RVA = "0x1A427D8", Offset = "0x1A427D8", Length = "0x8")]
	[Token(Token = "0x6000CBA")]
	public bool get_boolArgument() { }

	[Address(RVA = "0x1A427C8", Offset = "0x1A427C8", Length = "0x8")]
	[Token(Token = "0x6000CB8")]
	public float get_floatArgument() { }

	[Address(RVA = "0x1A427C0", Offset = "0x1A427C0", Length = "0x8")]
	[Token(Token = "0x6000CB7")]
	public int get_intArgument() { }

	[Address(RVA = "0x1A427D0", Offset = "0x1A427D0", Length = "0x8")]
	[Token(Token = "0x6000CB9")]
	public string get_stringArgument() { }

	[Address(RVA = "0x1A427B0", Offset = "0x1A427B0", Length = "0x8")]
	[Token(Token = "0x6000CB5")]
	public object get_unityObjectArgument() { }

	[Address(RVA = "0x1A427B8", Offset = "0x1A427B8", Length = "0x8")]
	[Token(Token = "0x6000CB6")]
	public string get_unityObjectArgumentAssemblyTypeName() { }

	[Address(RVA = "0x1A427FC", Offset = "0x1A427FC", Length = "0x1C")]
	[Token(Token = "0x6000CBC")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x1A427E0", Offset = "0x1A427E0", Length = "0x1C")]
	[Token(Token = "0x6000CBB")]
	public override void OnBeforeSerialize() { }

}

