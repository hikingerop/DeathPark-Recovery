namespace System.Reflection;

[ComVisible(True)]
[Token(Token = "0x20004E4")]
public class CustomAttributeData
{
	[Token(Token = "0x20004E5")]
	private class LazyCAttrData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40013A9")]
		internal Assembly assembly; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40013AA")]
		internal IntPtr data; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40013AB")]
		internal uint data_length; //Field offset: 0x20

		[Address(RVA = "0x11EE190", Offset = "0x11EE190", Length = "0x8")]
		[Token(Token = "0x600234D")]
		public LazyCAttrData() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013A5")]
	private ConstructorInfo ctorInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013A6")]
	private IList<CustomAttributeTypedArgument> ctorArgs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40013A7")]
	private IList<CustomAttributeNamedArgument> namedArgs; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013A8")]
	private LazyCAttrData lazyData; //Field offset: 0x28

	[Token(Token = "0x170004B5")]
	public Type AttributeType
	{
		[Address(RVA = "0x11EE6D0", Offset = "0x11EE6D0", Length = "0x1C")]
		[Token(Token = "0x6002348")]
		 get { } //Length: 28
	}

	[ComVisible(True)]
	[Token(Token = "0x170004B2")]
	public override ConstructorInfo Constructor
	{
		[Address(RVA = "0x11EE4CC", Offset = "0x11EE4CC", Length = "0x8")]
		[Token(Token = "0x6002340")]
		 get { } //Length: 8
	}

	[ComVisible(True)]
	[Token(Token = "0x170004B3")]
	public override IList<CustomAttributeTypedArgument> ConstructorArguments
	{
		[Address(RVA = "0x11EE4D4", Offset = "0x11EE4D4", Length = "0x18")]
		[Token(Token = "0x6002341")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170004B4")]
	public override IList<CustomAttributeNamedArgument> NamedArguments
	{
		[Address(RVA = "0x11EE4EC", Offset = "0x11EE4EC", Length = "0x18")]
		[Token(Token = "0x6002342")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x11EE0F0", Offset = "0x11EE0F0", Length = "0x8")]
	[Token(Token = "0x600233A")]
	protected CustomAttributeData() { }

	[Address(RVA = "0x11EE0F8", Offset = "0x11EE0F8", Length = "0x98")]
	[Token(Token = "0x600233B")]
	internal CustomAttributeData(ConstructorInfo ctorInfo, Assembly assembly, IntPtr data, uint data_length) { }

	[Address(RVA = "0x11EE198", Offset = "0x11EE198", Length = "0x124")]
	[Token(Token = "0x600233C")]
	internal CustomAttributeData(ConstructorInfo ctorInfo) { }

	[Address(RVA = "0x11EE2BC", Offset = "0x11EE2BC", Length = "0x3C")]
	[Token(Token = "0x600233D")]
	internal CustomAttributeData(ConstructorInfo ctorInfo, IList<CustomAttributeTypedArgument> ctorArgs, IList<CustomAttributeNamedArgument> namedArgs) { }

	[Address(RVA = "0x11EEC78", Offset = "0x11EEC78", Length = "0x684")]
	[Token(Token = "0x600234B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11EE6D0", Offset = "0x11EE6D0", Length = "0x1C")]
	[Token(Token = "0x6002348")]
	public Type get_AttributeType() { }

	[Address(RVA = "0x11EE4CC", Offset = "0x11EE4CC", Length = "0x8")]
	[Token(Token = "0x6002340")]
	public override ConstructorInfo get_Constructor() { }

	[Address(RVA = "0x11EE4D4", Offset = "0x11EE4D4", Length = "0x18")]
	[Token(Token = "0x6002341")]
	public override IList<CustomAttributeTypedArgument> get_ConstructorArguments() { }

	[Address(RVA = "0x11EE4EC", Offset = "0x11EE4EC", Length = "0x18")]
	[Token(Token = "0x6002342")]
	public override IList<CustomAttributeNamedArgument> get_NamedArguments() { }

	[Address(RVA = "0x11EE674", Offset = "0x11EE674", Length = "0x5C")]
	[Token(Token = "0x6002347")]
	public static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target) { }

	[Address(RVA = "0x11EE618", Offset = "0x11EE618", Length = "0x5C")]
	[Token(Token = "0x6002346")]
	public static IList<CustomAttributeData> GetCustomAttributes(Module target) { }

	[Address(RVA = "0x11EE504", Offset = "0x11EE504", Length = "0x5C")]
	[Token(Token = "0x6002343")]
	public static IList<CustomAttributeData> GetCustomAttributes(Assembly target) { }

	[Address(RVA = "0x11EE560", Offset = "0x11EE560", Length = "0x5C")]
	[Token(Token = "0x6002344")]
	public static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target) { }

	[Address(RVA = "0x11EE5BC", Offset = "0x11EE5BC", Length = "0x5C")]
	[Token(Token = "0x6002345")]
	internal static IList<CustomAttributeData> GetCustomAttributesInternal(RuntimeType target) { }

	[Address(RVA = "0x11EF2FC", Offset = "0x11EF2FC", Length = "0x30C")]
	[Token(Token = "0x600234C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11EE2FC", Offset = "0x11EE2FC", Length = "0x1D0")]
	[Token(Token = "0x600233F")]
	private void ResolveArguments() { }

	[Address(RVA = "0x11EE2F8", Offset = "0x11EE2F8", Length = "0x4")]
	[Token(Token = "0x600233E")]
	private static void ResolveArgumentsInternal(ConstructorInfo ctor, Assembly assembly, IntPtr data, uint data_length, out Object[] ctorArgs, out Object[] namedArgs) { }

	[Address(RVA = "0x11EE6EC", Offset = "0x11EE6EC", Length = "0x58C")]
	[Token(Token = "0x6002349")]
	public virtual string ToString() { }

	[Address(RVA = "0xF0CFEC", Offset = "0xF0CFEC", Length = "0x19C")]
	[Token(Token = "0x600234A")]
	private static T[] UnboxValues(Object[] values) { }

}

