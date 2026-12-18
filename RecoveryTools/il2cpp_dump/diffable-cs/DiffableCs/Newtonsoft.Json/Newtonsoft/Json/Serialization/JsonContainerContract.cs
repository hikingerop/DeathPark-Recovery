namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000B3")]
public class JsonContainerContract : JsonContract
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000291")]
	private JsonContract _itemContract; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000292")]
	private JsonContract _finalItemContract; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000293")]
	private JsonConverter <ItemConverter>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000294")]
	private Nullable<Boolean> <ItemIsReference>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000295")]
	private Nullable<ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000296")]
	private Nullable<TypeNameHandling> <ItemTypeNameHandling>k__BackingField; //Field offset: 0xB4

	[Token(Token = "0x170000A9")]
	internal JsonContract FinalItemContract
	{
		[Address(RVA = "0x135589C", Offset = "0x135589C", Length = "0x8")]
		[Token(Token = "0x600047B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000A8")]
	internal JsonContract ItemContract
	{
		[Address(RVA = "0x1355858", Offset = "0x1355858", Length = "0x8")]
		[Token(Token = "0x6000479")]
		internal get { } //Length: 8
		[Address(RVA = "0x1355860", Offset = "0x1355860", Length = "0x3C")]
		[Token(Token = "0x600047A")]
		internal set { } //Length: 60
	}

	[Token(Token = "0x170000AA")]
	public JsonConverter ItemConverter
	{
		[Address(RVA = "0x13558A4", Offset = "0x13558A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600047C")]
		 get { } //Length: 8
		[Address(RVA = "0x13558AC", Offset = "0x13558AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600047D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000AB")]
	public Nullable<Boolean> ItemIsReference
	{
		[Address(RVA = "0x13558B4", Offset = "0x13558B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600047E")]
		 get { } //Length: 8
		[Address(RVA = "0x13558BC", Offset = "0x13558BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600047F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000AC")]
	public Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling
	{
		[Address(RVA = "0x13558C4", Offset = "0x13558C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000480")]
		 get { } //Length: 8
		[Address(RVA = "0x13558CC", Offset = "0x13558CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000481")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000AD")]
	public Nullable<TypeNameHandling> ItemTypeNameHandling
	{
		[Address(RVA = "0x13558D4", Offset = "0x13558D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000482")]
		 get { } //Length: 8
		[Address(RVA = "0x13558DC", Offset = "0x13558DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000483")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1354FB4", Offset = "0x1354FB4", Length = "0x100")]
	[NullableContext(1)]
	[Token(Token = "0x6000484")]
	internal JsonContainerContract(Type underlyingType) { }

	[Address(RVA = "0x135589C", Offset = "0x135589C", Length = "0x8")]
	[Token(Token = "0x600047B")]
	internal JsonContract get_FinalItemContract() { }

	[Address(RVA = "0x1355858", Offset = "0x1355858", Length = "0x8")]
	[Token(Token = "0x6000479")]
	internal JsonContract get_ItemContract() { }

	[Address(RVA = "0x13558A4", Offset = "0x13558A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600047C")]
	public JsonConverter get_ItemConverter() { }

	[Address(RVA = "0x13558B4", Offset = "0x13558B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600047E")]
	public Nullable<Boolean> get_ItemIsReference() { }

	[Address(RVA = "0x13558C4", Offset = "0x13558C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000480")]
	public Nullable<ReferenceLoopHandling> get_ItemReferenceLoopHandling() { }

	[Address(RVA = "0x13558D4", Offset = "0x13558D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000482")]
	public Nullable<TypeNameHandling> get_ItemTypeNameHandling() { }

	[Address(RVA = "0x1355860", Offset = "0x1355860", Length = "0x3C")]
	[Token(Token = "0x600047A")]
	internal void set_ItemContract(JsonContract value) { }

	[Address(RVA = "0x13558AC", Offset = "0x13558AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600047D")]
	public void set_ItemConverter(JsonConverter value) { }

	[Address(RVA = "0x13558BC", Offset = "0x13558BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600047F")]
	public void set_ItemIsReference(Nullable<Boolean> value) { }

	[Address(RVA = "0x13558CC", Offset = "0x13558CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000481")]
	public void set_ItemReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	[Address(RVA = "0x13558DC", Offset = "0x13558DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000483")]
	public void set_ItemTypeNameHandling(Nullable<TypeNameHandling> value) { }

}

