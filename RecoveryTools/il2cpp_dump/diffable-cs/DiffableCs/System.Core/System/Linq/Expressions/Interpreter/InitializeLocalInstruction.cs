namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x20001AA")]
internal abstract class InitializeLocalInstruction : LocalAccessInstruction
{
	[Token(Token = "0x20001AD")]
	public sealed class ImmutableBox : InitializeLocalInstruction
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000375")]
		private readonly object _defaultValue; //Field offset: 0x18

		[Token(Token = "0x170001E9")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x1405970", Offset = "0x1405970", Length = "0x40")]
			[Token(Token = "0x6000960")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1405830", Offset = "0x1405830", Length = "0x30")]
		[Token(Token = "0x600095E")]
		internal ImmutableBox(int index, object defaultValue) { }

		[Address(RVA = "0x1405970", Offset = "0x1405970", Length = "0x40")]
		[Token(Token = "0x6000960")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x14058A0", Offset = "0x14058A0", Length = "0xD0")]
		[Token(Token = "0x600095F")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001AE")]
	public sealed class ImmutableRefBox : InitializeLocalInstruction
	{

		[Token(Token = "0x170001EA")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x1405AA0", Offset = "0x1405AA0", Length = "0x40")]
			[Token(Token = "0x6000963")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x14059B0", Offset = "0x14059B0", Length = "0x28")]
		[Token(Token = "0x6000961")]
		internal ImmutableRefBox(int index) { }

		[Address(RVA = "0x1405AA0", Offset = "0x1405AA0", Length = "0x40")]
		[Token(Token = "0x6000963")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x14059D8", Offset = "0x14059D8", Length = "0xC8")]
		[Token(Token = "0x6000962")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001AC")]
	public sealed class ImmutableValue : InitializeLocalInstruction, IBoxableInstruction
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000374")]
		private readonly object _defaultValue; //Field offset: 0x18

		[Token(Token = "0x170001E8")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x1405860", Offset = "0x1405860", Length = "0x40")]
			[Token(Token = "0x600095D")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1405718", Offset = "0x1405718", Length = "0x30")]
		[Token(Token = "0x600095A")]
		internal ImmutableValue(int index, object defaultValue) { }

		[Address(RVA = "0x14057B4", Offset = "0x14057B4", Length = "0x7C")]
		[Token(Token = "0x600095C")]
		public override Instruction BoxIfIndexMatches(int index) { }

		[Address(RVA = "0x1405860", Offset = "0x1405860", Length = "0x40")]
		[Token(Token = "0x600095D")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x1405748", Offset = "0x1405748", Length = "0x6C")]
		[Token(Token = "0x600095B")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001B2")]
	public sealed class MutableBox : InitializeLocalInstruction
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000377")]
		private readonly Type _type; //Field offset: 0x18

		[Token(Token = "0x170001EE")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x14060BC", Offset = "0x14060BC", Length = "0x40")]
			[Token(Token = "0x6000971")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1405ED4", Offset = "0x1405ED4", Length = "0x30")]
		[Token(Token = "0x600096F")]
		internal MutableBox(int index, Type type) { }

		[Address(RVA = "0x14060BC", Offset = "0x14060BC", Length = "0x40")]
		[Token(Token = "0x6000971")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x1405F44", Offset = "0x1405F44", Length = "0x178")]
		[Token(Token = "0x6000970")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001B1")]
	public sealed class MutableValue : InitializeLocalInstruction, IBoxableInstruction
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000376")]
		private readonly Type _type; //Field offset: 0x18

		[Token(Token = "0x170001ED")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x1405F04", Offset = "0x1405F04", Length = "0x40")]
			[Token(Token = "0x600096E")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1405D0C", Offset = "0x1405D0C", Length = "0x30")]
		[Token(Token = "0x600096B")]
		internal MutableValue(int index, Type type) { }

		[Address(RVA = "0x1405E58", Offset = "0x1405E58", Length = "0x7C")]
		[Token(Token = "0x600096D")]
		public override Instruction BoxIfIndexMatches(int index) { }

		[Address(RVA = "0x1405F04", Offset = "0x1405F04", Length = "0x40")]
		[Token(Token = "0x600096E")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x1405D3C", Offset = "0x1405D3C", Length = "0x11C")]
		[Token(Token = "0x600096C")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001B0")]
	public sealed class Parameter : InitializeLocalInstruction, IBoxableInstruction
	{

		[Token(Token = "0x170001EC")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x1405CCC", Offset = "0x1405CCC", Length = "0x40")]
			[Token(Token = "0x600096A")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1405C24", Offset = "0x1405C24", Length = "0x28")]
		[Token(Token = "0x6000967")]
		internal Parameter(int index) { }

		[Address(RVA = "0x1405C54", Offset = "0x1405C54", Length = "0x78")]
		[Token(Token = "0x6000969")]
		public override Instruction BoxIfIndexMatches(int index) { }

		[Address(RVA = "0x1405CCC", Offset = "0x1405CCC", Length = "0x40")]
		[Token(Token = "0x600096A")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x1405C4C", Offset = "0x1405C4C", Length = "0x8")]
		[Token(Token = "0x6000968")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001AF")]
	public sealed class ParameterBox : InitializeLocalInstruction
	{

		[Token(Token = "0x170001EB")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x1405BE4", Offset = "0x1405BE4", Length = "0x40")]
			[Token(Token = "0x6000966")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1405AE0", Offset = "0x1405AE0", Length = "0x28")]
		[Token(Token = "0x6000964")]
		public ParameterBox(int index) { }

		[Address(RVA = "0x1405BE4", Offset = "0x1405BE4", Length = "0x40")]
		[Token(Token = "0x6000966")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x1405B08", Offset = "0x1405B08", Length = "0xDC")]
		[Token(Token = "0x6000965")]
		public virtual int Run(InterpretedFrame frame) { }

	}

	[Token(Token = "0x20001AB")]
	public sealed class Reference : InitializeLocalInstruction, IBoxableInstruction
	{

		[Token(Token = "0x170001E7")]
		public virtual string InstructionName
		{
			[Address(RVA = "0x14056D8", Offset = "0x14056D8", Length = "0x40")]
			[Token(Token = "0x6000959")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x14055FC", Offset = "0x14055FC", Length = "0x28")]
		[Token(Token = "0x6000956")]
		internal Reference(int index) { }

		[Address(RVA = "0x1405660", Offset = "0x1405660", Length = "0x78")]
		[Token(Token = "0x6000958")]
		public override Instruction BoxIfIndexMatches(int index) { }

		[Address(RVA = "0x14056D8", Offset = "0x14056D8", Length = "0x40")]
		[Token(Token = "0x6000959")]
		public virtual string get_InstructionName() { }

		[Address(RVA = "0x1405624", Offset = "0x1405624", Length = "0x3C")]
		[Token(Token = "0x6000957")]
		public virtual int Run(InterpretedFrame frame) { }

	}


	[Address(RVA = "0x14055D4", Offset = "0x14055D4", Length = "0x28")]
	[Token(Token = "0x6000955")]
	internal InitializeLocalInstruction(int index) { }

}

