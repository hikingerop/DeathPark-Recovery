namespace System;

[Token(Token = "0x20001A1")]
internal class TermInfoReader
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006D0")]
	private int boolSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40006D1")]
	private int numSize; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006D2")]
	private int strOffsets; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006D3")]
	private Byte[] buffer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006D4")]
	private int booleansOffset; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40006D5")]
	private int intOffset; //Field offset: 0x2C

	[Address(RVA = "0x12E7014", Offset = "0x12E7014", Length = "0x270")]
	[Token(Token = "0x6000FD3")]
	public TermInfoReader(string term, string filename) { }

	[Address(RVA = "0x12E7284", Offset = "0x12E7284", Length = "0x84")]
	[Token(Token = "0x6000FD4")]
	public TermInfoReader(string term, Byte[] buffer) { }

	[Address(RVA = "0x12ECC24", Offset = "0x12ECC24", Length = "0xA0")]
	[Token(Token = "0x6000FD5")]
	private void DetermineVersion(short magic) { }

	[Address(RVA = "0x12E7B3C", Offset = "0x12E7B3C", Length = "0x50")]
	[Token(Token = "0x6000FD8")]
	public int Get(TermInfoNumbers number) { }

	[Address(RVA = "0x12E7AB8", Offset = "0x12E7AB8", Length = "0x84")]
	[Token(Token = "0x6000FD9")]
	public string Get(TermInfoStrings tstr) { }

	[Address(RVA = "0x12ECCC4", Offset = "0x12ECCC4", Length = "0x4C")]
	[Token(Token = "0x6000FDB")]
	private short GetInt16(Byte[] buffer, int offset) { }

	[Address(RVA = "0x12ECD10", Offset = "0x12ECD10", Length = "0x7C")]
	[Token(Token = "0x6000FDC")]
	private string GetString(Byte[] buffer, int offset) { }

	[Address(RVA = "0x12EB974", Offset = "0x12EB974", Length = "0x84")]
	[Token(Token = "0x6000FDA")]
	public Byte[] GetStringBytes(TermInfoStrings tstr) { }

	[Address(RVA = "0x12ECD8C", Offset = "0x12ECD8C", Length = "0xB8")]
	[Token(Token = "0x6000FDD")]
	private Byte[] GetStringBytes(Byte[] buffer, int offset) { }

	[Address(RVA = "0x12ECB30", Offset = "0x12ECB30", Length = "0xC0")]
	[Token(Token = "0x6000FD6")]
	private void ReadHeader(Byte[] buffer, ref int position) { }

	[Address(RVA = "0x12ECBF0", Offset = "0x12ECBF0", Length = "0x34")]
	[Token(Token = "0x6000FD7")]
	private void ReadNames(Byte[] buffer, ref int position) { }

}

