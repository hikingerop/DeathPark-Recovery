namespace System;

[Token(Token = "0x20000C8")]
public struct HashCode
{
	[Token(Token = "0x4000347")]
	private static readonly uint s_seed; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000348")]
	private uint _v1; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000349")]
	private uint _v2; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400034A")]
	private uint _v3; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400034B")]
	private uint _v4; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400034C")]
	private uint _queue1; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400034D")]
	private uint _queue2; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400034E")]
	private uint _queue3; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400034F")]
	private uint _length; //Field offset: 0x1C

	[Address(RVA = "0x1292B68", Offset = "0x1292B68", Length = "0x60")]
	[Token(Token = "0x6000744")]
	private static HashCode() { }

	[Address(RVA = "0x12925F0", Offset = "0x12925F0", Length = "0x290")]
	[Token(Token = "0x6000740")]
	private void Add(int value) { }

	[Address(RVA = "0xF27830", Offset = "0xF27830", Length = "0x198")]
	[Token(Token = "0x600073F")]
	public void Add(T value) { }

	[Address(RVA = "0xF279C8", Offset = "0xF279C8", Length = "0x200")]
	[Token(Token = "0x6000733")]
	public static int Combine(T1 value1) { }

	[Address(RVA = "0xF27BC8", Offset = "0xF27BC8", Length = "0x330")]
	[Token(Token = "0x6000734")]
	public static int Combine(T1 value1, T2 value2) { }

	[Address(RVA = "0xF27EF8", Offset = "0xF27EF8", Length = "0x614")]
	[Token(Token = "0x6000735")]
	public static int Combine(T1 value1, T2 value2, T3 value3, T4 value4) { }

	[Address(RVA = "0xF2850C", Offset = "0xF2850C", Length = "0x890")]
	[Token(Token = "0x6000736")]
	public static int Combine(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6) { }

	[Address(RVA = "0xF28D9C", Offset = "0xF28D9C", Length = "0xAD4")]
	[Token(Token = "0x6000737")]
	public static int Combine(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7, T8 value8) { }

	[Address(RVA = "0x1292B20", Offset = "0x1292B20", Length = "0x48")]
	[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes.", True)]
	[Token(Token = "0x6000743")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1292308", Offset = "0x1292308", Length = "0x24")]
	[Token(Token = "0x6000732")]
	private static uint GenerateGlobalSeed() { }

	[Address(RVA = "0x1292AB4", Offset = "0x1292AB4", Length = "0x48")]
	[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes. Use ToHashCode to retrieve the computed hash code.", True)]
	[Token(Token = "0x6000742")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1292338", Offset = "0x1292338", Length = "0xB4")]
	[Token(Token = "0x6000739")]
	private static void Initialize(out uint v1, out uint v2, out uint v3, out uint v4) { }

	[Address(RVA = "0x1292564", Offset = "0x1292564", Length = "0x64")]
	[Token(Token = "0x600073D")]
	private static uint MixEmptyState() { }

	[Address(RVA = "0x12925C8", Offset = "0x12925C8", Length = "0x28")]
	[Token(Token = "0x600073E")]
	private static uint MixFinal(uint hash) { }

	[Address(RVA = "0x12924DC", Offset = "0x12924DC", Length = "0x88")]
	[Token(Token = "0x600073C")]
	private static uint MixState(uint v1, uint v2, uint v3, uint v4) { }

	[Address(RVA = "0x1292464", Offset = "0x1292464", Length = "0x78")]
	[Token(Token = "0x600073B")]
	private static uint QueueRound(uint hash, uint queuedValue) { }

	[Address(RVA = "0x129232C", Offset = "0x129232C", Length = "0xC")]
	[Token(Token = "0x6000738")]
	private static uint Rol(uint value, int count) { }

	[Address(RVA = "0x12923EC", Offset = "0x12923EC", Length = "0x78")]
	[Token(Token = "0x600073A")]
	private static uint Round(uint hash, uint input) { }

	[Address(RVA = "0x1292880", Offset = "0x1292880", Length = "0x234")]
	[Token(Token = "0x6000741")]
	public int ToHashCode() { }

}

