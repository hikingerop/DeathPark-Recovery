namespace UnityEngine.Assertions;

[DebuggerStepThrough]
[Token(Token = "0x20002BC")]
public static class Assert
{
	[Obsolete("Future versions of Unity are expected to always throw exceptions and not have this field.")]
	[Token(Token = "0x400073A")]
	public static bool raiseExceptions; //Field offset: 0x0

	[Address(RVA = "0x1A4C748", Offset = "0x1A4C748", Length = "0x4C")]
	[Token(Token = "0x6000EA8")]
	private static Assert() { }

	[Address(RVA = "0x1A4C6B8", Offset = "0x1A4C6B8", Length = "0x90")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA7")]
	public static void AreEqual(int expected, int actual) { }

	[Address(RVA = "0xF0093C", Offset = "0xF0093C", Length = "0x3F0")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000E9F")]
	public static void AreEqual(T expected, T actual, string message, IEqualityComparer<T> comparer) { }

	[Address(RVA = "0xF007B0", Offset = "0xF007B0", Length = "0x18C")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000E9E")]
	public static void AreEqual(T expected, T actual, string message) { }

	[Address(RVA = "0xF00620", Offset = "0xF00620", Length = "0x190")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000E9D")]
	public static void AreEqual(T expected, T actual) { }

	[Address(RVA = "0x1A4C11C", Offset = "0x1A4C11C", Length = "0xC8")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA0")]
	public static void AreEqual(object expected, object actual, string message) { }

	[Address(RVA = "0x1A4BD20", Offset = "0x1A4BD20", Length = "0x120")]
	[Token(Token = "0x6000E98")]
	private static void Fail(string message, string userMessage) { }

	[Address(RVA = "0x1A4C038", Offset = "0x1A4C038", Length = "0x68")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000E9B")]
	public static void IsFalse(bool condition) { }

	[Address(RVA = "0x1A4C0A0", Offset = "0x1A4C0A0", Length = "0x7C")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000E9C")]
	public static void IsFalse(bool condition, string message) { }

	[Address(RVA = "0xF00D2C", Offset = "0xF00D2C", Length = "0x68")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA4")]
	public static void IsNotNull(T value) { }

	[Address(RVA = "0xF00D94", Offset = "0xF00D94", Length = "0x198")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA5")]
	public static void IsNotNull(T value, string message) { }

	[Address(RVA = "0x1A4C5FC", Offset = "0x1A4C5FC", Length = "0xBC")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA6")]
	public static void IsNotNull(object value, string message) { }

	[Address(RVA = "0xF00F2C", Offset = "0xF00F2C", Length = "0x68")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA1")]
	public static void IsNull(T value) { }

	[Address(RVA = "0xF00F94", Offset = "0xF00F94", Length = "0x198")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA2")]
	public static void IsNull(T value, string message) { }

	[Address(RVA = "0x1A4C3D8", Offset = "0x1A4C3D8", Length = "0xBC")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000EA3")]
	public static void IsNull(object value, string message) { }

	[Address(RVA = "0x1A4BF1C", Offset = "0x1A4BF1C", Length = "0x7C")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000E9A")]
	public static void IsTrue(bool condition, string message) { }

	[Address(RVA = "0x1A4BEB4", Offset = "0x1A4BEB4", Length = "0x68")]
	[Conditional("UNITY_ASSERTIONS")]
	[Token(Token = "0x6000E99")]
	public static void IsTrue(bool condition) { }

}

