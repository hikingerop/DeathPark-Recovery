namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000231")]
internal abstract class NullableMethodCallInstruction : Instruction
{
	[Token(Token = "0x2000236")]
	private sealed class EqualsClass : NullableMethodCallInstruction
	{

		[Token(Token = "0x1700023E")]
		public virtual int ConsumedStack
		{
			[Address(RVA = "0x14136AC", Offset = "0x14136AC", Length = "0x8")]
			[Token(Token = "0x6000AE2")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1413448", Offset = "0x1413448", Length = "0x8")]
		[Token(Token = "0x6000AE4")]
		public EqualsClass() { }

		[Address(RVA = "0x14136AC", Offset = "0x14136AC", Length = "0x8")]
		[Token(Token = "0x6000AE2")]
		public virtual int get_ConsumedStack() { }

		[Address(RVA = "0x14136B4", Offset = "0x14136B4", Length = "0xC8")]
		[Token(Token = "0x6000AE3")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000238")]
	private sealed class GetHashCodeClass : NullableMethodCallInstruction
	{

		[Address(RVA = "0x1413450", Offset = "0x1413450", Length = "0x8")]
		[Token(Token = "0x6000AE8")]
		public GetHashCodeClass() { }

		[Address(RVA = "0x14137FC", Offset = "0x14137FC", Length = "0x50")]
		[Token(Token = "0x6000AE7")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000233")]
	private sealed class GetValue : NullableMethodCallInstruction
	{

		[Address(RVA = "0x1413440", Offset = "0x1413440", Length = "0x8")]
		[Token(Token = "0x6000ADC")]
		public GetValue() { }

		[Address(RVA = "0x141356C", Offset = "0x141356C", Length = "0x84")]
		[Token(Token = "0x6000ADB")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000234")]
	private sealed class GetValueOrDefault : NullableMethodCallInstruction
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003FA")]
		private readonly Type _defaultValueType; //Field offset: 0x10

		[Address(RVA = "0x1413458", Offset = "0x1413458", Length = "0x44")]
		[Token(Token = "0x6000ADD")]
		public GetValueOrDefault(MethodInfo mi) { }

		[Address(RVA = "0x14135F0", Offset = "0x14135F0", Length = "0x60")]
		[Token(Token = "0x6000ADE")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000235")]
	private sealed class GetValueOrDefault1 : NullableMethodCallInstruction
	{

		[Token(Token = "0x1700023D")]
		public virtual int ConsumedStack
		{
			[Address(RVA = "0x1413650", Offset = "0x1413650", Length = "0x8")]
			[Token(Token = "0x6000ADF")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x141349C", Offset = "0x141349C", Length = "0x8")]
		[Token(Token = "0x6000AE1")]
		public GetValueOrDefault1() { }

		[Address(RVA = "0x1413650", Offset = "0x1413650", Length = "0x8")]
		[Token(Token = "0x6000ADF")]
		public virtual int get_ConsumedStack() { }

		[Address(RVA = "0x1413658", Offset = "0x1413658", Length = "0x54")]
		[Token(Token = "0x6000AE0")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000232")]
	private sealed class HasValue : NullableMethodCallInstruction
	{

		[Address(RVA = "0x1413438", Offset = "0x1413438", Length = "0x8")]
		[Token(Token = "0x6000ADA")]
		public HasValue() { }

		[Address(RVA = "0x1413530", Offset = "0x1413530", Length = "0x3C")]
		[Token(Token = "0x6000AD9")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x2000237")]
	private sealed class ToStringClass : NullableMethodCallInstruction
	{

		[Address(RVA = "0x14134A4", Offset = "0x14134A4", Length = "0x8")]
		[Token(Token = "0x6000AE6")]
		public ToStringClass() { }

		[Address(RVA = "0x141377C", Offset = "0x141377C", Length = "0x80")]
		[Token(Token = "0x6000AE5")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x40003F4")]
	private static NullableMethodCallInstruction s_hasValue; //Field offset: 0x0
	[Token(Token = "0x40003F5")]
	private static NullableMethodCallInstruction s_value; //Field offset: 0x8
	[Token(Token = "0x40003F6")]
	private static NullableMethodCallInstruction s_equals; //Field offset: 0x10
	[Token(Token = "0x40003F7")]
	private static NullableMethodCallInstruction s_getHashCode; //Field offset: 0x18
	[Token(Token = "0x40003F8")]
	private static NullableMethodCallInstruction s_getValueOrDefault1; //Field offset: 0x20
	[Token(Token = "0x40003F9")]
	private static NullableMethodCallInstruction s_toString; //Field offset: 0x28

	[Token(Token = "0x1700023A")]
	public virtual int ConsumedStack
	{
		[Address(RVA = "0x141309C", Offset = "0x141309C", Length = "0x8")]
		[Token(Token = "0x6000AD3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023C")]
	public virtual string InstructionName
	{
		[Address(RVA = "0x14130AC", Offset = "0x14130AC", Length = "0x40")]
		[Token(Token = "0x6000AD5")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700023B")]
	public virtual int ProducedStack
	{
		[Address(RVA = "0x14130A4", Offset = "0x14130A4", Length = "0x8")]
		[Token(Token = "0x6000AD4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x14130EC", Offset = "0x14130EC", Length = "0x8")]
	[Token(Token = "0x6000AD6")]
	private NullableMethodCallInstruction() { }

	[Address(RVA = "0x14130F4", Offset = "0x14130F4", Length = "0x344")]
	[Token(Token = "0x6000AD7")]
	public static Instruction Create(string method, int argCount, MethodInfo mi) { }

	[Address(RVA = "0x14134AC", Offset = "0x14134AC", Length = "0x84")]
	[Token(Token = "0x6000AD8")]
	public static Instruction CreateGetValue() { }

	[Address(RVA = "0x141309C", Offset = "0x141309C", Length = "0x8")]
	[Token(Token = "0x6000AD3")]
	public virtual int get_ConsumedStack() { }

	[Address(RVA = "0x14130AC", Offset = "0x14130AC", Length = "0x40")]
	[Token(Token = "0x6000AD5")]
	public virtual string get_InstructionName() { }

	[Address(RVA = "0x14130A4", Offset = "0x14130A4", Length = "0x8")]
	[Token(Token = "0x6000AD4")]
	public virtual int get_ProducedStack() { }

}

