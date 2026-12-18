namespace UnityEngine;

[NativeHeader("Runtime/Input/TimeManager.h")]
[StaticAccessor("GetTimeManager()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20001AF")]
public class Time
{

	[Token(Token = "0x170001F6")]
	public static float deltaTime
	{
		[Address(RVA = "0x1A3C584", Offset = "0x1A3C584", Length = "0x28")]
		[Token(Token = "0x6000BD3")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001FA")]
	public static float fixedDeltaTime
	{
		[Address(RVA = "0x1A3C624", Offset = "0x1A3C624", Length = "0x28")]
		[Token(Token = "0x6000BD7")]
		 get { } //Length: 40
		[Address(RVA = "0x1A3C64C", Offset = "0x1A3C64C", Length = "0x38")]
		[Token(Token = "0x6000BD8")]
		 set { } //Length: 56
	}

	[Token(Token = "0x170001F7")]
	public static float fixedTime
	{
		[Address(RVA = "0x1A3C5AC", Offset = "0x1A3C5AC", Length = "0x28")]
		[Token(Token = "0x6000BD4")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001FD")]
	public static int frameCount
	{
		[Address(RVA = "0x1A3C70C", Offset = "0x1A3C70C", Length = "0x28")]
		[Token(Token = "0x6000BDC")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001FB")]
	public static float maximumDeltaTime
	{
		[Address(RVA = "0x1A3C684", Offset = "0x1A3C684", Length = "0x28")]
		[Token(Token = "0x6000BD9")]
		 get { } //Length: 40
	}

	[NativeProperty("Realtime")]
	[Token(Token = "0x170001FF")]
	public static float realtimeSinceStartup
	{
		[Address(RVA = "0x1A39BB4", Offset = "0x1A39BB4", Length = "0x28")]
		[Token(Token = "0x6000BDE")]
		 get { } //Length: 40
	}

	[NativeProperty("Realtime")]
	[Token(Token = "0x17000200")]
	public static double realtimeSinceStartupAsDouble
	{
		[Address(RVA = "0x1A39D8C", Offset = "0x1A39D8C", Length = "0x28")]
		[Token(Token = "0x6000BDF")]
		 get { } //Length: 40
	}

	[NativeProperty("RenderFrameCount")]
	[Token(Token = "0x170001FE")]
	public static int renderedFrameCount
	{
		[Address(RVA = "0x1A3C734", Offset = "0x1A3C734", Length = "0x28")]
		[Token(Token = "0x6000BDD")]
		 get { } //Length: 40
	}

	[NativeProperty("CurTime")]
	[Token(Token = "0x170001F3")]
	public static float time
	{
		[Address(RVA = "0x1A3C4DC", Offset = "0x1A3C4DC", Length = "0x28")]
		[Token(Token = "0x6000BD0")]
		 get { } //Length: 40
	}

	[NativeProperty("CurTime")]
	[Token(Token = "0x170001F4")]
	public static double timeAsDouble
	{
		[Address(RVA = "0x1A39DB4", Offset = "0x1A39DB4", Length = "0x28")]
		[Token(Token = "0x6000BD1")]
		 get { } //Length: 40
	}

	[NativeProperty("CurTimeRational")]
	[Token(Token = "0x170001F5")]
	public static RationalTime timeAsRational
	{
		[Address(RVA = "0x1A3C504", Offset = "0x1A3C504", Length = "0x44")]
		[Token(Token = "0x6000BD2")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170001FC")]
	public static float timeScale
	{
		[Address(RVA = "0x1A3C6AC", Offset = "0x1A3C6AC", Length = "0x28")]
		[Token(Token = "0x6000BDA")]
		 get { } //Length: 40
		[Address(RVA = "0x1A3C6D4", Offset = "0x1A3C6D4", Length = "0x38")]
		[Token(Token = "0x6000BDB")]
		 set { } //Length: 56
	}

	[Token(Token = "0x170001F9")]
	public static float unscaledDeltaTime
	{
		[Address(RVA = "0x1A3C5FC", Offset = "0x1A3C5FC", Length = "0x28")]
		[Token(Token = "0x6000BD6")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001F8")]
	public static float unscaledTime
	{
		[Address(RVA = "0x1A3C5D4", Offset = "0x1A3C5D4", Length = "0x28")]
		[Token(Token = "0x6000BD5")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1A3C584", Offset = "0x1A3C584", Length = "0x28")]
	[Token(Token = "0x6000BD3")]
	public static float get_deltaTime() { }

	[Address(RVA = "0x1A3C624", Offset = "0x1A3C624", Length = "0x28")]
	[Token(Token = "0x6000BD7")]
	public static float get_fixedDeltaTime() { }

	[Address(RVA = "0x1A3C5AC", Offset = "0x1A3C5AC", Length = "0x28")]
	[Token(Token = "0x6000BD4")]
	public static float get_fixedTime() { }

	[Address(RVA = "0x1A3C70C", Offset = "0x1A3C70C", Length = "0x28")]
	[Token(Token = "0x6000BDC")]
	public static int get_frameCount() { }

	[Address(RVA = "0x1A3C684", Offset = "0x1A3C684", Length = "0x28")]
	[Token(Token = "0x6000BD9")]
	public static float get_maximumDeltaTime() { }

	[Address(RVA = "0x1A39BB4", Offset = "0x1A39BB4", Length = "0x28")]
	[Token(Token = "0x6000BDE")]
	public static float get_realtimeSinceStartup() { }

	[Address(RVA = "0x1A39D8C", Offset = "0x1A39D8C", Length = "0x28")]
	[Token(Token = "0x6000BDF")]
	public static double get_realtimeSinceStartupAsDouble() { }

	[Address(RVA = "0x1A3C734", Offset = "0x1A3C734", Length = "0x28")]
	[Token(Token = "0x6000BDD")]
	public static int get_renderedFrameCount() { }

	[Address(RVA = "0x1A3C4DC", Offset = "0x1A3C4DC", Length = "0x28")]
	[Token(Token = "0x6000BD0")]
	public static float get_time() { }

	[Address(RVA = "0x1A39DB4", Offset = "0x1A39DB4", Length = "0x28")]
	[Token(Token = "0x6000BD1")]
	public static double get_timeAsDouble() { }

	[Address(RVA = "0x1A3C504", Offset = "0x1A3C504", Length = "0x44")]
	[Token(Token = "0x6000BD2")]
	public static RationalTime get_timeAsRational() { }

	[Address(RVA = "0x1A3C548", Offset = "0x1A3C548", Length = "0x3C")]
	[Token(Token = "0x6000BE0")]
	private static void get_timeAsRational_Injected(out RationalTime ret) { }

	[Address(RVA = "0x1A3C6AC", Offset = "0x1A3C6AC", Length = "0x28")]
	[Token(Token = "0x6000BDA")]
	public static float get_timeScale() { }

	[Address(RVA = "0x1A3C5FC", Offset = "0x1A3C5FC", Length = "0x28")]
	[Token(Token = "0x6000BD6")]
	public static float get_unscaledDeltaTime() { }

	[Address(RVA = "0x1A3C5D4", Offset = "0x1A3C5D4", Length = "0x28")]
	[Token(Token = "0x6000BD5")]
	public static float get_unscaledTime() { }

	[Address(RVA = "0x1A3C64C", Offset = "0x1A3C64C", Length = "0x38")]
	[Token(Token = "0x6000BD8")]
	public static void set_fixedDeltaTime(float value) { }

	[Address(RVA = "0x1A3C6D4", Offset = "0x1A3C6D4", Length = "0x38")]
	[Token(Token = "0x6000BDB")]
	public static void set_timeScale(float value) { }

}

