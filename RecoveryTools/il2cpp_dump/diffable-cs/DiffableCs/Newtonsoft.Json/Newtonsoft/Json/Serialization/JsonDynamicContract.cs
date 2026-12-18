namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000BD")]
public class JsonDynamicContract : JsonContainerContract
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40002C5")]
	private readonly JsonPropertyCollection <Properties>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x40002C6")]
	private Func<String, String> <PropertyNameResolver>k__BackingField; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40002C7")]
	private readonly ThreadSafeStore<String, CallSite`1<Func`3<CallSite, Object, Object>>> _callSiteGetters; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 1, 1, 1, 2, 1})]
	[Token(Token = "0x40002C8")]
	private readonly ThreadSafeStore<String, CallSite`1<Func`4<CallSite, Object, Object, Object>>> _callSiteSetters; //Field offset: 0xD8

	[Token(Token = "0x170000C3")]
	public JsonPropertyCollection Properties
	{
		[Address(RVA = "0x1357E10", Offset = "0x1357E10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004BB")]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x170000C4")]
	public Func<String, String> PropertyNameResolver
	{
		[Address(RVA = "0x1357E18", Offset = "0x1357E18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004BC")]
		 get { } //Length: 8
		[Address(RVA = "0x1357E20", Offset = "0x1357E20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004BD")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1358058", Offset = "0x1358058", Length = "0x1A4")]
	[Token(Token = "0x60004C0")]
	public JsonDynamicContract(Type underlyingType) { }

	[Address(RVA = "0x1357E28", Offset = "0x1357E28", Length = "0x118")]
	[Token(Token = "0x60004BE")]
	private static CallSite<Func`3<CallSite, Object, Object>> CreateCallSiteGetter(string name) { }

	[Address(RVA = "0x1357F40", Offset = "0x1357F40", Length = "0x118")]
	[Token(Token = "0x60004BF")]
	private static CallSite<Func`4<CallSite, Object, Object, Object>> CreateCallSiteSetter(string name) { }

	[Address(RVA = "0x1357E10", Offset = "0x1357E10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004BB")]
	public JsonPropertyCollection get_Properties() { }

	[Address(RVA = "0x1357E18", Offset = "0x1357E18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004BC")]
	public Func<String, String> get_PropertyNameResolver() { }

	[Address(RVA = "0x1357E20", Offset = "0x1357E20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004BD")]
	public void set_PropertyNameResolver(Func<String, String> value) { }

	[Address(RVA = "0x1358360", Offset = "0x1358360", Length = "0x108")]
	[Token(Token = "0x60004C1")]
	internal bool TryGetMember(IDynamicMetaObjectProvider dynamicProvider, string name, out object value) { }

	[Address(RVA = "0x1358468", Offset = "0x1358468", Length = "0x104")]
	[Token(Token = "0x60004C2")]
	internal bool TrySetMember(IDynamicMetaObjectProvider dynamicProvider, string name, object value) { }

}

