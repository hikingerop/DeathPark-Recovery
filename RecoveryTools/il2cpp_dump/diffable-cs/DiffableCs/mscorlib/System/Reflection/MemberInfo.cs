namespace System.Reflection;

[Token(Token = "0x20004BC")]
public abstract class MemberInfo : ICustomAttributeProvider
{

	[Token(Token = "0x1700042C")]
	public override IEnumerable<CustomAttributeData> CustomAttributes
	{
		[Address(RVA = "0x11E5384", Offset = "0x11E5384", Length = "0x10")]
		[Token(Token = "0x600218E")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000429")]
	public abstract Type DeclaringType
	{
		[Token(Token = "0x6002188")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000427")]
	public abstract MemberTypes MemberType
	{
		[Token(Token = "0x6002186")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700042D")]
	public override int MetadataToken
	{
		[Address(RVA = "0x11E53BC", Offset = "0x11E53BC", Length = "0x38")]
		[Token(Token = "0x6002190")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700042B")]
	public override Module Module
	{
		[Address(RVA = "0x11E52D8", Offset = "0x11E52D8", Length = "0xAC")]
		[Token(Token = "0x600218A")]
		 get { } //Length: 172
	}

	[Token(Token = "0x17000428")]
	public abstract string Name
	{
		[Token(Token = "0x6002187")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700042A")]
	public abstract Type ReflectedType
	{
		[Token(Token = "0x6002189")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x11E3B60", Offset = "0x11E3B60", Length = "0x8")]
	[Token(Token = "0x6002185")]
	protected MemberInfo() { }

	[Address(RVA = "0x11E3DF0", Offset = "0x11E3DF0", Length = "0x8")]
	[Token(Token = "0x6002191")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11E5384", Offset = "0x11E5384", Length = "0x10")]
	[Token(Token = "0x600218E")]
	public override IEnumerable<CustomAttributeData> get_CustomAttributes() { }

	[Token(Token = "0x6002188")]
	public abstract Type get_DeclaringType() { }

	[Token(Token = "0x6002186")]
	public abstract MemberTypes get_MemberType() { }

	[Address(RVA = "0x11E53BC", Offset = "0x11E53BC", Length = "0x38")]
	[Token(Token = "0x6002190")]
	public override int get_MetadataToken() { }

	[Address(RVA = "0x11E52D8", Offset = "0x11E52D8", Length = "0xAC")]
	[Token(Token = "0x600218A")]
	public override Module get_Module() { }

	[Token(Token = "0x6002187")]
	public abstract string get_Name() { }

	[Token(Token = "0x6002189")]
	public abstract Type get_ReflectedType() { }

	[Token(Token = "0x600218C")]
	public abstract Object[] GetCustomAttributes(bool inherit) { }

	[Token(Token = "0x600218D")]
	public abstract Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E5394", Offset = "0x11E5394", Length = "0x28")]
	[Token(Token = "0x600218F")]
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x11E3E00", Offset = "0x11E3E00", Length = "0x8")]
	[Token(Token = "0x6002192")]
	public virtual int GetHashCode() { }

	[Token(Token = "0x600218B")]
	public abstract bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11D6554", Offset = "0x11D6554", Length = "0x320")]
	[Token(Token = "0x6002193")]
	public static bool op_Equality(MemberInfo left, MemberInfo right) { }

	[Address(RVA = "0x11D6874", Offset = "0x11D6874", Length = "0x18")]
	[Token(Token = "0x6002194")]
	public static bool op_Inequality(MemberInfo left, MemberInfo right) { }

}

