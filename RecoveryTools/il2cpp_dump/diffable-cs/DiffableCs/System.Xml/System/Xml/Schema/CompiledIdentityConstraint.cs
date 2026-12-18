namespace System.Xml.Schema;

[Token(Token = "0x2000154")]
internal class CompiledIdentityConstraint
{
	[Token(Token = "0x2000155")]
	internal enum ConstraintRole
	{
		Unique = 0,
		Key = 1,
		Keyref = 2,
	}

	[Token(Token = "0x400072F")]
	public static readonly CompiledIdentityConstraint Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400072A")]
	internal XmlQualifiedName name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400072B")]
	private ConstraintRole role; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400072C")]
	private Asttree selector; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400072D")]
	private Asttree[] fields; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400072E")]
	internal XmlQualifiedName refer; //Field offset: 0x30

	[Token(Token = "0x170003D2")]
	public Asttree[] Fields
	{
		[Address(RVA = "0x168FD64", Offset = "0x168FD64", Length = "0x8")]
		[Token(Token = "0x6000EBB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D0")]
	public ConstraintRole Role
	{
		[Address(RVA = "0x168FD54", Offset = "0x168FD54", Length = "0x8")]
		[Token(Token = "0x6000EB9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D1")]
	public Asttree Selector
	{
		[Address(RVA = "0x168FD5C", Offset = "0x168FD5C", Length = "0x8")]
		[Token(Token = "0x6000EBA")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x169026C", Offset = "0x169026C", Length = "0x58")]
	[Token(Token = "0x6000EBE")]
	private static CompiledIdentityConstraint() { }

	[Address(RVA = "0x168FD6C", Offset = "0x168FD6C", Length = "0x6C")]
	[Token(Token = "0x6000EBC")]
	private CompiledIdentityConstraint() { }

	[Address(RVA = "0x168FDD8", Offset = "0x168FDD8", Length = "0x494")]
	[Token(Token = "0x6000EBD")]
	public CompiledIdentityConstraint(XmlSchemaIdentityConstraint constraint, XmlNamespaceManager nsmgr) { }

	[Address(RVA = "0x168FD64", Offset = "0x168FD64", Length = "0x8")]
	[Token(Token = "0x6000EBB")]
	public Asttree[] get_Fields() { }

	[Address(RVA = "0x168FD54", Offset = "0x168FD54", Length = "0x8")]
	[Token(Token = "0x6000EB9")]
	public ConstraintRole get_Role() { }

	[Address(RVA = "0x168FD5C", Offset = "0x168FD5C", Length = "0x8")]
	[Token(Token = "0x6000EBA")]
	public Asttree get_Selector() { }

}

