namespace EuphoriaGames.DeathPark.Utils;

[Extension]
[Token(Token = "0x2000309")]
public static class StringExtension
{
	[CompilerGenerated]
	[Token(Token = "0x200030A")]
	private sealed class <Chunk>d__1 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C97")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C98")]
		private string <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C99")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C9A")]
		private string value; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C9B")]
		public string <>3__value; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C9C")]
		private int chunkSize; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C9D")]
		public int <>3__chunkSize; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C9E")]
		private int <i>5__2; //Field offset: 0x40

		[Token(Token = "0x170002F6")]
		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[Address(RVA = "0xEAE41C", Offset = "0xEAE41C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60010A4")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002F7")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xEAE45C", Offset = "0xEAE45C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60010A6")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xEADE6C", Offset = "0xEADE6C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60010A1")]
		public <Chunk>d__1(int <>1__state) { }

		[Address(RVA = "0xEAE330", Offset = "0xEAE330", Length = "0xEC")]
		[Token(Token = "0x60010A3")]
		private override bool MoveNext() { }

		[Address(RVA = "0xEAE464", Offset = "0xEAE464", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60010A7")]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[Address(RVA = "0xEAE41C", Offset = "0xEAE41C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60010A4")]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[Address(RVA = "0xEAE508", Offset = "0xEAE508", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60010A8")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xEAE45C", Offset = "0xEAE45C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60010A6")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xEAE424", Offset = "0xEAE424", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60010A5")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xEAE32C", Offset = "0xEAE32C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60010A2")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000C96")]
	private static readonly Random random; //Field offset: 0x0

	[Address(RVA = "0xEAE2BC", Offset = "0xEAE2BC", Length = "0x70")]
	[Token(Token = "0x60010A0")]
	private static StringExtension() { }

	[Address(RVA = "0xEADF28", Offset = "0xEADF28", Length = "0x7C")]
	[Extension]
	[Token(Token = "0x600109B")]
	public static string CapitalizeFirstLetter(string value) { }

	[Address(RVA = "0xEADDEC", Offset = "0xEADDEC", Length = "0x80")]
	[Extension]
	[IteratorStateMachine(typeof(<Chunk>d__1))]
	[Token(Token = "0x6001099")]
	public static IEnumerable<String> Chunk(string value, int chunkSize) { }

	[Address(RVA = "0xEAE0AC", Offset = "0xEAE0AC", Length = "0x20")]
	[Extension]
	[Token(Token = "0x600109D")]
	public static bool Contains(string source, string value, StringComparison comparison) { }

	[Address(RVA = "0xEADEA0", Offset = "0xEADEA0", Length = "0x88")]
	[Extension]
	[Token(Token = "0x600109A")]
	public static char Random(string value) { }

	[Address(RVA = "0xEAE194", Offset = "0xEAE194", Length = "0x128")]
	[Extension]
	[Token(Token = "0x600109F")]
	public static string RemoveWhitespaces(string value) { }

	[Address(RVA = "0xEADFA4", Offset = "0xEADFA4", Length = "0x108")]
	[Extension]
	[Token(Token = "0x600109C")]
	public static string ToPascalCase(string input) { }

	[Address(RVA = "0xEAE0CC", Offset = "0xEAE0CC", Length = "0xC8")]
	[Extension]
	[Token(Token = "0x600109E")]
	public static string Truncate(string value, int maxLength) { }

}

