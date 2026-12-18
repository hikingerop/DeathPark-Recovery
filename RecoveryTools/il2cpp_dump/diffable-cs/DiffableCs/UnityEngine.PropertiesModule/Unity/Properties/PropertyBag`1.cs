namespace Unity.Properties;

[Token(Token = "0x2000041")]
public abstract class PropertyBag : IPropertyBag<TContainer>, IPropertyBag, IPropertyBagRegister, IConstructor<TContainer>, IConstructor
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400005F")]
	private readonly InstantiationKind <InstantiationKind>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000032")]
	protected override InstantiationKind InstantiationKind
	{
		[Address(RVA = "0x1034864", Offset = "0x1034864", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000101")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	private override InstantiationKind Unity.Properties.IConstructor.InstantiationKind
	{
		[Address(RVA = "0x10347B4", Offset = "0x10347B4", Length = "0x10")]
		[Token(Token = "0x60000FD")]
		private get { } //Length: 16
	}

	[Address(RVA = "0x103415C", Offset = "0x103415C", Length = "0xDC")]
	[Token(Token = "0x60000F6")]
	private static PropertyBag`1() { }

	[Address(RVA = "0x1034888", Offset = "0x1034888", Length = "0xC")]
	[Token(Token = "0x6000103")]
	protected PropertyBag`1() { }

	[Address(RVA = "0x10342A4", Offset = "0x10342A4", Length = "0xD0")]
	[Token(Token = "0x60000F8")]
	public override void Accept(ITypeVisitor visitor) { }

	[Address(RVA = "0x1034864", Offset = "0x1034864", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000101")]
	protected override InstantiationKind get_InstantiationKind() { }

	[Token(Token = "0x60000FF")]
	public abstract PropertyCollection<TContainer> GetProperties() { }

	[Token(Token = "0x6000100")]
	public abstract PropertyCollection<TContainer> GetProperties(ref TContainer container) { }

	[Address(RVA = "0x103486C", Offset = "0x103486C", Length = "0x1C")]
	[Token(Token = "0x6000102")]
	protected override TContainer Instantiate() { }

	[Address(RVA = "0x10347B4", Offset = "0x10347B4", Length = "0x10")]
	[Token(Token = "0x60000FD")]
	private override InstantiationKind Unity.Properties.IConstructor.get_InstantiationKind() { }

	[Address(RVA = "0x10347C4", Offset = "0x10347C4", Length = "0xA0")]
	[Token(Token = "0x60000FE")]
	private override TContainer Unity.Properties.IConstructor<TContainer>.Instantiate() { }

	[Address(RVA = "0x1034238", Offset = "0x1034238", Length = "0x6C")]
	[Token(Token = "0x60000F7")]
	private override void Unity.Properties.Internal.IPropertyBagRegister.Register() { }

	[Address(RVA = "0x1034374", Offset = "0x1034374", Length = "0x254")]
	[Token(Token = "0x60000F9")]
	private override void Unity.Properties.IPropertyBag.Accept(IPropertyBagVisitor visitor, ref object container) { }

	[Address(RVA = "0x10345C8", Offset = "0x10345C8", Length = "0xAC")]
	[Token(Token = "0x60000FA")]
	private override void Unity.Properties.IPropertyBag<TContainer>.Accept(IPropertyBagVisitor visitor, ref TContainer container) { }

	[Address(RVA = "0x1034674", Offset = "0x1034674", Length = "0xA0")]
	[Token(Token = "0x60000FB")]
	private override PropertyCollection<TContainer> Unity.Properties.IPropertyBag<TContainer>.GetProperties() { }

	[Address(RVA = "0x1034714", Offset = "0x1034714", Length = "0xA0")]
	[Token(Token = "0x60000FC")]
	private override PropertyCollection<TContainer> Unity.Properties.IPropertyBag<TContainer>.GetProperties(ref TContainer container) { }

}

