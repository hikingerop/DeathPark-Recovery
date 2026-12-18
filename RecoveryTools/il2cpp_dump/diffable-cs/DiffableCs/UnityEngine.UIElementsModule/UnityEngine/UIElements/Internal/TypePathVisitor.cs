namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x20005FB")]
internal class TypePathVisitor : ITypeVisitor, IPropertyBagVisitor, IPropertyVisitor
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015F9")]
	private PropertyPath <Path>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40015FA")]
	private Type <resolvedType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40015FB")]
	private VisitReturnCode <ReturnCode>k__BackingField; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40015FC")]
	private Type m_LastType; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40015FD")]
	private int m_PathIndex; //Field offset: 0xB8

	[Token(Token = "0x17000AC4")]
	public PropertyPath Path
	{
		[Address(RVA = "0x1C0E62C", Offset = "0x1C0E62C", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60029A8")]
		 get { } //Length: 16
		[Address(RVA = "0x1C0E63C", Offset = "0x1C0E63C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60029A9")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000AC5")]
	private Type resolvedType
	{
		[Address(RVA = "0x1C0E648", Offset = "0x1C0E648", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029AA")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000AC6")]
	public internal VisitReturnCode ReturnCode
	{
		[Address(RVA = "0x1C0E650", Offset = "0x1C0E650", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029AB")]
		 get { } //Length: 8
		[Address(RVA = "0x1C0E658", Offset = "0x1C0E658", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029AC")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1C0E8C0", Offset = "0x1C0E8C0", Length = "0x8")]
	[Token(Token = "0x60029B3")]
	public TypePathVisitor() { }

	[Address(RVA = "0x1C0E62C", Offset = "0x1C0E62C", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x60029A8")]
	public PropertyPath get_Path() { }

	[Address(RVA = "0x1C0E650", Offset = "0x1C0E650", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029AB")]
	public VisitReturnCode get_ReturnCode() { }

	[Address(RVA = "0x1C0E708", Offset = "0x1C0E708", Length = "0x1B8")]
	[Token(Token = "0x60029B2")]
	private static Type GetElementType(Type type) { }

	[Address(RVA = "0x1C0E690", Offset = "0x1C0E690", Length = "0x78")]
	[Token(Token = "0x60029B1")]
	private bool IsLastPartReached() { }

	[Address(RVA = "0x1C0E660", Offset = "0x1C0E660", Length = "0x30")]
	[Token(Token = "0x60029AD")]
	public void Reset() { }

	[Address(RVA = "0x1C0E63C", Offset = "0x1C0E63C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60029A9")]
	public void set_Path(PropertyPath value) { }

	[Address(RVA = "0x1C0E648", Offset = "0x1C0E648", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029AA")]
	private void set_resolvedType(Type value) { }

	[Address(RVA = "0x1C0E658", Offset = "0x1C0E658", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029AC")]
	internal void set_ReturnCode(VisitReturnCode value) { }

	[Address(RVA = "0xF59158", Offset = "0xF59158", Length = "0x8E0")]
	[Token(Token = "0x60029AE")]
	private override void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	[Address(RVA = "0xF59A38", Offset = "0xF59A38", Length = "0x31C")]
	[Token(Token = "0x60029AF")]
	private override void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TValue> property, ref TContainer container) { }

	[Address(RVA = "0xF59D54", Offset = "0xF59D54", Length = "0x768")]
	[Token(Token = "0x60029B0")]
	private override void Unity.Properties.ITypeVisitor.Visit() { }

}

