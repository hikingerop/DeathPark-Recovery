namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000052")]
internal class DynamicProxy
{

	[Address(RVA = "0xFD31E0", Offset = "0xFD31E0", Length = "0x8")]
	[Token(Token = "0x6000287")]
	public DynamicProxy`1() { }

	[Address(RVA = "0xFD30CC", Offset = "0xFD30CC", Length = "0x94")]
	[Token(Token = "0x600027A")]
	public override IEnumerable<String> GetDynamicMemberNames(T instance) { }

	[Address(RVA = "0xFD3160", Offset = "0xFD3160", Length = "0xC")]
	[Token(Token = "0x600027B")]
	public override bool TryBinaryOperation(T instance, BinaryOperationBinder binder, object arg, out object result) { }

	[Address(RVA = "0xFD316C", Offset = "0xFD316C", Length = "0xC")]
	[Token(Token = "0x600027C")]
	public override bool TryConvert(T instance, ConvertBinder binder, out object result) { }

	[Address(RVA = "0xFD3178", Offset = "0xFD3178", Length = "0xC")]
	[Token(Token = "0x600027D")]
	public override bool TryCreateInstance(T instance, CreateInstanceBinder binder, Object[] args, out object result) { }

	[Address(RVA = "0xFD3184", Offset = "0xFD3184", Length = "0x8")]
	[Token(Token = "0x600027E")]
	public override bool TryDeleteIndex(T instance, DeleteIndexBinder binder, Object[] indexes) { }

	[Address(RVA = "0xFD318C", Offset = "0xFD318C", Length = "0x8")]
	[Token(Token = "0x600027F")]
	public override bool TryDeleteMember(T instance, DeleteMemberBinder binder) { }

	[Address(RVA = "0xFD3194", Offset = "0xFD3194", Length = "0xC")]
	[Token(Token = "0x6000280")]
	public override bool TryGetIndex(T instance, GetIndexBinder binder, Object[] indexes, out object result) { }

	[Address(RVA = "0xFD31A0", Offset = "0xFD31A0", Length = "0xC")]
	[Token(Token = "0x6000281")]
	public override bool TryGetMember(T instance, GetMemberBinder binder, out object result) { }

	[Address(RVA = "0xFD31AC", Offset = "0xFD31AC", Length = "0xC")]
	[Token(Token = "0x6000282")]
	public override bool TryInvoke(T instance, InvokeBinder binder, Object[] args, out object result) { }

	[Address(RVA = "0xFD31B8", Offset = "0xFD31B8", Length = "0xC")]
	[Token(Token = "0x6000283")]
	public override bool TryInvokeMember(T instance, InvokeMemberBinder binder, Object[] args, out object result) { }

	[Address(RVA = "0xFD31C4", Offset = "0xFD31C4", Length = "0x8")]
	[Token(Token = "0x6000284")]
	public override bool TrySetIndex(T instance, SetIndexBinder binder, Object[] indexes, object value) { }

	[Address(RVA = "0xFD31CC", Offset = "0xFD31CC", Length = "0x8")]
	[Token(Token = "0x6000285")]
	public override bool TrySetMember(T instance, SetMemberBinder binder, object value) { }

	[Address(RVA = "0xFD31D4", Offset = "0xFD31D4", Length = "0xC")]
	[Token(Token = "0x6000286")]
	public override bool TryUnaryOperation(T instance, UnaryOperationBinder binder, out object result) { }

}

