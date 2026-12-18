namespace Newtonsoft.Json;

[AttributeUsage(1028, AllowMultiple = False)]
[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000016")]
public abstract class JsonContainerAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000029")]
	private Type <ItemConverterType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400002A")]
	private Object[] <ItemConverterParameters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002B")]
	private NamingStrategy <NamingStrategyInstance>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002C")]
	internal Nullable<Boolean> _isReference; //Field offset: 0x28
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x400002D")]
	internal Nullable<Boolean> _itemIsReference; //Field offset: 0x2A
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400002E")]
	internal Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling; //Field offset: 0x2C
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400002F")]
	internal Nullable<TypeNameHandling> _itemTypeNameHandling; //Field offset: 0x34
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000030")]
	private Type _namingStrategyType; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000031")]
	private Object[] _namingStrategyParameters; //Field offset: 0x48

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x17000004")]
	public Object[] ItemConverterParameters
	{
		[Address(RVA = "0x131BDA4", Offset = "0x131BDA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000016")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public Type ItemConverterType
	{
		[Address(RVA = "0x131BD9C", Offset = "0x131BD9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000015")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	internal NamingStrategy NamingStrategyInstance
	{
		[Address(RVA = "0x131BDBC", Offset = "0x131BDBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000019")]
		internal get { } //Length: 8
		[Address(RVA = "0x131BDC4", Offset = "0x131BDC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001A")]
		internal set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x17000006")]
	public Object[] NamingStrategyParameters
	{
		[Address(RVA = "0x131BDB4", Offset = "0x131BDB4", Length = "0x8")]
		[Token(Token = "0x6000018")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public Type NamingStrategyType
	{
		[Address(RVA = "0x131BDAC", Offset = "0x131BDAC", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131BDA4", Offset = "0x131BDA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000016")]
	public Object[] get_ItemConverterParameters() { }

	[Address(RVA = "0x131BD9C", Offset = "0x131BD9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000015")]
	public Type get_ItemConverterType() { }

	[Address(RVA = "0x131BDBC", Offset = "0x131BDBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000019")]
	internal NamingStrategy get_NamingStrategyInstance() { }

	[Address(RVA = "0x131BDB4", Offset = "0x131BDB4", Length = "0x8")]
	[Token(Token = "0x6000018")]
	public Object[] get_NamingStrategyParameters() { }

	[Address(RVA = "0x131BDAC", Offset = "0x131BDAC", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public Type get_NamingStrategyType() { }

	[Address(RVA = "0x131BDC4", Offset = "0x131BDC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001A")]
	internal void set_NamingStrategyInstance(NamingStrategy value) { }

}

