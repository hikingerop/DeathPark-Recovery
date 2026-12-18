namespace Newtonsoft.Json;

[AttributeUsage(1036, AllowMultiple = False)]
[Token(Token = "0x2000020")]
public sealed class JsonObjectAttribute : JsonContainerAttribute
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400003E")]
	private MemberSerialization _memberSerialization; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400003F")]
	internal Nullable<MissingMemberHandling> _missingMemberHandling; //Field offset: 0x54
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000040")]
	internal Nullable<Required> _itemRequired; //Field offset: 0x5C
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000041")]
	internal Nullable<NullValueHandling> _itemNullValueHandling; //Field offset: 0x64

	[Token(Token = "0x1700000F")]
	public MemberSerialization MemberSerialization
	{
		[Address(RVA = "0x131C930", Offset = "0x131C930", Length = "0x8")]
		[Token(Token = "0x600003A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131C930", Offset = "0x131C930", Length = "0x8")]
	[Token(Token = "0x600003A")]
	public MemberSerialization get_MemberSerialization() { }

}

