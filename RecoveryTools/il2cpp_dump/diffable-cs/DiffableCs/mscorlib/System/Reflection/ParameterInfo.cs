namespace System.Reflection;

[Token(Token = "0x20004C5")]
public class ParameterInfo : ICustomAttributeProvider, IObjectReference, _ParameterInfo
{
	[Token(Token = "0x40012EB")]
	private const int MetadataToken_ParamDef = 134217728; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012E5")]
	protected ParameterAttributes AttrsImpl; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40012E6")]
	protected Type ClassImpl; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40012E7")]
	protected object DefaultValueImpl; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40012E8")]
	protected MemberInfo MemberImpl; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40012E9")]
	protected string NameImpl; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40012EA")]
	protected int PositionImpl; //Field offset: 0x38

	[Token(Token = "0x17000442")]
	public override ParameterAttributes Attributes
	{
		[Address(RVA = "0x11E66D0", Offset = "0x11E66D0", Length = "0x8")]
		[Token(Token = "0x60021D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700044A")]
	public override object DefaultValue
	{
		[Address(RVA = "0x11E674C", Offset = "0x11E674C", Length = "0x28")]
		[Token(Token = "0x60021DF")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000447")]
	public bool IsIn
	{
		[Address(RVA = "0x11E66F8", Offset = "0x11E66F8", Length = "0x1C")]
		[Token(Token = "0x60021DC")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000448")]
	public bool IsOptional
	{
		[Address(RVA = "0x11E6714", Offset = "0x11E6714", Length = "0x1C")]
		[Token(Token = "0x60021DD")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000449")]
	public bool IsOut
	{
		[Address(RVA = "0x11E6730", Offset = "0x11E6730", Length = "0x1C")]
		[Token(Token = "0x60021DE")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000443")]
	public override MemberInfo Member
	{
		[Address(RVA = "0x11E66D8", Offset = "0x11E66D8", Length = "0x8")]
		[Token(Token = "0x60021D8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000444")]
	public override string Name
	{
		[Address(RVA = "0x11E66E0", Offset = "0x11E66E0", Length = "0x8")]
		[Token(Token = "0x60021D9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000445")]
	public override Type ParameterType
	{
		[Address(RVA = "0x11E66E8", Offset = "0x11E66E8", Length = "0x8")]
		[Token(Token = "0x60021DA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000446")]
	public override int Position
	{
		[Address(RVA = "0x11E66F0", Offset = "0x11E66F0", Length = "0x8")]
		[Token(Token = "0x60021DB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11E66C8", Offset = "0x11E66C8", Length = "0x8")]
	[Token(Token = "0x60021D6")]
	protected ParameterInfo() { }

	[Address(RVA = "0x11E66D0", Offset = "0x11E66D0", Length = "0x8")]
	[Token(Token = "0x60021D7")]
	public override ParameterAttributes get_Attributes() { }

	[Address(RVA = "0x11E674C", Offset = "0x11E674C", Length = "0x28")]
	[Token(Token = "0x60021DF")]
	public override object get_DefaultValue() { }

	[Address(RVA = "0x11E66F8", Offset = "0x11E66F8", Length = "0x1C")]
	[Token(Token = "0x60021DC")]
	public bool get_IsIn() { }

	[Address(RVA = "0x11E6714", Offset = "0x11E6714", Length = "0x1C")]
	[Token(Token = "0x60021DD")]
	public bool get_IsOptional() { }

	[Address(RVA = "0x11E6730", Offset = "0x11E6730", Length = "0x1C")]
	[Token(Token = "0x60021DE")]
	public bool get_IsOut() { }

	[Address(RVA = "0x11E66D8", Offset = "0x11E66D8", Length = "0x8")]
	[Token(Token = "0x60021D8")]
	public override MemberInfo get_Member() { }

	[Address(RVA = "0x11E66E0", Offset = "0x11E66E0", Length = "0x8")]
	[Token(Token = "0x60021D9")]
	public override string get_Name() { }

	[Address(RVA = "0x11E66E8", Offset = "0x11E66E8", Length = "0x8")]
	[Token(Token = "0x60021DA")]
	public override Type get_ParameterType() { }

	[Address(RVA = "0x11E66F0", Offset = "0x11E66F0", Length = "0x8")]
	[Token(Token = "0x60021DB")]
	public override int get_Position() { }

	[Address(RVA = "0x11E67FC", Offset = "0x11E67FC", Length = "0x94")]
	[Token(Token = "0x60021E1")]
	public override Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11E6890", Offset = "0x11E6890", Length = "0x10C")]
	[Token(Token = "0x60021E2")]
	public override Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E699C", Offset = "0x11E699C", Length = "0x260")]
	[Token(Token = "0x60021E3")]
	public override object GetRealObject(StreamingContext context) { }

	[Address(RVA = "0x11E6774", Offset = "0x11E6774", Length = "0x88")]
	[Token(Token = "0x60021E0")]
	public override bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E6BFC", Offset = "0x11E6BFC", Length = "0x84")]
	[Token(Token = "0x60021E4")]
	public virtual string ToString() { }

}

