namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000083")]
internal abstract class ReflectionDelegateFactory
{

	[Address(RVA = "0x1344400", Offset = "0x1344400", Length = "0x8")]
	[Token(Token = "0x6000351")]
	protected ReflectionDelegateFactory() { }

	[Token(Token = "0x600034C")]
	public abstract Func<T> CreateDefaultConstructor(Type type) { }

	[Address(RVA = "0xF4D16C", Offset = "0xF4D16C", Length = "0x1D8")]
	[Token(Token = "0x6000348")]
	public Func<T, Object> CreateGet(MemberInfo memberInfo) { }

	[Token(Token = "0x600034D")]
	public abstract Func<T, Object> CreateGet(PropertyInfo propertyInfo) { }

	[Token(Token = "0x600034E")]
	public abstract Func<T, Object> CreateGet(FieldInfo fieldInfo) { }

	[Token(Token = "0x600034A")]
	public abstract MethodCall<T, Object> CreateMethodCall(MethodBase method) { }

	[Token(Token = "0x600034B")]
	public abstract ObjectConstructor<Object> CreateParameterizedConstructor(MethodBase method) { }

	[Address(RVA = "0xF4D344", Offset = "0xF4D344", Length = "0x154")]
	[Token(Token = "0x6000349")]
	public Action<T, Object> CreateSet(MemberInfo memberInfo) { }

	[Token(Token = "0x600034F")]
	public abstract Action<T, Object> CreateSet(FieldInfo fieldInfo) { }

	[Token(Token = "0x6000350")]
	public abstract Action<T, Object> CreateSet(PropertyInfo propertyInfo) { }

}

