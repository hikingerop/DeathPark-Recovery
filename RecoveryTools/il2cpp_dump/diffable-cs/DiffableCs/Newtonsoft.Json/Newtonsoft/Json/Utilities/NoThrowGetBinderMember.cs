namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000065")]
internal class NoThrowGetBinderMember : GetMemberBinder
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001F7")]
	private readonly GetMemberBinder _innerBinder; //Field offset: 0x28

	[Address(RVA = "0x133E894", Offset = "0x133E894", Length = "0x38")]
	[Token(Token = "0x60002C7")]
	public NoThrowGetBinderMember(GetMemberBinder innerBinder) { }

	[Address(RVA = "0x133E8CC", Offset = "0x133E8CC", Length = "0x150")]
	[Token(Token = "0x60002C8")]
	public virtual DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

}

