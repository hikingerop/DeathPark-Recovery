namespace System.IO.Enumeration;

[Token(Token = "0x200064F")]
public class FileSystemEnumerable : IEnumerable<TResult>, IEnumerable
{
	[Token(Token = "0x2000652")]
	private sealed class DelegateEnumerator : FileSystemEnumerator<TResult>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400195C")]
		private readonly FileSystemEnumerable<TResult> _enumerable; //Field offset: 0x0

		[Address(RVA = "0xFBC6AC", Offset = "0xFBC6AC", Length = "0x6C")]
		[Token(Token = "0x6002FB8")]
		public DelegateEnumerator(FileSystemEnumerable<TResult> enumerable) { }

		[Address(RVA = "0xFBC840", Offset = "0xFBC840", Length = "0x54")]
		[Token(Token = "0x6002FBB")]
		protected virtual bool ShouldIncludeEntry(ref FileSystemEntry entry) { }

		[Address(RVA = "0xFBC7EC", Offset = "0xFBC7EC", Length = "0x54")]
		[Token(Token = "0x6002FBA")]
		protected virtual bool ShouldRecurseIntoEntry(ref FileSystemEntry entry) { }

		[Address(RVA = "0xFBC718", Offset = "0xFBC718", Length = "0xD4")]
		[Token(Token = "0x6002FB9")]
		protected virtual TResult TransformEntry(ref FileSystemEntry entry) { }

	}

	[Token(Token = "0x2000650")]
	internal sealed class FindPredicate : MulticastDelegate
	{

		[Address(RVA = "0xFECCC4", Offset = "0xFECCC4", Length = "0x9C")]
		[Token(Token = "0x6002FB4")]
		public FindPredicate(object object, IntPtr method) { }

		[Address(RVA = "0xFECD60", Offset = "0xFECD60", Length = "0x14")]
		[Token(Token = "0x6002FB5")]
		public override bool Invoke(ref FileSystemEntry entry) { }

	}

	[Token(Token = "0x2000651")]
	internal sealed class FindTransform : MulticastDelegate
	{

		[Address(RVA = "0xFECD74", Offset = "0xFECD74", Length = "0xA0")]
		[Token(Token = "0x6002FB6")]
		public FindTransform(object object, IntPtr method) { }

		[Address(RVA = "0xFECE14", Offset = "0xFECE14", Length = "0x14")]
		[Token(Token = "0x6002FB7")]
		public override TResult Invoke(ref FileSystemEntry entry) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001956")]
	private DelegateEnumerator<TResult> _enumerator; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001957")]
	private readonly FindTransform<TResult> _transform; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001958")]
	private readonly EnumerationOptions _options; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001959")]
	private readonly string _directory; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400195A")]
	private FindPredicate<TResult> <ShouldIncludePredicate>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400195B")]
	private FindPredicate<TResult> <ShouldRecursePredicate>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000793")]
	public FindPredicate<TResult> ShouldIncludePredicate
	{
		[Address(RVA = "0xFEA9CC", Offset = "0xFEA9CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002FAF")]
		 get { } //Length: 8
		[Address(RVA = "0xFEA9D4", Offset = "0xFEA9D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002FB0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000794")]
	public FindPredicate<TResult> ShouldRecursePredicate
	{
		[Address(RVA = "0xFEA9DC", Offset = "0xFEA9DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002FB1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xFEA85C", Offset = "0xFEA85C", Length = "0x170")]
	[Token(Token = "0x6002FAE")]
	public FileSystemEnumerable`1(string directory, FindTransform<TResult> transform, EnumerationOptions options = null) { }

	[Address(RVA = "0xFEA9CC", Offset = "0xFEA9CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002FAF")]
	public FindPredicate<TResult> get_ShouldIncludePredicate() { }

	[Address(RVA = "0xFEA9DC", Offset = "0xFEA9DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002FB1")]
	public FindPredicate<TResult> get_ShouldRecursePredicate() { }

	[Address(RVA = "0xFEA9E4", Offset = "0xFEA9E4", Length = "0x6C")]
	[Token(Token = "0x6002FB2")]
	public override IEnumerator<TResult> GetEnumerator() { }

	[Address(RVA = "0xFEA9D4", Offset = "0xFEA9D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002FB0")]
	public void set_ShouldIncludePredicate(FindPredicate<TResult> value) { }

	[Address(RVA = "0xFEAA50", Offset = "0xFEAA50", Length = "0x10")]
	[Token(Token = "0x6002FB3")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

