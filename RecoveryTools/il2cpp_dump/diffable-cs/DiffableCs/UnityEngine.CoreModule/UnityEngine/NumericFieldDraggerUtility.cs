namespace UnityEngine;

[MovedFrom("UnityEditor")]
[Token(Token = "0x2000133")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
internal class NumericFieldDraggerUtility
{
	[Token(Token = "0x4000564")]
	private static bool s_UseYSign; //Field offset: 0x0

	[Address(RVA = "0x1A28078", Offset = "0x1A28078", Length = "0x24")]
	[Token(Token = "0x600090F")]
	public static float Acceleration(bool shiftPressed, bool altPressed) { }

	[Address(RVA = "0x1A281F4", Offset = "0x1A281F4", Length = "0x94")]
	[Token(Token = "0x6000911")]
	public static double CalculateFloatDragSensitivity(double value) { }

	[Address(RVA = "0x1A28288", Offset = "0x1A28288", Length = "0x90")]
	[Token(Token = "0x6000912")]
	public static double CalculateFloatDragSensitivity(double value, double minValue, double maxValue) { }

	[Address(RVA = "0x1A28318", Offset = "0x1A28318", Length = "0x2C")]
	[Token(Token = "0x6000913")]
	public static long CalculateIntDragSensitivity(long value) { }

	[Address(RVA = "0x1A283C0", Offset = "0x1A283C0", Length = "0x24")]
	[Token(Token = "0x6000914")]
	public static ulong CalculateIntDragSensitivity(ulong value) { }

	[Address(RVA = "0x1A28344", Offset = "0x1A28344", Length = "0x7C")]
	[Token(Token = "0x6000915")]
	public static double CalculateIntDragSensitivity(double value) { }

	[Address(RVA = "0x1A283E4", Offset = "0x1A283E4", Length = "0xA0")]
	[Token(Token = "0x6000916")]
	public static long CalculateIntDragSensitivity(long value, long minValue, long maxValue) { }

	[Address(RVA = "0x1A2809C", Offset = "0x1A2809C", Length = "0x158")]
	[Token(Token = "0x6000910")]
	public static float NiceDelta(Vector2 deviceDelta, float acceleration) { }

}

