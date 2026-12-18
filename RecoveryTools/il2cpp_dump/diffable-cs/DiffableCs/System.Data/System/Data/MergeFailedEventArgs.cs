namespace System.Data;

[Token(Token = "0x2000071")]
public class MergeFailedEventArgs : EventArgs
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000248")]
	private readonly DataTable <Table>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000249")]
	private readonly string <Conflict>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000F1")]
	public string Conflict
	{
		[Address(RVA = "0x1499214", Offset = "0x1499214", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000637")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x14991A4", Offset = "0x14991A4", Length = "0x70")]
	[Token(Token = "0x6000636")]
	public MergeFailedEventArgs(DataTable table, string conflict) { }

	[Address(RVA = "0x1499214", Offset = "0x1499214", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000637")]
	public string get_Conflict() { }

}

