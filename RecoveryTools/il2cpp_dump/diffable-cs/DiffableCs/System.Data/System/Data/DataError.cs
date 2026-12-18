namespace System.Data;

[Token(Token = "0x2000033")]
internal sealed class DataError
{
	[Token(Token = "0x2000034")]
	public struct ColumnError
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000110")]
		internal DataColumn _column; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000111")]
		internal string _error; //Field offset: 0x8

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400010D")]
	private string _rowError; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400010E")]
	private int _count; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400010F")]
	private ColumnError[] _errorList; //Field offset: 0x20

	[Token(Token = "0x1700008E")]
	internal bool HasErrors
	{
		[Address(RVA = "0x1475554", Offset = "0x1475554", Length = "0x30")]
		[Token(Token = "0x60003B3")]
		internal get { } //Length: 48
	}

	[Token(Token = "0x1700008D")]
	internal string Text
	{
		[Address(RVA = "0x147552C", Offset = "0x147552C", Length = "0x8")]
		[Token(Token = "0x60003B1")]
		internal get { } //Length: 8
		[Address(RVA = "0x1475534", Offset = "0x1475534", Length = "0x20")]
		[Token(Token = "0x60003B2")]
		internal set { } //Length: 32
	}

	[Address(RVA = "0x147549C", Offset = "0x147549C", Length = "0x20")]
	[Token(Token = "0x60003AF")]
	internal DataError() { }

	[Address(RVA = "0x14754BC", Offset = "0x14754BC", Length = "0x50")]
	[Token(Token = "0x60003B0")]
	internal DataError(string rowError) { }

	[Address(RVA = "0x1475664", Offset = "0x1475664", Length = "0xAC")]
	[Token(Token = "0x60003B6")]
	internal void Clear(DataColumn column) { }

	[Address(RVA = "0x14758B4", Offset = "0x14758B4", Length = "0x74")]
	[Token(Token = "0x60003B7")]
	internal void Clear() { }

	[Address(RVA = "0x1475554", Offset = "0x1475554", Length = "0x30")]
	[Token(Token = "0x60003B3")]
	internal bool get_HasErrors() { }

	[Address(RVA = "0x147552C", Offset = "0x147552C", Length = "0x8")]
	[Token(Token = "0x60003B1")]
	internal string get_Text() { }

	[Address(RVA = "0x1475850", Offset = "0x1475850", Length = "0x64")]
	[Token(Token = "0x60003B5")]
	internal string GetColumnError(DataColumn column) { }

	[Address(RVA = "0x1475928", Offset = "0x1475928", Length = "0xF0")]
	[Token(Token = "0x60003B8")]
	internal DataColumn[] GetColumnsInError() { }

	[Address(RVA = "0x1475710", Offset = "0x1475710", Length = "0x140")]
	[Token(Token = "0x60003BA")]
	internal int IndexOf(DataColumn column) { }

	[Address(RVA = "0x1475534", Offset = "0x1475534", Length = "0x20")]
	[Token(Token = "0x60003B2")]
	internal void set_Text(string value) { }

	[Address(RVA = "0x1475584", Offset = "0x1475584", Length = "0xE0")]
	[Token(Token = "0x60003B4")]
	internal void SetColumnError(DataColumn column, string error) { }

	[Address(RVA = "0x147550C", Offset = "0x147550C", Length = "0x20")]
	[Token(Token = "0x60003B9")]
	private void SetText(string errorText) { }

}

