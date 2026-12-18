namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200018E")]
internal sealed class DebugInfo
{
	[Token(Token = "0x200018F")]
	private class DebugInfoComparer : IComparer<DebugInfo>
	{

		[Address(RVA = "0x13F384C", Offset = "0x13F384C", Length = "0x8")]
		[Token(Token = "0x600084C")]
		public DebugInfoComparer() { }

		[Address(RVA = "0x13F3854", Offset = "0x13F3854", Length = "0x2C")]
		[Token(Token = "0x600084B")]
		private override int System.Collections.Generic.IComparer<System.Linq.Expressions.Interpreter.DebugInfo>.Compare(DebugInfo d1, DebugInfo d2) { }

	}

	[Token(Token = "0x4000348")]
	private static readonly DebugInfoComparer s_debugComparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000343")]
	public int StartLine; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000344")]
	public int EndLine; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000345")]
	public int Index; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000346")]
	public string FileName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000347")]
	public bool IsClear; //Field offset: 0x28

	[Address(RVA = "0x13F37DC", Offset = "0x13F37DC", Length = "0x70")]
	[Token(Token = "0x600084A")]
	private static DebugInfo() { }

	[Address(RVA = "0x13F35AC", Offset = "0x13F35AC", Length = "0x8")]
	[Token(Token = "0x6000849")]
	public DebugInfo() { }

	[Address(RVA = "0x13EF850", Offset = "0x13EF850", Length = "0xE4")]
	[Token(Token = "0x6000847")]
	public static DebugInfo GetMatchingDebugInfo(DebugInfo[] debugInfos, int index) { }

	[Address(RVA = "0x13F35B4", Offset = "0x13F35B4", Length = "0x228")]
	[Token(Token = "0x6000848")]
	public virtual string ToString() { }

}

