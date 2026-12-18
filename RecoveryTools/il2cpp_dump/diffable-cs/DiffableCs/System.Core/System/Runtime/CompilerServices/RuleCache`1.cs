namespace System.Runtime.CompilerServices;

[DebuggerStepThrough]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x2000252")]
public class RuleCache
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000430")]
	private T[] _rules; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000431")]
	private readonly object _cacheLock; //Field offset: 0x0

	[Address(RVA = "0x10481E0", Offset = "0x10481E0", Length = "0xC8")]
	[Token(Token = "0x6000B72")]
	internal RuleCache`1() { }

	[Address(RVA = "0x10485FC", Offset = "0x10485FC", Length = "0x110")]
	[Token(Token = "0x6000B76")]
	private static T[] AddOrInsert(T[] rules, T item) { }

	[Address(RVA = "0x104851C", Offset = "0x104851C", Length = "0xE0")]
	[Token(Token = "0x6000B75")]
	internal void AddRule(T newRule) { }

	[Address(RVA = "0x10482A8", Offset = "0x10482A8", Length = "0x8")]
	[Token(Token = "0x6000B73")]
	internal T[] GetRules() { }

	[Address(RVA = "0x10482B0", Offset = "0x10482B0", Length = "0x26C")]
	[Token(Token = "0x6000B74")]
	internal void MoveRule(T rule, int i) { }

}

