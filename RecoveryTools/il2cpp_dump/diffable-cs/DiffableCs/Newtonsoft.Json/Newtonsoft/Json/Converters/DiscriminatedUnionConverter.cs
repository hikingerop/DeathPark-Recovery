namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000FB")]
public class DiscriminatedUnionConverter : JsonConverter
{
	[CompilerGenerated]
	[Token(Token = "0x20000FE")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000391")]
		public int tag; //Field offset: 0x10

		[Address(RVA = "0x138BE6C", Offset = "0x138BE6C", Length = "0x8")]
		[Token(Token = "0x6000803")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0x138C8AC", Offset = "0x138C8AC", Length = "0x20")]
		[NullableContext(0)]
		[Token(Token = "0x6000804")]
		internal bool <WriteJson>b__0(UnionCase c) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000FF")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000392")]
		public string caseName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x4000393")]
		public Func<UnionCase, Boolean> <>9__0; //Field offset: 0x18

		[Address(RVA = "0x138C498", Offset = "0x138C498", Length = "0x8")]
		[Token(Token = "0x6000805")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0x138C8CC", Offset = "0x138C8CC", Length = "0x20")]
		[NullableContext(0)]
		[Token(Token = "0x6000806")]
		internal bool <ReadJson>b__0(UnionCase c) { }

	}

	[Nullable(0)]
	[Token(Token = "0x20000FC")]
	public class Union
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400038A")]
		public readonly FSharpFunction TagReader; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400038B")]
		public readonly List<UnionCase> Cases; //Field offset: 0x18

		[Address(RVA = "0x138B930", Offset = "0x138B930", Length = "0x2C")]
		[Token(Token = "0x6000801")]
		public Union(FSharpFunction tagReader, List<UnionCase> cases) { }

	}

	[Nullable(0)]
	[Token(Token = "0x20000FD")]
	public class UnionCase
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400038C")]
		public readonly int Tag; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400038D")]
		public readonly string Name; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400038E")]
		public readonly PropertyInfo[] Fields; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400038F")]
		public readonly FSharpFunction FieldReader; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000390")]
		public readonly FSharpFunction Constructor; //Field offset: 0x30

		[Address(RVA = "0x138B95C", Offset = "0x138B95C", Length = "0x50")]
		[Token(Token = "0x6000802")]
		public UnionCase(int tag, string name, PropertyInfo[] fields, FSharpFunction fieldReader, FSharpFunction constructor) { }

	}

	[Token(Token = "0x4000386")]
	private const string CasePropertyName = "Case"; //Field offset: 0x0
	[Token(Token = "0x4000387")]
	private const string FieldsPropertyName = "Fields"; //Field offset: 0x0
	[Token(Token = "0x4000388")]
	private static readonly ThreadSafeStore<Type, Union> UnionCache; //Field offset: 0x0
	[Token(Token = "0x4000389")]
	private static readonly ThreadSafeStore<Type, Type> UnionTypeLookupCache; //Field offset: 0x8

	[Address(RVA = "0x138C730", Offset = "0x138C730", Length = "0x17C")]
	[Token(Token = "0x6000800")]
	private static DiscriminatedUnionConverter() { }

	[Address(RVA = "0x138C728", Offset = "0x138C728", Length = "0x8")]
	[Token(Token = "0x60007FF")]
	public DiscriminatedUnionConverter() { }

	[Address(RVA = "0x138C4A0", Offset = "0x138C4A0", Length = "0x288")]
	[Token(Token = "0x60007FE")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x138B1D4", Offset = "0x138B1D4", Length = "0x75C")]
	[Token(Token = "0x60007FB")]
	private static Union CreateUnion(Type t) { }

	[Address(RVA = "0x138AFC4", Offset = "0x138AFC4", Length = "0x210")]
	[Token(Token = "0x60007FA")]
	private static Type CreateUnionTypeLookup(Type t) { }

	[Address(RVA = "0x138BE74", Offset = "0x138BE74", Length = "0x624")]
	[Token(Token = "0x60007FD")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138B9AC", Offset = "0x138B9AC", Length = "0x4C0")]
	[Token(Token = "0x60007FC")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

