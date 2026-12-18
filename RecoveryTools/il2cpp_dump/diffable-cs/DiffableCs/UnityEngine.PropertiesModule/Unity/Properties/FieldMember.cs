namespace Unity.Properties;

[IsReadOnly]
[Token(Token = "0x200001E")]
internal struct FieldMember : IMemberInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000037")]
	internal readonly FieldInfo m_FieldInfo; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000038")]
	private readonly string <Name>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000019")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1AB0544", Offset = "0x1AB0544", Length = "0x18")]
		[Token(Token = "0x6000072")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000018")]
	public override string Name
	{
		[Address(RVA = "0x1AB053C", Offset = "0x1AB053C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000071")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public override Type ValueType
	{
		[Address(RVA = "0x1AB055C", Offset = "0x1AB055C", Length = "0x20")]
		[Token(Token = "0x6000073")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1AB0428", Offset = "0x1AB0428", Length = "0x20")]
	[Token(Token = "0x6000070")]
	public FieldMember(FieldInfo fieldInfo) { }

	[Address(RVA = "0x1AB0544", Offset = "0x1AB0544", Length = "0x18")]
	[Token(Token = "0x6000072")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1AB053C", Offset = "0x1AB053C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000071")]
	public override string get_Name() { }

	[Address(RVA = "0x1AB055C", Offset = "0x1AB055C", Length = "0x20")]
	[Token(Token = "0x6000073")]
	public override Type get_ValueType() { }

	[Address(RVA = "0x1AB05B4", Offset = "0x1AB05B4", Length = "0xC")]
	[Token(Token = "0x6000076")]
	public override IEnumerable<Attribute> GetCustomAttributes() { }

	[Address(RVA = "0x1AB057C", Offset = "0x1AB057C", Length = "0x20")]
	[Token(Token = "0x6000074")]
	public override object GetValue(object obj) { }

	[Address(RVA = "0x1AB059C", Offset = "0x1AB059C", Length = "0x18")]
	[Token(Token = "0x6000075")]
	public override void SetValue(object obj, object value) { }

}

