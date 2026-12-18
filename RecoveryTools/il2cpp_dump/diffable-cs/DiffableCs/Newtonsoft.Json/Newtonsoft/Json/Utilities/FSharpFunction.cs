namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x200006B")]
internal class FSharpFunction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000202")]
	private readonly object _instance; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	[Token(Token = "0x4000203")]
	private readonly MethodCall<Object, Object> _invoker; //Field offset: 0x18

	[Address(RVA = "0x1340508", Offset = "0x1340508", Length = "0x2C")]
	[Token(Token = "0x60002DB")]
	public FSharpFunction(object instance, MethodCall<Object, Object> invoker) { }

	[Address(RVA = "0x1340534", Offset = "0x1340534", Length = "0x38")]
	[NullableContext(1)]
	[Token(Token = "0x60002DC")]
	public object Invoke(Object[] args) { }

}

