namespace System;

[IsReadOnly]
[Token(Token = "0x20001BB")]
public struct decimal : IFormattable, IComparable, IConvertible, IComparable<Decimal>, IEquatable<Decimal>, IDeserializationCallback, ISpanFormattable
{
	[Token(Token = "0x20001BC")]
	private struct DecCalc
	{
		[Token(Token = "0x20001BF")]
		private struct Buf12
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40008C4")]
			public uint U0; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40008C7")]
			private ulong ulo64LE; //Field offset: 0x0
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40008C5")]
			public uint U1; //Field offset: 0x4
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40008C8")]
			private ulong uhigh64LE; //Field offset: 0x4
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40008C6")]
			public uint U2; //Field offset: 0x8

			[Token(Token = "0x1700017E")]
			public ulong High64
			{
				[Address(RVA = "0x12F4F1C", Offset = "0x12F4F1C", Length = "0x8")]
				[Token(Token = "0x60010C0")]
				 get { } //Length: 8
				[Address(RVA = "0x12F4F24", Offset = "0x12F4F24", Length = "0x8")]
				[Token(Token = "0x60010C1")]
				 set { } //Length: 8
			}

			[Token(Token = "0x1700017D")]
			public ulong Low64
			{
				[Address(RVA = "0x12F4F2C", Offset = "0x12F4F2C", Length = "0x8")]
				[Token(Token = "0x60010BE")]
				 get { } //Length: 8
				[Address(RVA = "0x12F4F34", Offset = "0x12F4F34", Length = "0x8")]
				[Token(Token = "0x60010BF")]
				 set { } //Length: 8
			}

			[Address(RVA = "0x12F4F1C", Offset = "0x12F4F1C", Length = "0x8")]
			[Token(Token = "0x60010C0")]
			public ulong get_High64() { }

			[Address(RVA = "0x12F4F2C", Offset = "0x12F4F2C", Length = "0x8")]
			[Token(Token = "0x60010BE")]
			public ulong get_Low64() { }

			[Address(RVA = "0x12F4F24", Offset = "0x12F4F24", Length = "0x8")]
			[Token(Token = "0x60010C1")]
			public void set_High64(ulong value) { }

			[Address(RVA = "0x12F4F34", Offset = "0x12F4F34", Length = "0x8")]
			[Token(Token = "0x60010BF")]
			public void set_Low64(ulong value) { }

		}

		[Token(Token = "0x20001C0")]
		private struct Buf16
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40008C9")]
			public uint U0; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40008CD")]
			private ulong ulo64LE; //Field offset: 0x0
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40008CA")]
			public uint U1; //Field offset: 0x4
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40008CB")]
			public uint U2; //Field offset: 0x8
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40008CE")]
			private ulong uhigh64LE; //Field offset: 0x8
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40008CC")]
			public uint U3; //Field offset: 0xC

			[Token(Token = "0x17000180")]
			public ulong High64
			{
				[Address(RVA = "0x12F5410", Offset = "0x12F5410", Length = "0x8")]
				[Token(Token = "0x60010C4")]
				 get { } //Length: 8
				[Address(RVA = "0x12F672C", Offset = "0x12F672C", Length = "0x8")]
				[Token(Token = "0x60010C5")]
				 set { } //Length: 8
			}

			[Token(Token = "0x1700017F")]
			public ulong Low64
			{
				[Address(RVA = "0x12F5418", Offset = "0x12F5418", Length = "0x8")]
				[Token(Token = "0x60010C2")]
				 get { } //Length: 8
				[Address(RVA = "0x12F5420", Offset = "0x12F5420", Length = "0x8")]
				[Token(Token = "0x60010C3")]
				 set { } //Length: 8
			}

			[Address(RVA = "0x12F5410", Offset = "0x12F5410", Length = "0x8")]
			[Token(Token = "0x60010C4")]
			public ulong get_High64() { }

			[Address(RVA = "0x12F5418", Offset = "0x12F5418", Length = "0x8")]
			[Token(Token = "0x60010C2")]
			public ulong get_Low64() { }

			[Address(RVA = "0x12F672C", Offset = "0x12F672C", Length = "0x8")]
			[Token(Token = "0x60010C5")]
			public void set_High64(ulong value) { }

			[Address(RVA = "0x12F5420", Offset = "0x12F5420", Length = "0x8")]
			[Token(Token = "0x60010C3")]
			public void set_Low64(ulong value) { }

		}

		[Token(Token = "0x20001C1")]
		private struct Buf24
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40008CF")]
			public uint U0; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40008D5")]
			private ulong ulo64LE; //Field offset: 0x0
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40008D0")]
			public uint U1; //Field offset: 0x4
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40008D1")]
			public uint U2; //Field offset: 0x8
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40008D6")]
			private ulong umid64LE; //Field offset: 0x8
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40008D2")]
			public uint U3; //Field offset: 0xC
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40008D3")]
			public uint U4; //Field offset: 0x10
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40008D7")]
			private ulong uhigh64LE; //Field offset: 0x10
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40008D4")]
			public uint U5; //Field offset: 0x14

			[Token(Token = "0x17000183")]
			public ulong High64
			{
				[Address(RVA = "0x12F6724", Offset = "0x12F6724", Length = "0x8")]
				[Token(Token = "0x60010C9")]
				 set { } //Length: 8
			}

			[Token(Token = "0x17000181")]
			public ulong Low64
			{
				[Address(RVA = "0x12F6558", Offset = "0x12F6558", Length = "0x8")]
				[Token(Token = "0x60010C6")]
				 get { } //Length: 8
				[Address(RVA = "0x12F6548", Offset = "0x12F6548", Length = "0x8")]
				[Token(Token = "0x60010C7")]
				 set { } //Length: 8
			}

			[Token(Token = "0x17000182")]
			public ulong Mid64
			{
				[Address(RVA = "0x12F6550", Offset = "0x12F6550", Length = "0x8")]
				[Token(Token = "0x60010C8")]
				 set { } //Length: 8
			}

			[Address(RVA = "0x12F6558", Offset = "0x12F6558", Length = "0x8")]
			[Token(Token = "0x60010C6")]
			public ulong get_Low64() { }

			[Address(RVA = "0x12F6724", Offset = "0x12F6724", Length = "0x8")]
			[Token(Token = "0x60010C9")]
			public void set_High64(ulong value) { }

			[Address(RVA = "0x12F6548", Offset = "0x12F6548", Length = "0x8")]
			[Token(Token = "0x60010C7")]
			public void set_Low64(ulong value) { }

			[Address(RVA = "0x12F6550", Offset = "0x12F6550", Length = "0x8")]
			[Token(Token = "0x60010C8")]
			public void set_Mid64(ulong value) { }

		}

		[Token(Token = "0x20001BE")]
		private struct PowerOvfl
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40008C2")]
			public readonly uint Hi; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40008C3")]
			public readonly ulong MidLo; //Field offset: 0x8

			[Address(RVA = "0x12F6950", Offset = "0x12F6950", Length = "0x14")]
			[Token(Token = "0x60010BD")]
			public PowerOvfl(uint hi, uint mid, uint lo) { }

		}

		[Token(Token = "0x20001BD")]
		public enum RoundingMode
		{
			ToEven = 0,
			AwayFromZero = 1,
			Truncate = 2,
			Floor = 3,
			Ceiling = 4,
		}

		[Token(Token = "0x40008B8")]
		private static readonly UInt32[] s_powers10; //Field offset: 0x0
		[Token(Token = "0x40008B9")]
		private static readonly UInt64[] s_ulongPowers10; //Field offset: 0x8
		[Token(Token = "0x40008BA")]
		private static readonly Double[] s_doublePowers10; //Field offset: 0x10
		[Token(Token = "0x40008BB")]
		private static readonly PowerOvfl[] PowerOvflValues; //Field offset: 0x18
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008B3")]
		private uint uflags; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008B4")]
		private uint uhi; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008B5")]
		private uint ulo; //Field offset: 0x8
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008B7")]
		private ulong ulomidLE; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008B6")]
		private uint umid; //Field offset: 0xC

		[Token(Token = "0x17000178")]
		private uint High
		{
			[Address(RVA = "0x12F4D28", Offset = "0x12F4D28", Length = "0x8")]
			[Token(Token = "0x6001096")]
			private get { } //Length: 8
			[Address(RVA = "0x12F4D30", Offset = "0x12F4D30", Length = "0x8")]
			[Token(Token = "0x6001097")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700017B")]
		private bool IsNegative
		{
			[Address(RVA = "0x12F4D58", Offset = "0x12F4D58", Length = "0xC")]
			[Token(Token = "0x600109C")]
			private get { } //Length: 12
		}

		[Token(Token = "0x17000179")]
		private uint Low
		{
			[Address(RVA = "0x12F4D38", Offset = "0x12F4D38", Length = "0x8")]
			[Token(Token = "0x6001098")]
			private get { } //Length: 8
			[Address(RVA = "0x12F4D40", Offset = "0x12F4D40", Length = "0x8")]
			[Token(Token = "0x6001099")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700017C")]
		private ulong Low64
		{
			[Address(RVA = "0x12F4D64", Offset = "0x12F4D64", Length = "0x8")]
			[Token(Token = "0x600109D")]
			private get { } //Length: 8
			[Address(RVA = "0x12F4D6C", Offset = "0x12F4D6C", Length = "0x8")]
			[Token(Token = "0x600109E")]
			private set { } //Length: 8
		}

		[Token(Token = "0x1700017A")]
		private uint Mid
		{
			[Address(RVA = "0x12F4D48", Offset = "0x12F4D48", Length = "0x8")]
			[Token(Token = "0x600109A")]
			private get { } //Length: 8
			[Address(RVA = "0x12F4D50", Offset = "0x12F4D50", Length = "0x8")]
			[Token(Token = "0x600109B")]
			private set { } //Length: 8
		}

		[Address(RVA = "0x12F6734", Offset = "0x12F6734", Length = "0x21C")]
		[Token(Token = "0x60010BC")]
		private static DecCalc() { }

		[Address(RVA = "0x12F6328", Offset = "0x12F6328", Length = "0x30")]
		[Token(Token = "0x60010AF")]
		private static bool Add32To96(ref Buf12 bufNum, uint value) { }

		[Address(RVA = "0x12F0428", Offset = "0x12F0428", Length = "0x6B8")]
		[Token(Token = "0x60010B0")]
		internal static void DecAddSub(ref DecCalc d1, ref DecCalc d2, bool sign) { }

		[Address(RVA = "0x12EF6EC", Offset = "0x12EF6EC", Length = "0x5C")]
		[Token(Token = "0x60010BB")]
		internal static uint DecDivMod1E9(ref DecCalc value) { }

		[Address(RVA = "0x12F5300", Offset = "0x12F5300", Length = "0x110")]
		[Token(Token = "0x60010A7")]
		private static uint Div128By96(ref Buf16 bufNum, ref Buf12 bufDen) { }

		[Address(RVA = "0x12F4EBC", Offset = "0x12F4EBC", Length = "0x60")]
		[Token(Token = "0x60010A3")]
		private static uint Div96By32(ref Buf12 bufNum, uint den) { }

		[Address(RVA = "0x12F5204", Offset = "0x12F5204", Length = "0xFC")]
		[Token(Token = "0x60010A6")]
		private static uint Div96By64(ref Buf12 bufNum, ulong den) { }

		[Address(RVA = "0x12F4F3C", Offset = "0x12F4F3C", Length = "0x3C")]
		[Token(Token = "0x60010A4")]
		private static bool Div96ByConst(ref ulong high64, ref uint low, uint pow) { }

		[Address(RVA = "0x12F614C", Offset = "0x12F614C", Length = "0x50")]
		[Token(Token = "0x60010AB")]
		private static uint DivByConst(UInt32* result, uint hiRes, out uint quotient, out uint remainder, uint power) { }

		[Address(RVA = "0x12F4D28", Offset = "0x12F4D28", Length = "0x8")]
		[Token(Token = "0x6001096")]
		private uint get_High() { }

		[Address(RVA = "0x12F4D58", Offset = "0x12F4D58", Length = "0xC")]
		[Token(Token = "0x600109C")]
		private bool get_IsNegative() { }

		[Address(RVA = "0x12F4D38", Offset = "0x12F4D38", Length = "0x8")]
		[Token(Token = "0x6001098")]
		private uint get_Low() { }

		[Address(RVA = "0x12F4D64", Offset = "0x12F4D64", Length = "0x8")]
		[Token(Token = "0x600109D")]
		private ulong get_Low64() { }

		[Address(RVA = "0x12F4D48", Offset = "0x12F4D48", Length = "0x8")]
		[Token(Token = "0x600109A")]
		private uint get_Mid() { }

		[Address(RVA = "0x12F4D80", Offset = "0x12F4D80", Length = "0xC")]
		[Token(Token = "0x60010A0")]
		private static uint GetExponent(double d) { }

		[Address(RVA = "0x12F4D74", Offset = "0x12F4D74", Length = "0xC")]
		[Token(Token = "0x600109F")]
		private static uint GetExponent(float f) { }

		[Address(RVA = "0x12F1918", Offset = "0x12F1918", Length = "0x14C")]
		[Token(Token = "0x60010B8")]
		internal static int GetHashCode(in decimal d) { }

		[Address(RVA = "0x12F5428", Offset = "0x12F5428", Length = "0x88")]
		[Token(Token = "0x60010A8")]
		private static uint IncreaseScale(ref Buf12 bufNum, uint power) { }

		[Address(RVA = "0x12F54B0", Offset = "0x12F54B0", Length = "0x78")]
		[Token(Token = "0x60010A9")]
		private static void IncreaseScale64(ref Buf12 bufNum, uint power) { }

		[Address(RVA = "0x12F29AC", Offset = "0x12F29AC", Length = "0x2F4")]
		[Token(Token = "0x60010BA")]
		internal static void InternalRound(ref DecCalc d, uint scale, RoundingMode mode) { }

		[Address(RVA = "0x12F619C", Offset = "0x12F619C", Length = "0x64")]
		[Token(Token = "0x60010AC")]
		private static int LeadingZeroCount(uint value) { }

		[Address(RVA = "0x12F6200", Offset = "0x12F6200", Length = "0x128")]
		[Token(Token = "0x60010AD")]
		private static int OverflowUnscale(ref Buf12 bufQuo, int scale, bool sticky) { }

		[Address(RVA = "0x12F5528", Offset = "0x12F5528", Length = "0xC24")]
		[Token(Token = "0x60010AA")]
		private static int ScaleResult(Buf24* bufRes, uint hiRes, int scale) { }

		[Address(RVA = "0x12F6358", Offset = "0x12F6358", Length = "0x1F0")]
		[Token(Token = "0x60010AE")]
		private static int SearchScale(ref Buf12 bufQuo, int scale) { }

		[Address(RVA = "0x12F4D30", Offset = "0x12F4D30", Length = "0x8")]
		[Token(Token = "0x6001097")]
		private void set_High(uint value) { }

		[Address(RVA = "0x12F4D40", Offset = "0x12F4D40", Length = "0x8")]
		[Token(Token = "0x6001099")]
		private void set_Low(uint value) { }

		[Address(RVA = "0x12F4D6C", Offset = "0x12F4D6C", Length = "0x8")]
		[Token(Token = "0x600109E")]
		private void set_Low64(ulong value) { }

		[Address(RVA = "0x12F4D50", Offset = "0x12F4D50", Length = "0x8")]
		[Token(Token = "0x600109B")]
		private void set_Mid(uint value) { }

		[Address(RVA = "0x12F4D8C", Offset = "0x12F4D8C", Length = "0x8")]
		[Token(Token = "0x60010A1")]
		private static ulong UInt32x32To64(uint a, uint b) { }

		[Address(RVA = "0x12F4D94", Offset = "0x12F4D94", Length = "0x128")]
		[Token(Token = "0x60010A2")]
		private static void UInt64x64To128(ulong a, ulong b, ref DecCalc result) { }

		[Address(RVA = "0x12F4F78", Offset = "0x12F4F78", Length = "0x28C")]
		[Token(Token = "0x60010A5")]
		private static void Unscale(ref uint low, ref ulong high64, ref int scale) { }

		[Address(RVA = "0x12F0B68", Offset = "0x12F0B68", Length = "0x128")]
		[Token(Token = "0x60010B1")]
		internal static int VarDecCmp(in decimal d1, in decimal d2) { }

		[Address(RVA = "0x12F6560", Offset = "0x12F6560", Length = "0x1C4")]
		[Token(Token = "0x60010B2")]
		private static int VarDecCmpSub(in decimal d1, in decimal d2) { }

		[Address(RVA = "0x12F0F00", Offset = "0x12F0F00", Length = "0x850")]
		[Token(Token = "0x60010B9")]
		internal static void VarDecDiv(ref DecCalc d1, ref DecCalc d2) { }

		[Address(RVA = "0x12EF81C", Offset = "0x12EF81C", Length = "0x404")]
		[Token(Token = "0x60010B4")]
		internal static void VarDecFromR4(float input, out DecCalc result) { }

		[Address(RVA = "0x12EFCA8", Offset = "0x12EFCA8", Length = "0x410")]
		[Token(Token = "0x60010B5")]
		internal static void VarDecFromR8(double input, out DecCalc result) { }

		[Address(RVA = "0x12F224C", Offset = "0x12F224C", Length = "0x504")]
		[Token(Token = "0x60010B3")]
		internal static void VarDecMul(ref DecCalc d1, ref DecCalc d2) { }

		[Address(RVA = "0x12F3AE4", Offset = "0x12F3AE4", Length = "0x5C")]
		[Token(Token = "0x60010B6")]
		internal static float VarR4FromDec(in decimal value) { }

		[Address(RVA = "0x12F34A8", Offset = "0x12F34A8", Length = "0x100")]
		[Token(Token = "0x60010B7")]
		internal static double VarR8FromDec(in decimal value) { }

	}

	[DecimalConstant(0, 0, 0, 0, 0)]
	[Token(Token = "0x40008A9")]
	public static readonly decimal Zero; //Field offset: 0x0
	[DecimalConstant(0, 0, 0, 0, 1)]
	[Token(Token = "0x40008AA")]
	public static readonly decimal One; //Field offset: 0x10
	[DecimalConstant(0, 128, 0, 0, 1)]
	[Token(Token = "0x40008AB")]
	public static readonly decimal MinusOne; //Field offset: 0x20
	[DecimalConstant(0, 0, 4294967295, 4294967295, 4294967295)]
	[Token(Token = "0x40008AC")]
	public static readonly decimal MaxValue; //Field offset: 0x30
	[DecimalConstant(0, 128, 4294967295, 4294967295, 4294967295)]
	[Token(Token = "0x40008AD")]
	public static readonly decimal MinValue; //Field offset: 0x40
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008AE")]
	private readonly int flags; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40008AF")]
	private readonly int hi; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008B0")]
	private readonly int lo; //Field offset: 0x8
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008B2")]
	private readonly ulong ulomidLE; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40008B1")]
	private readonly int mid; //Field offset: 0xC

	[Token(Token = "0x17000172")]
	internal uint High
	{
		[Address(RVA = "0x12EF5B8", Offset = "0x12EF5B8", Length = "0x8")]
		[Token(Token = "0x6001033")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000175")]
	internal bool IsNegative
	{
		[Address(RVA = "0x12EF5D0", Offset = "0x12EF5D0", Length = "0xC")]
		[Token(Token = "0x6001036")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x17000173")]
	internal uint Low
	{
		[Address(RVA = "0x12EF5C0", Offset = "0x12EF5C0", Length = "0x8")]
		[Token(Token = "0x6001034")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000177")]
	private ulong Low64
	{
		[Address(RVA = "0x12EF5E4", Offset = "0x12EF5E4", Length = "0x3C")]
		[Token(Token = "0x6001038")]
		private get { } //Length: 60
	}

	[Token(Token = "0x17000174")]
	internal uint Mid
	{
		[Address(RVA = "0x12EF5C8", Offset = "0x12EF5C8", Length = "0x8")]
		[Token(Token = "0x6001035")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000176")]
	internal int Scale
	{
		[Address(RVA = "0x12EF5DC", Offset = "0x12EF5DC", Length = "0x8")]
		[Token(Token = "0x6001037")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x12F4C9C", Offset = "0x12F4C9C", Length = "0x8C")]
	[Token(Token = "0x6001095")]
	private static Decimal() { }

	[Address(RVA = "0x12F020C", Offset = "0x12F020C", Length = "0x90")]
	[Token(Token = "0x6001043")]
	public Decimal(int lo, int mid, int hi, bool isNegative, byte scale) { }

	[Address(RVA = "0x12F00D4", Offset = "0x12F00D4", Length = "0x138")]
	[Token(Token = "0x6001042")]
	public Decimal(Int32[] bits) { }

	[Address(RVA = "0x12EFC20", Offset = "0x12EFC20", Length = "0x88")]
	[Token(Token = "0x6001040")]
	public Decimal(double value) { }

	[Address(RVA = "0x12EF794", Offset = "0x12EF794", Length = "0x88")]
	[Token(Token = "0x600103F")]
	public Decimal(float value) { }

	[Address(RVA = "0x12EF78C", Offset = "0x12EF78C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600103E")]
	public Decimal(ulong value) { }

	[Address(RVA = "0x12EF76C", Offset = "0x12EF76C", Length = "0x20")]
	[Token(Token = "0x600103D")]
	public Decimal(long value) { }

	[Address(RVA = "0x12F0350", Offset = "0x12F0350", Length = "0x10")]
	[Token(Token = "0x6001045")]
	private Decimal(in decimal d, int flags) { }

	[Address(RVA = "0x12EF760", Offset = "0x12EF760", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x600103C")]
	public Decimal(uint value) { }

	[Address(RVA = "0x12EF748", Offset = "0x12EF748", Length = "0x18")]
	[Token(Token = "0x600103B")]
	public Decimal(int value) { }

	[Address(RVA = "0x12F0360", Offset = "0x12F0360", Length = "0x14")]
	[Token(Token = "0x6001046")]
	internal static decimal Abs(ref decimal d) { }

	[Address(RVA = "0x12F0374", Offset = "0x12F0374", Length = "0xB4")]
	[Token(Token = "0x6001047")]
	public static decimal Add(decimal d1, decimal d2) { }

	[Address(RVA = "0x12EF620", Offset = "0x12EF620", Length = "0x4")]
	[Token(Token = "0x6001039")]
	private static DecCalc AsMutable(ref decimal d) { }

	[Address(RVA = "0x12F0AE0", Offset = "0x12F0AE0", Length = "0x88")]
	[Token(Token = "0x6001048")]
	public static int Compare(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F0C90", Offset = "0x12F0C90", Length = "0x130")]
	[Token(Token = "0x6001049")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x12F0DC0", Offset = "0x12F0DC0", Length = "0x90")]
	[Token(Token = "0x600104A")]
	public override int CompareTo(decimal value) { }

	[Address(RVA = "0x12EF624", Offset = "0x12EF624", Length = "0xC8")]
	[Token(Token = "0x600103A")]
	internal static uint DecDivMod1E9(ref decimal value) { }

	[Address(RVA = "0x12F0E50", Offset = "0x12F0E50", Length = "0xB0")]
	[Token(Token = "0x600104B")]
	public static decimal Divide(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F1750", Offset = "0x12F1750", Length = "0xDC")]
	[Token(Token = "0x600104C")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x12F182C", Offset = "0x12F182C", Length = "0x98")]
	[Token(Token = "0x600104D")]
	public override bool Equals(decimal value) { }

	[Address(RVA = "0x12EF5B8", Offset = "0x12EF5B8", Length = "0x8")]
	[Token(Token = "0x6001033")]
	internal uint get_High() { }

	[Address(RVA = "0x12EF5D0", Offset = "0x12EF5D0", Length = "0xC")]
	[Token(Token = "0x6001036")]
	internal bool get_IsNegative() { }

	[Address(RVA = "0x12EF5C0", Offset = "0x12EF5C0", Length = "0x8")]
	[Token(Token = "0x6001034")]
	internal uint get_Low() { }

	[Address(RVA = "0x12EF5E4", Offset = "0x12EF5E4", Length = "0x3C")]
	[Token(Token = "0x6001038")]
	private ulong get_Low64() { }

	[Address(RVA = "0x12EF5C8", Offset = "0x12EF5C8", Length = "0x8")]
	[Token(Token = "0x6001035")]
	internal uint get_Mid() { }

	[Address(RVA = "0x12EF5DC", Offset = "0x12EF5DC", Length = "0x8")]
	[Token(Token = "0x6001037")]
	internal int get_Scale() { }

	[Address(RVA = "0x12F2020", Offset = "0x12F2020", Length = "0x9C")]
	[Token(Token = "0x6001056")]
	public static Int32[] GetBits(decimal d) { }

	[Address(RVA = "0x12F18C4", Offset = "0x12F18C4", Length = "0x54")]
	[Token(Token = "0x600104E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12F468C", Offset = "0x12F468C", Length = "0x8")]
	[Token(Token = "0x6001085")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12F00B8", Offset = "0x12F00B8", Length = "0x1C")]
	[Token(Token = "0x6001041")]
	private static bool IsValid(int flags) { }

	[Address(RVA = "0x12F20BC", Offset = "0x12F20BC", Length = "0x70")]
	[Token(Token = "0x6001057")]
	internal static decimal Max(ref decimal d1, ref decimal d2) { }

	[Address(RVA = "0x12F212C", Offset = "0x12F212C", Length = "0x70")]
	[Token(Token = "0x6001058")]
	internal static decimal Min(ref decimal d1, ref decimal d2) { }

	[Address(RVA = "0x12F219C", Offset = "0x12F219C", Length = "0xB0")]
	[Token(Token = "0x6001059")]
	public static decimal Multiply(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F2750", Offset = "0x12F2750", Length = "0x8")]
	[Token(Token = "0x600105A")]
	public static decimal Negate(decimal d) { }

	[Address(RVA = "0x12F4068", Offset = "0x12F4068", Length = "0xB4")]
	[Token(Token = "0x600107B")]
	public static decimal op_Addition(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F4280", Offset = "0x12F4280", Length = "0xB0")]
	[Token(Token = "0x600107E")]
	public static decimal op_Division(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F4330", Offset = "0x12F4330", Length = "0x90")]
	[Token(Token = "0x600107F")]
	public static bool op_Equality(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F3D74", Offset = "0x12F3D74", Length = "0x44")]
	[Token(Token = "0x6001072")]
	public static decimal op_Explicit(float value) { }

	[Address(RVA = "0x12F3DB8", Offset = "0x12F3DB8", Length = "0x44")]
	[Token(Token = "0x6001073")]
	public static decimal op_Explicit(double value) { }

	[Address(RVA = "0x12F3DFC", Offset = "0x12F3DFC", Length = "0x64")]
	[Token(Token = "0x6001074")]
	public static int op_Explicit(decimal value) { }

	[Address(RVA = "0x12F3EC4", Offset = "0x12F3EC4", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001076")]
	public static ulong op_Explicit(decimal value) { }

	[Address(RVA = "0x12F3E60", Offset = "0x12F3E60", Length = "0x64")]
	[Token(Token = "0x6001075")]
	public static long op_Explicit(decimal value) { }

	[Address(RVA = "0x12F3F8C", Offset = "0x12F3F8C", Length = "0x64")]
	[Token(Token = "0x6001078")]
	public static double op_Explicit(decimal value) { }

	[Address(RVA = "0x12F3F28", Offset = "0x12F3F28", Length = "0x64")]
	[Token(Token = "0x6001077")]
	public static float op_Explicit(decimal value) { }

	[Address(RVA = "0x12F456C", Offset = "0x12F456C", Length = "0x90")]
	[Token(Token = "0x6001083")]
	public static bool op_GreaterThan(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F45FC", Offset = "0x12F45FC", Length = "0x90")]
	[Token(Token = "0x6001084")]
	public static bool op_GreaterThanOrEqual(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F3CE8", Offset = "0x12F3CE8", Length = "0x14")]
	[CLSCompliant(False)]
	[Token(Token = "0x600106A")]
	public static decimal op_Implicit(sbyte value) { }

	[Address(RVA = "0x12F3D68", Offset = "0x12F3D68", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001071")]
	public static decimal op_Implicit(ulong value) { }

	[Address(RVA = "0x12F3D54", Offset = "0x12F3D54", Length = "0x14")]
	[Token(Token = "0x6001070")]
	public static decimal op_Implicit(long value) { }

	[Address(RVA = "0x12F3D44", Offset = "0x12F3D44", Length = "0x10")]
	[CLSCompliant(False)]
	[Token(Token = "0x600106F")]
	public static decimal op_Implicit(uint value) { }

	[Address(RVA = "0x12F3D20", Offset = "0x12F3D20", Length = "0x10")]
	[Token(Token = "0x600106D")]
	public static decimal op_Implicit(char value) { }

	[Address(RVA = "0x12F3D10", Offset = "0x12F3D10", Length = "0x10")]
	[CLSCompliant(False)]
	[Token(Token = "0x600106C")]
	public static decimal op_Implicit(ushort value) { }

	[Address(RVA = "0x12F3CFC", Offset = "0x12F3CFC", Length = "0x14")]
	[Token(Token = "0x600106B")]
	public static decimal op_Implicit(short value) { }

	[Address(RVA = "0x12F3CD8", Offset = "0x12F3CD8", Length = "0x10")]
	[Token(Token = "0x6001069")]
	public static decimal op_Implicit(byte value) { }

	[Address(RVA = "0x12F3D30", Offset = "0x12F3D30", Length = "0x14")]
	[Token(Token = "0x600106E")]
	public static decimal op_Implicit(int value) { }

	[Address(RVA = "0x12F3FF8", Offset = "0x12F3FF8", Length = "0x70")]
	[Token(Token = "0x600107A")]
	public static decimal op_Increment(decimal d) { }

	[Address(RVA = "0x12F43C0", Offset = "0x12F43C0", Length = "0x90")]
	[Token(Token = "0x6001080")]
	public static bool op_Inequality(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F4450", Offset = "0x12F4450", Length = "0x8C")]
	[Token(Token = "0x6001081")]
	public static bool op_LessThan(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F44DC", Offset = "0x12F44DC", Length = "0x90")]
	[Token(Token = "0x6001082")]
	public static bool op_LessThanOrEqual(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F41D0", Offset = "0x12F41D0", Length = "0xB0")]
	[Token(Token = "0x600107D")]
	public static decimal op_Multiply(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F411C", Offset = "0x12F411C", Length = "0xB4")]
	[Token(Token = "0x600107C")]
	public static decimal op_Subtraction(decimal d1, decimal d2) { }

	[Address(RVA = "0x12F3FF0", Offset = "0x12F3FF0", Length = "0x8")]
	[Token(Token = "0x6001079")]
	public static decimal op_UnaryNegation(decimal d) { }

	[Address(RVA = "0x12F1D70", Offset = "0x12F1D70", Length = "0xD4")]
	[Token(Token = "0x6001053")]
	public static decimal Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x12F1E44", Offset = "0x12F1E44", Length = "0xE4")]
	[Token(Token = "0x6001054")]
	public static decimal Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x12F27EC", Offset = "0x12F27EC", Length = "0x1C0")]
	[Token(Token = "0x600105C")]
	private static decimal Round(ref decimal d, int decimals, MidpointRounding mode) { }

	[Address(RVA = "0x12F2758", Offset = "0x12F2758", Length = "0x94")]
	[Token(Token = "0x600105B")]
	public static decimal Round(decimal d, int decimals) { }

	[Address(RVA = "0x12F4694", Offset = "0x12F4694", Length = "0x60")]
	[Token(Token = "0x6001086")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x12F47D8", Offset = "0x12F47D8", Length = "0x60")]
	[Token(Token = "0x6001089")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12F46F4", Offset = "0x12F46F4", Length = "0x84")]
	[Token(Token = "0x6001087")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12F4B44", Offset = "0x12F4B44", Length = "0x84")]
	[Token(Token = "0x6001093")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12F4B38", Offset = "0x12F4B38", Length = "0xC")]
	[Token(Token = "0x6001092")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12F4AD8", Offset = "0x12F4AD8", Length = "0x60")]
	[Token(Token = "0x6001091")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12F4838", Offset = "0x12F4838", Length = "0x60")]
	[Token(Token = "0x600108A")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12F48F8", Offset = "0x12F48F8", Length = "0x60")]
	[Token(Token = "0x600108C")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12F49B8", Offset = "0x12F49B8", Length = "0x60")]
	[Token(Token = "0x600108E")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12F4778", Offset = "0x12F4778", Length = "0x60")]
	[Token(Token = "0x6001088")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12F4A78", Offset = "0x12F4A78", Length = "0x60")]
	[Token(Token = "0x6001090")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x12F4BC8", Offset = "0x12F4BC8", Length = "0xD4")]
	[Token(Token = "0x6001094")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12F4898", Offset = "0x12F4898", Length = "0x60")]
	[Token(Token = "0x600108B")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12F4958", Offset = "0x12F4958", Length = "0x60")]
	[Token(Token = "0x600108D")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12F4A18", Offset = "0x12F4A18", Length = "0x60")]
	[Token(Token = "0x600108F")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12F029C", Offset = "0x12F029C", Length = "0xB4")]
	[Token(Token = "0x6001044")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x12F2CA0", Offset = "0x12F2CA0", Length = "0x178")]
	[Token(Token = "0x600105D")]
	public static byte ToByte(decimal value) { }

	[Address(RVA = "0x12F3428", Offset = "0x12F3428", Length = "0x80")]
	[Token(Token = "0x6001060")]
	public static double ToDouble(decimal d) { }

	[Address(RVA = "0x12F32B0", Offset = "0x12F32B0", Length = "0x178")]
	[Token(Token = "0x600105F")]
	public static short ToInt16(decimal value) { }

	[Address(RVA = "0x12F3118", Offset = "0x12F3118", Length = "0x198")]
	[Token(Token = "0x6001061")]
	public static int ToInt32(decimal d) { }

	[Address(RVA = "0x12F35A8", Offset = "0x12F35A8", Length = "0x1A8")]
	[Token(Token = "0x6001062")]
	public static long ToInt64(decimal d) { }

	[Address(RVA = "0x12F2FA0", Offset = "0x12F2FA0", Length = "0x178")]
	[CLSCompliant(False)]
	[Token(Token = "0x600105E")]
	public static sbyte ToSByte(decimal value) { }

	[Address(RVA = "0x12F3A64", Offset = "0x12F3A64", Length = "0x80")]
	[Token(Token = "0x6001066")]
	public static float ToSingle(decimal d) { }

	[Address(RVA = "0x12F1A64", Offset = "0x12F1A64", Length = "0xAC")]
	[Token(Token = "0x600104F")]
	public virtual string ToString() { }

	[Address(RVA = "0x12F1B10", Offset = "0x12F1B10", Length = "0xBC")]
	[Token(Token = "0x6001050")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12F1BCC", Offset = "0x12F1BCC", Length = "0xD8")]
	[Token(Token = "0x6001051")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x12F3750", Offset = "0x12F3750", Length = "0x178")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001063")]
	public static ushort ToUInt16(decimal value) { }

	[Address(RVA = "0x12F2E18", Offset = "0x12F2E18", Length = "0x188")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001064")]
	public static uint ToUInt32(decimal d) { }

	[Address(RVA = "0x12F38C8", Offset = "0x12F38C8", Length = "0x19C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001065")]
	public static ulong ToUInt64(decimal d) { }

	[Address(RVA = "0x12F3B40", Offset = "0x12F3B40", Length = "0x100")]
	[Token(Token = "0x6001067")]
	public static decimal Truncate(decimal d) { }

	[Address(RVA = "0x12F3C40", Offset = "0x12F3C40", Length = "0x98")]
	[Token(Token = "0x6001068")]
	private static void Truncate(ref decimal d) { }

	[Address(RVA = "0x12F1CA4", Offset = "0x12F1CA4", Length = "0xCC")]
	[Token(Token = "0x6001052")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x12F1F28", Offset = "0x12F1F28", Length = "0xF8")]
	[Token(Token = "0x6001055")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out decimal result) { }

}

