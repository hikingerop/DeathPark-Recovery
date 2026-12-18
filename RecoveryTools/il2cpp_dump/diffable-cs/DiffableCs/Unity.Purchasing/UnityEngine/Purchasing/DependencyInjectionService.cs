namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000B6")]
internal class DependencyInjectionService : IDependencyInjectionService
{
	[CompilerGenerated]
	[Token(Token = "0x20000B7")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x4000127")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x4000128")]
		public static Func<CustomAttributeData, Boolean> <>9__13_1; //Field offset: 0x8
		[Nullable(0)]
		[Token(Token = "0x4000129")]
		public static Func<ConstructorInfo, Boolean> <>9__13_0; //Field offset: 0x10
		[Nullable(0)]
		[Token(Token = "0x400012A")]
		public static Func<ParameterInfo, Type> <>9__14_0; //Field offset: 0x18

		[Address(RVA = "0x1893C3C", Offset = "0x1893C3C", Length = "0x5C")]
		[Token(Token = "0x600025A")]
		private static <>c() { }

		[Address(RVA = "0x1893C98", Offset = "0x1893C98", Length = "0x8")]
		[Token(Token = "0x600025B")]
		public <>c() { }

		[Address(RVA = "0x1893CA0", Offset = "0x1893CA0", Length = "0x118")]
		[NullableContext(0)]
		[Token(Token = "0x600025C")]
		internal bool <FindInjectableConstructors>b__13_0(ConstructorInfo constructor) { }

		[Address(RVA = "0x1893DB8", Offset = "0x1893DB8", Length = "0x90")]
		[NullableContext(0)]
		[Token(Token = "0x600025D")]
		internal bool <FindInjectableConstructors>b__13_1(CustomAttributeData attribute) { }

		[Address(RVA = "0x1893E48", Offset = "0x1893E48", Length = "0x20")]
		[NullableContext(0)]
		[Token(Token = "0x600025E")]
		internal Type <GetParameterInstancesForConstructor>b__14_0(ParameterInfo paramInfo) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000125")]
	private readonly HashSet<Object> m_ServiceInstances; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000126")]
	private readonly HashSet<Type> m_ServiceConcreteTypes; //Field offset: 0x18

	[Address(RVA = "0x1893B78", Offset = "0x1893B78", Length = "0xC4")]
	[Token(Token = "0x6000259")]
	public DependencyInjectionService() { }

	[Address(RVA = "0x18931C0", Offset = "0x18931C0", Length = "0x58")]
	[Token(Token = "0x600024C")]
	public override void AddInstance(object instance) { }

	[Address(RVA = "0xF11700", Offset = "0xF11700", Length = "0xAC")]
	[Token(Token = "0x600024D")]
	public override void AddService() { }

	[Address(RVA = "0x1893664", Offset = "0x1893664", Length = "0x58")]
	[Token(Token = "0x6000254")]
	private object CreateServiceInstance(Type concreteType) { }

	[Address(RVA = "0x18934DC", Offset = "0x18934DC", Length = "0x188")]
	[Token(Token = "0x6000253")]
	private Type FindConcreteServiceType(Type type) { }

	[Address(RVA = "0x18936BC", Offset = "0x18936BC", Length = "0x104")]
	[Token(Token = "0x6000255")]
	private ConstructorInfo FindConstructorForType(Type concreteType) { }

	[Address(RVA = "0x1893A64", Offset = "0x1893A64", Length = "0x114")]
	[Token(Token = "0x6000257")]
	private List<ConstructorInfo> FindInjectableConstructors(ConstructorInfo[] constructors) { }

	[Address(RVA = "0x189338C", Offset = "0x189338C", Length = "0x150")]
	[Token(Token = "0x6000252")]
	private object FindServiceInstance(Type type) { }

	[Address(RVA = "0xF117AC", Offset = "0xF117AC", Length = "0x90")]
	[Token(Token = "0x6000250")]
	public override T GetInstance() { }

	[Address(RVA = "0x1893348", Offset = "0x1893348", Length = "0x44")]
	[Token(Token = "0x6000251")]
	private object GetInstance(Type type) { }

	[Address(RVA = "0x18937C0", Offset = "0x18937C0", Length = "0x1C0")]
	[Token(Token = "0x6000258")]
	private Object[] GetParameterInstancesForConstructor(ConstructorInfo constructor) { }

	[Address(RVA = "0x1893980", Offset = "0x1893980", Length = "0xE4")]
	[Token(Token = "0x6000256")]
	private ConstructorInfo HandleMultipleConstructors(ConstructorInfo[] constructors, Type concreteType) { }

	[Address(RVA = "0x1893298", Offset = "0x1893298", Length = "0xB0")]
	[Token(Token = "0x600024F")]
	private void ValidateTypeIsNotADuplicate(Type type) { }

	[Address(RVA = "0x1893218", Offset = "0x1893218", Length = "0x80")]
	[Token(Token = "0x600024E")]
	private void ValidateTypeIsNotAnInterface(Type type) { }

}

