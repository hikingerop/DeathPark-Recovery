namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000451")]
public static class FormattableStringFactory
{
	[Token(Token = "0x2000452")]
	private sealed class ConcreteFormattableString : FormattableString
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011B0")]
		private readonly string _format; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011B1")]
		private readonly Object[] _arguments; //Field offset: 0x18

		[Token(Token = "0x170003FA")]
		public virtual int ArgumentCount
		{
			[Address(RVA = "0x11DA5EC", Offset = "0x11DA5EC", Length = "0x18")]
			[Token(Token = "0x6002012")]
			 get { } //Length: 24
		}

		[Token(Token = "0x170003F9")]
		public virtual string Format
		{
			[Address(RVA = "0x11DA5DC", Offset = "0x11DA5DC", Length = "0x8")]
			[Token(Token = "0x6002010")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x11DA5B0", Offset = "0x11DA5B0", Length = "0x2C")]
		[Token(Token = "0x600200F")]
		internal ConcreteFormattableString(string format, Object[] arguments) { }

		[Address(RVA = "0x11DA5EC", Offset = "0x11DA5EC", Length = "0x18")]
		[Token(Token = "0x6002012")]
		public virtual int get_ArgumentCount() { }

		[Address(RVA = "0x11DA5DC", Offset = "0x11DA5DC", Length = "0x8")]
		[Token(Token = "0x6002010")]
		public virtual string get_Format() { }

		[Address(RVA = "0x11DA604", Offset = "0x11DA604", Length = "0x30")]
		[Token(Token = "0x6002013")]
		public virtual object GetArgument(int index) { }

		[Address(RVA = "0x11DA5E4", Offset = "0x11DA5E4", Length = "0x8")]
		[Token(Token = "0x6002011")]
		public virtual Object[] GetArguments() { }

		[Address(RVA = "0x11DA634", Offset = "0x11DA634", Length = "0x14")]
		[Token(Token = "0x6002014")]
		public virtual string ToString(IFormatProvider formatProvider) { }

	}


	[Address(RVA = "0x11DA4E0", Offset = "0x11DA4E0", Length = "0xD0")]
	[Token(Token = "0x600200E")]
	public static FormattableString Create(string format, Object[] arguments) { }

}

