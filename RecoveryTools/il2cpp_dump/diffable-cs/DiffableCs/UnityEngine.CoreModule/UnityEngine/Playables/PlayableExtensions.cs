namespace UnityEngine.Playables;

[Extension]
[Token(Token = "0x20002B2")]
public static class PlayableExtensions
{

	[Address(RVA = "0xF44820", Offset = "0xF44820", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E0F")]
	public static double GetDuration(U playable) { }

	[Address(RVA = "0xF4492C", Offset = "0xF4492C", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E09")]
	public static PlayableGraph GetGraph(U playable) { }

	[Address(RVA = "0xF44A38", Offset = "0xF44A38", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E17")]
	public static Playable GetInput(U playable, int inputPort) { }

	[Address(RVA = "0xF44B54", Offset = "0xF44B54", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E16")]
	public static int GetInputCount(U playable) { }

	[Address(RVA = "0xF44C60", Offset = "0xF44C60", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E1A")]
	public static float GetInputWeight(U playable, int inputIndex) { }

	[Address(RVA = "0xF44D7C", Offset = "0xF44D7C", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E0A")]
	public static PlayState GetPlayState(U playable) { }

	[Address(RVA = "0xF44E88", Offset = "0xF44E88", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E12")]
	public static double GetPreviousTime(U playable) { }

	[Address(RVA = "0xF44F94", Offset = "0xF44F94", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E11")]
	public static double GetTime(U playable) { }

	[Address(RVA = "0xF450A0", Offset = "0xF450A0", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E1C")]
	internal static DirectorWrapMode GetTimeWrapMode(U playable) { }

	[Address(RVA = "0xF451AC", Offset = "0xF451AC", Length = "0x110")]
	[Extension]
	[Token(Token = "0x6000E13")]
	public static bool IsDone(U playable) { }

	[Address(RVA = "0xF452BC", Offset = "0xF452BC", Length = "0x110")]
	[Extension]
	[Token(Token = "0x6000E08")]
	public static bool IsValid(U playable) { }

	[Address(RVA = "0xF453CC", Offset = "0xF453CC", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E0C")]
	public static void Pause(U playable) { }

	[Address(RVA = "0xF454D8", Offset = "0xF454D8", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000E0B")]
	public static void Play(U playable) { }

	[Address(RVA = "0xF455E4", Offset = "0xF455E4", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E0E")]
	public static void SetDuration(U playable, double value) { }

	[Address(RVA = "0xF45700", Offset = "0xF45700", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E15")]
	public static void SetInputCount(U playable, int value) { }

	[Address(RVA = "0xF4581C", Offset = "0xF4581C", Length = "0x12C")]
	[Extension]
	[Token(Token = "0x6000E18")]
	public static void SetInputWeight(U playable, int inputIndex, float weight) { }

	[Address(RVA = "0xF45948", Offset = "0xF45948", Length = "0x19C")]
	[Extension]
	[Token(Token = "0x6000E19")]
	public static void SetInputWeight(U playable, V input, float weight) { }

	[Address(RVA = "0xF45AE4", Offset = "0xF45AE4", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E14")]
	public static void SetPropagateSetTime(U playable, bool value) { }

	[Address(RVA = "0xF45C00", Offset = "0xF45C00", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E0D")]
	public static void SetSpeed(U playable, double value) { }

	[Address(RVA = "0xF45D1C", Offset = "0xF45D1C", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E10")]
	public static void SetTime(U playable, double value) { }

	[Address(RVA = "0xF45E38", Offset = "0xF45E38", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E1D")]
	internal static void SetTimeWrapMode(U playable, DirectorWrapMode value) { }

	[Address(RVA = "0xF45F54", Offset = "0xF45F54", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000E1B")]
	public static void SetTraversalMode(U playable, PlayableTraversalMode mode) { }

}

