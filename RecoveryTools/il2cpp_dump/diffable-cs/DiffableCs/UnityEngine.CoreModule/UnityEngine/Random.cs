namespace UnityEngine;

[NativeHeader("Runtime/Export/Random/Random.bindings.h")]
[Token(Token = "0x2000145")]
public static class Random
{
	[Token(Token = "0x2000146")]
	internal struct State
	{
		[FieldOffset(Offset = "0x0")]
		[SerializeField]
		[Token(Token = "0x4000577")]
		private int s0; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[SerializeField]
		[Token(Token = "0x4000578")]
		private int s1; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[SerializeField]
		[Token(Token = "0x4000579")]
		private int s2; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[SerializeField]
		[Token(Token = "0x400057A")]
		private int s3; //Field offset: 0xC

	}


	[Token(Token = "0x1700019B")]
	public static Vector3 insideUnitSphere
	{
		[Address(RVA = "0x1A2A9CC", Offset = "0x1A2A9CC", Length = "0x4C")]
		[FreeFunction]
		[Token(Token = "0x600096B")]
		 get { } //Length: 76
	}

	[StaticAccessor("GetScriptingRand()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x1700019A")]
	public static State state
	{
		[Address(RVA = "0x1A2A808", Offset = "0x1A2A808", Length = "0x44")]
		[Token(Token = "0x6000966")]
		 get { } //Length: 68
		[Address(RVA = "0x1A2A888", Offset = "0x1A2A888", Length = "0x40")]
		[Token(Token = "0x6000967")]
		 set { } //Length: 64
	}

	[Address(RVA = "0x1A2A9CC", Offset = "0x1A2A9CC", Length = "0x4C")]
	[FreeFunction]
	[Token(Token = "0x600096B")]
	public static Vector3 get_insideUnitSphere() { }

	[Address(RVA = "0x1A2AA18", Offset = "0x1A2AA18", Length = "0x3C")]
	[Token(Token = "0x600096E")]
	private static void get_insideUnitSphere_Injected(out Vector3 ret) { }

	[Address(RVA = "0x1A2A808", Offset = "0x1A2A808", Length = "0x44")]
	[Token(Token = "0x6000966")]
	public static State get_state() { }

	[Address(RVA = "0x1A2A84C", Offset = "0x1A2A84C", Length = "0x3C")]
	[Token(Token = "0x600096C")]
	private static void get_state_Injected(out State ret) { }

	[Address(RVA = "0x1A2A7CC", Offset = "0x1A2A7CC", Length = "0x3C")]
	[NativeMethod("SetSeed")]
	[StaticAccessor("GetScriptingRand()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x6000965")]
	public static void InitState(int seed) { }

	[Address(RVA = "0x1A2A988", Offset = "0x1A2A988", Length = "0x44")]
	[FreeFunction]
	[Token(Token = "0x600096A")]
	private static int RandomRangeInt(int minInclusive, int maxExclusive) { }

	[Address(RVA = "0x1A2A904", Offset = "0x1A2A904", Length = "0x40")]
	[FreeFunction]
	[Token(Token = "0x6000968")]
	public static float Range(float minInclusive, float maxInclusive) { }

	[Address(RVA = "0x1A2A944", Offset = "0x1A2A944", Length = "0x44")]
	[Token(Token = "0x6000969")]
	public static int Range(int minInclusive, int maxExclusive) { }

	[Address(RVA = "0x1A2A888", Offset = "0x1A2A888", Length = "0x40")]
	[Token(Token = "0x6000967")]
	public static void set_state(State value) { }

	[Address(RVA = "0x1A2A8C8", Offset = "0x1A2A8C8", Length = "0x3C")]
	[Token(Token = "0x600096D")]
	private static void set_state_Injected(in State value) { }

}

