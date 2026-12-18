namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000201")]
internal abstract class NumericConvertInstruction : Instruction
{
	[Token(Token = "0x2000203")]
	public sealed class Checked : NumericConvertInstruction
	{

		[Token(Token = "0x17000218")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x140DF0C", Offset = "0x140DF0C", Length = "0x40")]
			[Token(Token = "0x6000A49")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x140DF4C", Offset = "0x140DF4C", Length = "0x3C")]
		[Token(Token = "0x6000A4A")]
		public Checked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

		[Address(RVA = "0x140DF88", Offset = "0x140DF88", Length = "0x34C")]
		[Token(Token = "0x6000A4B")]
		protected virtual object Convert(object obj) { }

		[Address(RVA = "0x140EA54", Offset = "0x140EA54", Length = "0x360")]
		[Token(Token = "0x6000A4F")]
		private object ConvertDouble(double obj) { }

		[Address(RVA = "0x140E2D4", Offset = "0x140E2D4", Length = "0x250")]
		[Token(Token = "0x6000A4C")]
		private object ConvertInt32(int obj) { }

		[Address(RVA = "0x140E524", Offset = "0x140E524", Length = "0x298")]
		[Token(Token = "0x6000A4D")]
		private object ConvertInt64(long obj) { }

		[Address(RVA = "0x140E7BC", Offset = "0x140E7BC", Length = "0x298")]
		[Token(Token = "0x6000A4E")]
		private object ConvertUInt64(ulong obj) { }

		[Address(RVA = "0x140DF0C", Offset = "0x140DF0C", Length = "0x40")]
		[Token(Token = "0x6000A49")]
		public virtual string get_InstructionName() { }

	}

	[Token(Token = "0x2000204")]
	public sealed class ToUnderlying : NumericConvertInstruction
	{

		[Token(Token = "0x17000219")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x140EDB4", Offset = "0x140EDB4", Length = "0x40")]
			[Token(Token = "0x6000A50")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x140EDF4", Offset = "0x140EDF4", Length = "0x30")]
		[Token(Token = "0x6000A51")]
		public ToUnderlying(TypeCode to, bool isLiftedToNull) { }

		[Address(RVA = "0x140EE24", Offset = "0x140EE24", Length = "0x2F8")]
		[Token(Token = "0x6000A52")]
		protected virtual object Convert(object obj) { }

		[Address(RVA = "0x140EDB4", Offset = "0x140EDB4", Length = "0x40")]
		[Token(Token = "0x6000A50")]
		public virtual string get_InstructionName() { }

	}

	[Token(Token = "0x2000202")]
	public sealed class Unchecked : NumericConvertInstruction
	{

		[Token(Token = "0x17000217")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x140D22C", Offset = "0x140D22C", Length = "0x40")]
			[Token(Token = "0x6000A42")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x140D26C", Offset = "0x140D26C", Length = "0x3C")]
		[Token(Token = "0x6000A43")]
		public Unchecked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

		[Address(RVA = "0x140D2A8", Offset = "0x140D2A8", Length = "0x34C")]
		[Token(Token = "0x6000A44")]
		protected virtual object Convert(object obj) { }

		[Address(RVA = "0x140DC40", Offset = "0x140DC40", Length = "0x2CC")]
		[Token(Token = "0x6000A48")]
		private object ConvertDouble(double obj) { }

		[Address(RVA = "0x140D5F4", Offset = "0x140D5F4", Length = "0x1F8")]
		[Token(Token = "0x6000A45")]
		private object ConvertInt32(int obj) { }

		[Address(RVA = "0x140D7EC", Offset = "0x140D7EC", Length = "0x228")]
		[Token(Token = "0x6000A46")]
		private object ConvertInt64(long obj) { }

		[Address(RVA = "0x140DA14", Offset = "0x140DA14", Length = "0x22C")]
		[Token(Token = "0x6000A47")]
		private object ConvertUInt64(ulong obj) { }

		[Address(RVA = "0x140D22C", Offset = "0x140D22C", Length = "0x40")]
		[Token(Token = "0x6000A42")]
		public virtual string get_InstructionName() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003C9")]
	internal readonly TypeCode _from; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003CA")]
	internal readonly TypeCode _to; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003CB")]
	private readonly bool _isLiftedToNull; //Field offset: 0x18

	[Token(Token = "0x17000215")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x140D0B0", Offset = "0x140D0B0", Length = "0x8")]
		[Token(Token = "0x6000A3F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000214")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x140D070", Offset = "0x140D070", Length = "0x40")]
		[Token(Token = "0x6000A3E")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000216")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x140D0B8", Offset = "0x140D0B8", Length = "0x8")]
		[Token(Token = "0x6000A40")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x140CF0C", Offset = "0x140CF0C", Length = "0x3C")]
	[Token(Token = "0x6000A3B")]
	protected NumericConvertInstruction(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	[Token(Token = "0x6000A3D")]
	protected abstract object Convert(object obj) { }

	[Address(RVA = "0x140D0B0", Offset = "0x140D0B0", Length = "0x8")]
	[Token(Token = "0x6000A3F")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x140D070", Offset = "0x140D070", Length = "0x40")]
	[Token(Token = "0x6000A3E")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x140D0B8", Offset = "0x140D0B8", Length = "0x8")]
	[Token(Token = "0x6000A40")]
	public virtual int get_ProducedStack() { }

	[Address(RVA = "0x140CF48", Offset = "0x140CF48", Length = "0x128")]
	[Token(Token = "0x6000A3C")]
	public virtual int Run(InterpretedFrame frame) { }

	[Address(RVA = "0x140D0C0", Offset = "0x140D0C0", Length = "0x16C")]
	[Token(Token = "0x6000A41")]
	public virtual string ToString() { }

}

