namespace UnityEngine.Rendering;

[AttributeUsage(20, AllowMultiple = False)]
[Conditional("UNITY_EDITOR")]
[Token(Token = "0x20000E6")]
public class CurrentPipelineHelpURLAttribute : HelpURLAttribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002E0")]
	private readonly string <pageName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002E1")]
	private readonly string <pageHash>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x170000D8")]
	private string pageHash
	{
		[Address(RVA = "0x18FEFBC", Offset = "0x18FEFBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600079F")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170000D7")]
	private string pageName
	{
		[Address(RVA = "0x18FEFB4", Offset = "0x18FEFB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600079E")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170000D9")]
	public virtual string URL
	{
		[Address(RVA = "0x18FEFF4", Offset = "0x18FEFF4", Length = "0x18")]
		[Token(Token = "0x60007A1")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x18FEFC4", Offset = "0x18FEFC4", Length = "0x30")]
	[Token(Token = "0x60007A0")]
	public CurrentPipelineHelpURLAttribute(string pageName, string pageHash = "") { }

	[Address(RVA = "0x18FEFBC", Offset = "0x18FEFBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600079F")]
	private string get_pageHash() { }

	[Address(RVA = "0x18FEFB4", Offset = "0x18FEFB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600079E")]
	private string get_pageName() { }

	[Address(RVA = "0x18FEFF4", Offset = "0x18FEFF4", Length = "0x18")]
	[Token(Token = "0x60007A1")]
	public virtual string get_URL() { }

}

