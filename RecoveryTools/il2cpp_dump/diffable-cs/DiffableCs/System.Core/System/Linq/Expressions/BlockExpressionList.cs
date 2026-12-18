namespace System.Linq.Expressions;

[DefaultMember("Item")]
[Token(Token = "0x200006E")]
internal class BlockExpressionList : IList<Expression>, ICollection<Expression>, IEnumerable<Expression>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x200006F")]
	private sealed class <GetEnumerator>d__18 : IEnumerator<Expression>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000F2")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000F3")]
		private Expression <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000F4")]
		public BlockExpressionList <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000F5")]
		private int <i>5__2; //Field offset: 0x28

		[Token(Token = "0x17000066")]
		private override Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.Current
		{
			[Address(RVA = "0x13CADE0", Offset = "0x13CADE0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002D4")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000067")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x13CAE20", Offset = "0x13CAE20", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002D6")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x13CACEC", Offset = "0x13CACEC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002D1")]
		public <GetEnumerator>d__18(int <>1__state) { }

		[Address(RVA = "0x13CAD1C", Offset = "0x13CAD1C", Length = "0xC4")]
		[Token(Token = "0x60002D3")]
		private override bool MoveNext() { }

		[Address(RVA = "0x13CADE0", Offset = "0x13CADE0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002D4")]
		private override Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.get_Current() { }

		[Address(RVA = "0x13CAE20", Offset = "0x13CAE20", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002D6")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x13CADE8", Offset = "0x13CADE8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002D5")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x13CAD18", Offset = "0x13CAD18", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002D2")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F0")]
	private readonly BlockExpression _block; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000F1")]
	private readonly Expression _arg0; //Field offset: 0x18

	[Token(Token = "0x17000064")]
	public override int Count
	{
		[Address(RVA = "0x13CAC20", Offset = "0x13CAC20", Length = "0x1C")]
		[Token(Token = "0x60002CC")]
		 get { } //Length: 28
	}

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x17000065")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x13CAC3C", Offset = "0x13CAC3C", Length = "0x28")]
		[Token(Token = "0x60002CD")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000063")]
	public override Expression Item
	{
		[Address(RVA = "0x13CA9DC", Offset = "0x13CA9DC", Length = "0x28")]
		[Token(Token = "0x60002C6")]
		 get { } //Length: 40
		[Address(RVA = "0x13CAA04", Offset = "0x13CAA04", Length = "0x28")]
		[ExcludeFromCodeCoverage]
		[Token(Token = "0x60002C7")]
		 set { } //Length: 40
	}

	[Address(RVA = "0x13C9998", Offset = "0x13C9998", Length = "0x2C")]
	[Token(Token = "0x60002C2")]
	internal BlockExpressionList(BlockExpression provider, Expression arg0) { }

	[Address(RVA = "0x13CAA2C", Offset = "0x13CAA2C", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60002C8")]
	public override void Add(Expression item) { }

	[Address(RVA = "0x13CAA54", Offset = "0x13CAA54", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60002C9")]
	public override void Clear() { }

	[Address(RVA = "0x13CAA7C", Offset = "0x13CAA7C", Length = "0x18")]
	[Token(Token = "0x60002CA")]
	public override bool Contains(Expression item) { }

	[Address(RVA = "0x13CAA94", Offset = "0x13CAA94", Length = "0x18C")]
	[Token(Token = "0x60002CB")]
	public override void CopyTo(Expression[] array, int index) { }

	[Address(RVA = "0x13CAC20", Offset = "0x13CAC20", Length = "0x1C")]
	[Token(Token = "0x60002CC")]
	public override int get_Count() { }

	[Address(RVA = "0x13CAC3C", Offset = "0x13CAC3C", Length = "0x28")]
	[Token(Token = "0x60002CD")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x13CA9DC", Offset = "0x13CA9DC", Length = "0x28")]
	[Token(Token = "0x60002C6")]
	public override Expression get_Item(int index) { }

	[Address(RVA = "0x13CAC8C", Offset = "0x13CAC8C", Length = "0x60")]
	[IteratorStateMachine(typeof(<GetEnumerator>d__18))]
	[Token(Token = "0x60002CF")]
	public override IEnumerator<Expression> GetEnumerator() { }

	[Address(RVA = "0x13CA904", Offset = "0x13CA904", Length = "0x88")]
	[Token(Token = "0x60002C3")]
	public override int IndexOf(Expression item) { }

	[Address(RVA = "0x13CA98C", Offset = "0x13CA98C", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60002C4")]
	public override void Insert(int index, Expression item) { }

	[Address(RVA = "0x13CAC64", Offset = "0x13CAC64", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60002CE")]
	public override bool Remove(Expression item) { }

	[Address(RVA = "0x13CA9B4", Offset = "0x13CA9B4", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60002C5")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x13CAA04", Offset = "0x13CAA04", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60002C7")]
	public override void set_Item(int index, Expression value) { }

	[Address(RVA = "0x13CAD14", Offset = "0x13CAD14", Length = "0x4")]
	[Token(Token = "0x60002D0")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

