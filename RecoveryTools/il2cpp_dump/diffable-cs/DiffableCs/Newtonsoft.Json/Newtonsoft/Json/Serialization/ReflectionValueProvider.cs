namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000D7")]
public class ReflectionValueProvider : IValueProvider
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000326")]
	private readonly MemberInfo _memberInfo; //Field offset: 0x10

	[Address(RVA = "0x136FC24", Offset = "0x136FC24", Length = "0x6C")]
	[Token(Token = "0x60005E5")]
	public ReflectionValueProvider(MemberInfo memberInfo) { }

	[Address(RVA = "0x136FE2C", Offset = "0x136FE2C", Length = "0x298")]
	[Token(Token = "0x60005E7")]
	public override object GetValue(object target) { }

	[Address(RVA = "0x136FC90", Offset = "0x136FC90", Length = "0x19C")]
	[Token(Token = "0x60005E6")]
	public override void SetValue(object target, object value) { }

}

