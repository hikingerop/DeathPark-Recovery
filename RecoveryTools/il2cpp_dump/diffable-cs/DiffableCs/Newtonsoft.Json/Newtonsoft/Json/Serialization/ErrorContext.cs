namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000AA")]
public class ErrorContext
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400027C")]
	private bool <Traced>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400027D")]
	private readonly Exception <Error>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x400027E")]
	private readonly object <OriginalObject>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x400027F")]
	private readonly object <Member>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000280")]
	private readonly string <Path>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000281")]
	private bool <Handled>k__BackingField; //Field offset: 0x38

	[Token(Token = "0x1700009C")]
	public Exception Error
	{
		[Address(RVA = "0x1354060", Offset = "0x1354060", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600045B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700009D")]
	public bool Handled
	{
		[Address(RVA = "0x1354068", Offset = "0x1354068", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600045C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700009B")]
	internal bool Traced
	{
		[Address(RVA = "0x1354050", Offset = "0x1354050", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000459")]
		internal get { } //Length: 8
		[Address(RVA = "0x1354058", Offset = "0x1354058", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600045A")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1354010", Offset = "0x1354010", Length = "0x40")]
	[Token(Token = "0x6000458")]
	internal ErrorContext(object originalObject, object member, string path, Exception error) { }

	[Address(RVA = "0x1354060", Offset = "0x1354060", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600045B")]
	public Exception get_Error() { }

	[Address(RVA = "0x1354068", Offset = "0x1354068", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600045C")]
	public bool get_Handled() { }

	[Address(RVA = "0x1354050", Offset = "0x1354050", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000459")]
	internal bool get_Traced() { }

	[Address(RVA = "0x1354058", Offset = "0x1354058", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600045A")]
	internal void set_Traced(bool value) { }

}

