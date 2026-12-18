namespace System.Reflection;

[Token(Token = "0x20004C3")]
public abstract class Module : ICustomAttributeProvider, ISerializable, _Module
{
	[Token(Token = "0x40012D6")]
	public static readonly TypeFilter FilterTypeName; //Field offset: 0x0
	[Token(Token = "0x40012D8")]
	private const BindingFlags DefaultLookup = 28; //Field offset: 0x0
	[Token(Token = "0x40012D7")]
	public static readonly TypeFilter FilterTypeNameIgnoreCase; //Field offset: 0x8

	[Token(Token = "0x1700043F")]
	public override Assembly Assembly
	{
		[Address(RVA = "0x11E60EC", Offset = "0x11E60EC", Length = "0x28")]
		[Token(Token = "0x60021C6")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000440")]
	public override Guid ModuleVersionId
	{
		[Address(RVA = "0x11E6114", Offset = "0x11E6114", Length = "0x28")]
		[Token(Token = "0x60021C7")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000441")]
	public override string ScopeName
	{
		[Address(RVA = "0x11E613C", Offset = "0x11E613C", Length = "0x28")]
		[Token(Token = "0x60021C8")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x11E64FC", Offset = "0x11E64FC", Length = "0xC8")]
	[Token(Token = "0x60021D5")]
	private static Module() { }

	[Address(RVA = "0x11E60E4", Offset = "0x11E60E4", Length = "0x8")]
	[Token(Token = "0x60021C5")]
	protected Module() { }

	[Address(RVA = "0x11E622C", Offset = "0x11E622C", Length = "0x8")]
	[Token(Token = "0x60021CE")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x11E6384", Offset = "0x11E6384", Length = "0x140")]
	[Token(Token = "0x60021D3")]
	private static bool FilterTypeNameIgnoreCaseImpl(Type cls, object filterCriteria) { }

	[Address(RVA = "0x11E6274", Offset = "0x11E6274", Length = "0x110")]
	[Token(Token = "0x60021D2")]
	private static bool FilterTypeNameImpl(Type cls, object filterCriteria) { }

	[Address(RVA = "0x11E60EC", Offset = "0x11E60EC", Length = "0x28")]
	[Token(Token = "0x60021C6")]
	public override Assembly get_Assembly() { }

	[Address(RVA = "0x11E6114", Offset = "0x11E6114", Length = "0x28")]
	[Token(Token = "0x60021C7")]
	public override Guid get_ModuleVersionId() { }

	[Address(RVA = "0x11E613C", Offset = "0x11E613C", Length = "0x28")]
	[Token(Token = "0x60021C8")]
	public override string get_ScopeName() { }

	[Address(RVA = "0x11E61B4", Offset = "0x11E61B4", Length = "0x28")]
	[Token(Token = "0x60021CB")]
	public override Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11E61DC", Offset = "0x11E61DC", Length = "0x28")]
	[Token(Token = "0x60021CC")]
	public override Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E6234", Offset = "0x11E6234", Length = "0x8")]
	[Token(Token = "0x60021CF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11E64C4", Offset = "0x11E64C4", Length = "0x38")]
	[Token(Token = "0x60021D4")]
	internal override Guid GetModuleVersionId() { }

	[Address(RVA = "0x11E6204", Offset = "0x11E6204", Length = "0x28")]
	[Token(Token = "0x60021CD")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11E618C", Offset = "0x11E618C", Length = "0x28")]
	[Token(Token = "0x60021CA")]
	public override bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E6164", Offset = "0x11E6164", Length = "0x28")]
	[Token(Token = "0x60021C9")]
	public override bool IsResource() { }

	[Address(RVA = "0x11E623C", Offset = "0x11E623C", Length = "0x2C")]
	[Token(Token = "0x60021D0")]
	public static bool op_Equality(Module left, Module right) { }

	[Address(RVA = "0x11E6268", Offset = "0x11E6268", Length = "0xC")]
	[Token(Token = "0x60021D1")]
	public virtual string ToString() { }

}

