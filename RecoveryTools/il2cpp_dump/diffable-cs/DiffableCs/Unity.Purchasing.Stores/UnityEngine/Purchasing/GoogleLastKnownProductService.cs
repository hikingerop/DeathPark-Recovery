namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
[Preserve]
[Token(Token = "0x200000D")]
internal class GoogleLastKnownProductService : IGoogleLastKnownProductService
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000012")]
	private string <LastKnownOldProductId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000013")]
	private string <LastKnownProductId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000014")]
	private Nullable<GooglePlayReplacementMode> <LastKnownReplacementMode>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000001")]
	public override string LastKnownOldProductId
	{
		[Address(RVA = "0x18A6100", Offset = "0x18A6100", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000020")]
		 get { } //Length: 8
		[Address(RVA = "0x18A6108", Offset = "0x18A6108", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000021")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public override string LastKnownProductId
	{
		[Address(RVA = "0x18A6110", Offset = "0x18A6110", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000022")]
		 get { } //Length: 8
		[Address(RVA = "0x18A6118", Offset = "0x18A6118", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000023")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public override Nullable<GooglePlayReplacementMode> LastKnownReplacementMode
	{
		[Address(RVA = "0x18A6120", Offset = "0x18A6120", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000024")]
		 get { } //Length: 8
		[Address(RVA = "0x18A6128", Offset = "0x18A6128", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000025")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18A6130", Offset = "0x18A6130", Length = "0x74")]
	[Token(Token = "0x6000026")]
	public GoogleLastKnownProductService() { }

	[Address(RVA = "0x18A6100", Offset = "0x18A6100", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000020")]
	public override string get_LastKnownOldProductId() { }

	[Address(RVA = "0x18A6110", Offset = "0x18A6110", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000022")]
	public override string get_LastKnownProductId() { }

	[Address(RVA = "0x18A6120", Offset = "0x18A6120", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000024")]
	public override Nullable<GooglePlayReplacementMode> get_LastKnownReplacementMode() { }

	[Address(RVA = "0x18A6108", Offset = "0x18A6108", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000021")]
	public override void set_LastKnownOldProductId(string value) { }

	[Address(RVA = "0x18A6118", Offset = "0x18A6118", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000023")]
	public override void set_LastKnownProductId(string value) { }

	[Address(RVA = "0x18A6128", Offset = "0x18A6128", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000025")]
	public override void set_LastKnownReplacementMode(Nullable<GooglePlayReplacementMode> value) { }

}

