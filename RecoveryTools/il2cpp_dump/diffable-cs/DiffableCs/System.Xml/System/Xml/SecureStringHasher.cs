namespace System.Xml;

[Token(Token = "0x200003C")]
internal class SecureStringHasher : IEqualityComparer<String>
{
	[Token(Token = "0x200003D")]
	private sealed class HashCodeOfStringDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1606A50", Offset = "0x1606A50", Length = "0xA0")]
		[Token(Token = "0x60001A7")]
		public HashCodeOfStringDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1606AF0", Offset = "0x1606AF0", Length = "0x14")]
		[Token(Token = "0x60001A8")]
		public override int Invoke(string s, int sLen, long additionalEntropy) { }

	}

	[Token(Token = "0x4000136")]
	private static HashCodeOfStringDelegate hashCodeDelegate; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000137")]
	private int hashCodeRandomizer; //Field offset: 0x10

	[Address(RVA = "0x16067D4", Offset = "0x16067D4", Length = "0x24")]
	[Token(Token = "0x60001A2")]
	public SecureStringHasher() { }

	[Address(RVA = "0x16067F8", Offset = "0x16067F8", Length = "0x14")]
	[Token(Token = "0x60001A3")]
	public override bool Equals(string x, string y) { }

	[Address(RVA = "0x160680C", Offset = "0x160680C", Length = "0x9C")]
	[Token(Token = "0x60001A4")]
	public override int GetHashCode(string key) { }

	[Address(RVA = "0x16068A8", Offset = "0x16068A8", Length = "0x13C")]
	[Token(Token = "0x60001A6")]
	private static HashCodeOfStringDelegate GetHashCodeDelegate() { }

	[Address(RVA = "0x16069E4", Offset = "0x16069E4", Length = "0x6C")]
	[Token(Token = "0x60001A5")]
	private static int GetHashCodeOfString(string key, int sLen, long additionalEntropy) { }

}

