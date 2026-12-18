namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000066")]
internal class NoThrowSetBinderMember : SetMemberBinder
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001F8")]
	private readonly SetMemberBinder _innerBinder; //Field offset: 0x28

	[Address(RVA = "0x133EA24", Offset = "0x133EA24", Length = "0x38")]
	[Token(Token = "0x60002C9")]
	public NoThrowSetBinderMember(SetMemberBinder innerBinder) { }

	[Address(RVA = "0x133EA5C", Offset = "0x133EA5C", Length = "0x148")]
	[Token(Token = "0x60002CA")]
	public virtual DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion) { }

}

