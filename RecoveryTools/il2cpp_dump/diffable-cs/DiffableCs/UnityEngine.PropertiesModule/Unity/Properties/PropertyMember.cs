namespace Unity.Properties;

[IsReadOnly]
[Token(Token = "0x200001F")]
internal struct PropertyMember : IMemberInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000039")]
	internal readonly PropertyInfo m_PropertyInfo; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400003A")]
	private readonly string <Name>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x1700001C")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1AB05C8", Offset = "0x1AB05C8", Length = "0x30")]
		[Token(Token = "0x6000078")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700001B")]
	public override string Name
	{
		[Address(RVA = "0x1AB05C0", Offset = "0x1AB05C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000077")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public override Type ValueType
	{
		[Address(RVA = "0x1AB05F8", Offset = "0x1AB05F8", Length = "0x20")]
		[Token(Token = "0x6000079")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1AB0618", Offset = "0x1AB0618", Length = "0x20")]
	[Token(Token = "0x600007A")]
	public PropertyMember(PropertyInfo propertyInfo) { }

	[Address(RVA = "0x1AB05C8", Offset = "0x1AB05C8", Length = "0x30")]
	[Token(Token = "0x6000078")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1AB05C0", Offset = "0x1AB05C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000077")]
	public override string get_Name() { }

	[Address(RVA = "0x1AB05F8", Offset = "0x1AB05F8", Length = "0x20")]
	[Token(Token = "0x6000079")]
	public override Type get_ValueType() { }

	[Address(RVA = "0x1AB0668", Offset = "0x1AB0668", Length = "0xC")]
	[Token(Token = "0x600007D")]
	public override IEnumerable<Attribute> GetCustomAttributes() { }

	[Address(RVA = "0x1AB0638", Offset = "0x1AB0638", Length = "0x18")]
	[Token(Token = "0x600007B")]
	public override object GetValue(object obj) { }

	[Address(RVA = "0x1AB0650", Offset = "0x1AB0650", Length = "0x18")]
	[Token(Token = "0x600007C")]
	public override void SetValue(object obj, object value) { }

}

