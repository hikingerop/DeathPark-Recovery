namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000085")]
internal class ReflectionObject
{
	[CompilerGenerated]
	[Token(Token = "0x2000086")]
	private sealed class <>c__DisplayClass11_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000234")]
		public Func<Object> ctor; //Field offset: 0x10

		[Address(RVA = "0x1345968", Offset = "0x1345968", Length = "0x8")]
		[Token(Token = "0x6000361")]
		public <>c__DisplayClass11_0() { }

		[Address(RVA = "0x1345E90", Offset = "0x1345E90", Length = "0x30")]
		[Token(Token = "0x6000362")]
		internal object <Create>b__0(Object[] args) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000087")]
	private sealed class <>c__DisplayClass11_1
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		[Token(Token = "0x4000235")]
		public MethodCall<Object, Object> call; //Field offset: 0x10

		[Address(RVA = "0x1345C58", Offset = "0x1345C58", Length = "0x8")]
		[Token(Token = "0x6000363")]
		public <>c__DisplayClass11_1() { }

		[Address(RVA = "0x1345EC0", Offset = "0x1345EC0", Length = "0xCC")]
		[Token(Token = "0x6000364")]
		internal object <Create>b__1(object target) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000088")]
	private sealed class <>c__DisplayClass11_2
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		[Token(Token = "0x4000236")]
		public MethodCall<Object, Object> call; //Field offset: 0x10

		[Address(RVA = "0x1345C60", Offset = "0x1345C60", Length = "0x8")]
		[Token(Token = "0x6000365")]
		public <>c__DisplayClass11_2() { }

		[Address(RVA = "0x1345F8C", Offset = "0x1345F8C", Length = "0xC8")]
		[Token(Token = "0x6000366")]
		internal void <Create>b__2(object target, object arg) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000232")]
	private readonly ObjectConstructor<Object> <Creator>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000233")]
	private readonly IDictionary<String, ReflectionMember> <Members>k__BackingField; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x17000088")]
	public ObjectConstructor<Object> Creator
	{
		[Address(RVA = "0x1344D68", Offset = "0x1344D68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000359")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000089")]
	public IDictionary<String, ReflectionMember> Members
	{
		[Address(RVA = "0x1344D70", Offset = "0x1344D70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600035A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1344D78", Offset = "0x1344D78", Length = "0x84")]
	[Token(Token = "0x600035B")]
	private ReflectionObject(ObjectConstructor<Object> creator) { }

	[Address(RVA = "0x134506C", Offset = "0x134506C", Length = "0xC")]
	[Token(Token = "0x600035F")]
	public static ReflectionObject Create(Type t, String[] memberNames) { }

	[Address(RVA = "0x1345078", Offset = "0x1345078", Length = "0x804")]
	[Token(Token = "0x6000360")]
	public static ReflectionObject Create(Type t, MethodBase creator, String[] memberNames) { }

	[Address(RVA = "0x1344D68", Offset = "0x1344D68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000359")]
	public ObjectConstructor<Object> get_Creator() { }

	[Address(RVA = "0x1344D70", Offset = "0x1344D70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600035A")]
	public IDictionary<String, ReflectionMember> get_Members() { }

	[Address(RVA = "0x1344FB8", Offset = "0x1344FB8", Length = "0xB4")]
	[Token(Token = "0x600035E")]
	public Type GetType(string member) { }

	[Address(RVA = "0x1344DFC", Offset = "0x1344DFC", Length = "0xE0")]
	[Token(Token = "0x600035C")]
	public object GetValue(object target, string member) { }

	[Address(RVA = "0x1344EDC", Offset = "0x1344EDC", Length = "0xDC")]
	[Token(Token = "0x600035D")]
	public void SetValue(object target, string member, object value) { }

}

