namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x200040E")]
internal sealed class NameInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010C8")]
	internal string NIFullName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010C9")]
	internal long NIobjectId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010CA")]
	internal long NIassemId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010CB")]
	internal InternalPrimitiveTypeE NIprimitiveTypeEnum; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010CC")]
	internal Type NItype; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010CD")]
	internal bool NIisSealed; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x40010CE")]
	internal bool NIisArray; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x40010CF")]
	internal bool NIisArrayItem; //Field offset: 0x3A
	[FieldOffset(Offset = "0x3B")]
	[Token(Token = "0x40010D0")]
	internal bool NItransmitTypeOnObject; //Field offset: 0x3B
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40010D1")]
	internal bool NItransmitTypeOnMember; //Field offset: 0x3C
	[FieldOffset(Offset = "0x3D")]
	[Token(Token = "0x40010D2")]
	internal bool NIisParentTypeOnObject; //Field offset: 0x3D
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40010D3")]
	internal InternalArrayTypeE NIarrayEnum; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40010D4")]
	private bool NIsealedStatusChecked; //Field offset: 0x44

	[Token(Token = "0x170003E8")]
	public bool IsSealed
	{
		[Address(RVA = "0x11D68BC", Offset = "0x11D68BC", Length = "0x50")]
		[Token(Token = "0x6001F53")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170003E9")]
	public string NIname
	{
		[Address(RVA = "0x11D690C", Offset = "0x11D690C", Length = "0x38")]
		[Token(Token = "0x6001F54")]
		 get { } //Length: 56
		[Address(RVA = "0x11D6944", Offset = "0x11D6944", Length = "0x8")]
		[Token(Token = "0x6001F55")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11D6894", Offset = "0x11D6894", Length = "0x8")]
	[Token(Token = "0x6001F51")]
	internal NameInfo() { }

	[Address(RVA = "0x11D68BC", Offset = "0x11D68BC", Length = "0x50")]
	[Token(Token = "0x6001F53")]
	public bool get_IsSealed() { }

	[Address(RVA = "0x11D690C", Offset = "0x11D690C", Length = "0x38")]
	[Token(Token = "0x6001F54")]
	public string get_NIname() { }

	[Address(RVA = "0x11D689C", Offset = "0x11D689C", Length = "0x20")]
	[Token(Token = "0x6001F52")]
	internal void Init() { }

	[Address(RVA = "0x11D6944", Offset = "0x11D6944", Length = "0x8")]
	[Token(Token = "0x6001F55")]
	public void set_NIname(string value) { }

}

