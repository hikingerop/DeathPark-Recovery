namespace UnityEngine;

[Token(Token = "0x200018B")]
public static class StackTraceUtility
{
	[Token(Token = "0x40005F1")]
	private static string projectFolder; //Field offset: 0x0

	[Address(RVA = "0x1A35C44", Offset = "0x1A35C44", Length = "0x60")]
	[Token(Token = "0x6000AD0")]
	private static StackTraceUtility() { }

	[Address(RVA = "0x1A3519C", Offset = "0x1A3519C", Length = "0x750")]
	[Token(Token = "0x6000ACF")]
	internal static string ExtractFormattedStackTrace(StackTrace stackFrames) { }

	[Address(RVA = "0x1A35040", Offset = "0x1A35040", Length = "0x15C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000ACD")]
	public static string ExtractStackTrace() { }

	[Address(RVA = "0x1A358EC", Offset = "0x1A358EC", Length = "0x358")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000ACE")]
	internal static void ExtractStringFromExceptionInternal(object exceptiono, out string message, out string stackTrace) { }

	[Address(RVA = "0x1A34F64", Offset = "0x1A34F64", Length = "0xDC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000ACC")]
	internal static void SetProjectFolder(string folder) { }

}

