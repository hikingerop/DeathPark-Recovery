namespace System;

[StackTraceHidden]
[Token(Token = "0x2000139")]
internal static class ThrowHelper
{

	[Address(RVA = "0x12B7BE8", Offset = "0x12B7BE8", Length = "0x6C")]
	[Token(Token = "0x6000BCF")]
	private static Exception CreateArgumentException_DestinationTooShort() { }

	[Address(RVA = "0x12B7AA8", Offset = "0x12B7AA8", Length = "0xA4")]
	[Token(Token = "0x6000BCB")]
	private static Exception CreateArgumentNullException(ExceptionArgument argument) { }

	[Address(RVA = "0x12B7D68", Offset = "0x12B7D68", Length = "0xA4")]
	[Token(Token = "0x6000BD5")]
	private static Exception CreateArgumentOutOfRangeException(ExceptionArgument argument) { }

	[Address(RVA = "0x12B7CF0", Offset = "0x12B7CF0", Length = "0x54")]
	[Token(Token = "0x6000BD3")]
	private static Exception CreateArgumentOutOfRangeException() { }

	[Address(RVA = "0x12B7B70", Offset = "0x12B7B70", Length = "0x54")]
	[Token(Token = "0x6000BCD")]
	private static Exception CreateArrayTypeMismatchException() { }

	[Address(RVA = "0x12B7C78", Offset = "0x12B7C78", Length = "0x54")]
	[Token(Token = "0x6000BD1")]
	private static Exception CreateIndexOutOfRangeException() { }

	[Address(RVA = "0x12B7E30", Offset = "0x12B7E30", Length = "0x68")]
	[Token(Token = "0x6000BD7")]
	private static Exception CreateObjectDisposedException_ArrayMemoryPoolBuffer() { }

	[Address(RVA = "0x12B7EBC", Offset = "0x12B7EBC", Length = "0x54")]
	[Token(Token = "0x6000BD9")]
	private static Exception CreateThrowNotSupportedException() { }

	[Address(RVA = "0x12B8994", Offset = "0x12B8994", Length = "0x90")]
	[Token(Token = "0x6000BEB")]
	private static ArgumentException GetAddingDuplicateWithKeyArgumentException(object key) { }

	[Address(RVA = "0x12B8D2C", Offset = "0x12B8D2C", Length = "0xA4")]
	[Token(Token = "0x6000BF4")]
	private static ArgumentException GetArgumentException(ExceptionResource resource) { }

	[Address(RVA = "0x12B83DC", Offset = "0x12B83DC", Length = "0x178")]
	[Token(Token = "0x6000BF7")]
	internal static string GetArgumentName(ExceptionArgument argument) { }

	[Address(RVA = "0x12B8C08", Offset = "0x12B8C08", Length = "0x6C")]
	[Token(Token = "0x6000BF5")]
	private static ArgumentNullException GetArgumentNullException(ExceptionArgument argument) { }

	[Address(RVA = "0x12B885C", Offset = "0x12B885C", Length = "0x7C")]
	[Token(Token = "0x6000BE7")]
	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument, string resource) { }

	[Address(RVA = "0x12B8C74", Offset = "0x12B8C74", Length = "0xB8")]
	[Token(Token = "0x6000BF8")]
	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource) { }

	[Address(RVA = "0x12B8BD8", Offset = "0x12B8BD8", Length = "0x30")]
	[Token(Token = "0x6000BF3")]
	private static Exception GetArraySegmentCtorValidationFailedException(Array array, int offset, int count) { }

	[Address(RVA = "0x12B8B58", Offset = "0x12B8B58", Length = "0x5C")]
	[Token(Token = "0x6000BF1")]
	internal static InvalidOperationException GetInvalidOperationException(string str) { }

	[Address(RVA = "0x12B8A48", Offset = "0x12B8A48", Length = "0x78")]
	[Token(Token = "0x6000BED")]
	private static KeyNotFoundException GetKeyNotFoundException(object key) { }

	[Address(RVA = "0x12B80F8", Offset = "0x12B80F8", Length = "0x280")]
	[Token(Token = "0x6000BFB")]
	internal static string GetResourceName(ExceptionResource resource) { }

	[Address(RVA = "0xF5744C", Offset = "0xF5744C", Length = "0xB8")]
	[Token(Token = "0x6000BF6")]
	internal static void IfNullAndNullsAreIllegalThenThrow(object value, ExceptionArgument argName) { }

	[Address(RVA = "0x12B8A24", Offset = "0x12B8A24", Length = "0x24")]
	[Token(Token = "0x6000BEC")]
	internal static void ThrowAddingDuplicateWithKeyArgumentException(object key) { }

	[Address(RVA = "0x12B80A8", Offset = "0x12B80A8", Length = "0x50")]
	[Token(Token = "0x6000BDC")]
	internal static void ThrowArgumentException(ExceptionResource resource) { }

	[Address(RVA = "0x12B8378", Offset = "0x12B8378", Length = "0x64")]
	[Token(Token = "0x6000BDD")]
	internal static void ThrowArgumentException(ExceptionResource resource, ExceptionArgument argument) { }

	[Address(RVA = "0x12B8948", Offset = "0x12B8948", Length = "0x4C")]
	[Token(Token = "0x6000BEA")]
	internal static void ThrowArgumentException_Argument_InvalidArrayType() { }

	[Address(RVA = "0x12B7BC4", Offset = "0x12B7BC4", Length = "0x24")]
	[Token(Token = "0x6000BCE")]
	internal static void ThrowArgumentException_DestinationTooShort() { }

	[Address(RVA = "0x12A984C", Offset = "0x12A984C", Length = "0x24")]
	[Token(Token = "0x6000BCA")]
	internal static void ThrowArgumentNullException(ExceptionArgument argument) { }

	[Address(RVA = "0x12B88D8", Offset = "0x12B88D8", Length = "0x38")]
	[Token(Token = "0x6000BE8")]
	internal static void ThrowArgumentOutOfRange_IndexException() { }

	[Address(RVA = "0x12B7CCC", Offset = "0x12B7CCC", Length = "0x24")]
	[Token(Token = "0x6000BD2")]
	internal static void ThrowArgumentOutOfRangeException() { }

	[Address(RVA = "0x12B8554", Offset = "0x12B8554", Length = "0x9C")]
	[Token(Token = "0x6000BDE")]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource) { }

	[Address(RVA = "0x12B7D44", Offset = "0x12B7D44", Length = "0x24")]
	[Token(Token = "0x6000BD4")]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument) { }

	[Address(RVA = "0x12B8BB4", Offset = "0x12B8BB4", Length = "0x24")]
	[Token(Token = "0x6000BF2")]
	internal static void ThrowArraySegmentCtorValidationFailedExceptions(Array array, int offset, int count) { }

	[Address(RVA = "0x12B7B4C", Offset = "0x12B7B4C", Length = "0x24")]
	[Token(Token = "0x6000BCC")]
	internal static void ThrowArrayTypeMismatchException() { }

	[Address(RVA = "0x12B8DFC", Offset = "0x12B8DFC", Length = "0x2C")]
	[Token(Token = "0x6000BFA")]
	internal static void ThrowCountArgumentOutOfRange_ArgumentOutOfRange_Count() { }

	[Address(RVA = "0x12B8910", Offset = "0x12B8910", Length = "0x38")]
	[Token(Token = "0x6000BE9")]
	internal static void ThrowIndexArgumentOutOfRange_NeedNonNegNumException() { }

	[Address(RVA = "0x12B7C54", Offset = "0x12B7C54", Length = "0x24")]
	[Token(Token = "0x6000BD0")]
	internal static void ThrowIndexOutOfRangeException() { }

	[Address(RVA = "0x12B85F0", Offset = "0x12B85F0", Length = "0x50")]
	[Token(Token = "0x6000BDF")]
	internal static void ThrowInvalidOperationException(ExceptionResource resource) { }

	[Address(RVA = "0x12B8B28", Offset = "0x12B8B28", Length = "0x30")]
	[Token(Token = "0x6000BF0")]
	internal static void ThrowInvalidOperationException_ConcurrentOperationsNotSupported() { }

	[Address(RVA = "0x12B87C4", Offset = "0x12B87C4", Length = "0x4C")]
	[Token(Token = "0x6000BE5")]
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumEnded() { }

	[Address(RVA = "0x12B86E0", Offset = "0x12B86E0", Length = "0x4C")]
	[Token(Token = "0x6000BE2")]
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion() { }

	[Address(RVA = "0x12B8778", Offset = "0x12B8778", Length = "0x4C")]
	[Token(Token = "0x6000BE4")]
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumNotStarted() { }

	[Address(RVA = "0x12B872C", Offset = "0x12B872C", Length = "0x4C")]
	[Token(Token = "0x6000BE3")]
	internal static void ThrowInvalidOperationException_InvalidOperation_EnumOpCantHappen() { }

	[Address(RVA = "0x12B8810", Offset = "0x12B8810", Length = "0x4C")]
	[Token(Token = "0x6000BE6")]
	internal static void ThrowInvalidOperationException_InvalidOperation_NoValue() { }

	[Address(RVA = "0x12B8AC8", Offset = "0x12B8AC8", Length = "0x60")]
	[Token(Token = "0x6000BEF")]
	internal static void ThrowInvalidTypeWithPointersNotSupported(Type targetType) { }

	[Address(RVA = "0x12B8AC0", Offset = "0x12B8AC0", Length = "0x8")]
	[Token(Token = "0x6000BEE")]
	internal static void ThrowKeyNotFoundException(object key) { }

	[Address(RVA = "0x12B7E98", Offset = "0x12B7E98", Length = "0x24")]
	[Token(Token = "0x6000BD8")]
	internal static void ThrowNotSupportedException() { }

	[Address(RVA = "0x12B8690", Offset = "0x12B8690", Length = "0x50")]
	[Token(Token = "0x6000BE1")]
	internal static void ThrowNotSupportedException(ExceptionResource resource) { }

	[Address(RVA = "0x12B7E0C", Offset = "0x12B7E0C", Length = "0x24")]
	[Token(Token = "0x6000BD6")]
	internal static void ThrowObjectDisposedException_ArrayMemoryPoolBuffer() { }

	[Address(RVA = "0x12B8640", Offset = "0x12B8640", Length = "0x50")]
	[Token(Token = "0x6000BE0")]
	internal static void ThrowSerializationException(ExceptionResource resource) { }

	[Address(RVA = "0x12B8DD0", Offset = "0x12B8DD0", Length = "0x2C")]
	[Token(Token = "0x6000BF9")]
	internal static void ThrowStartIndexArgumentOutOfRange_ArgumentOutOfRange_Index() { }

	[Address(RVA = "0x12B7F10", Offset = "0x12B7F10", Length = "0xCC")]
	[Token(Token = "0x6000BDA")]
	internal static void ThrowWrongKeyTypeArgumentException(object key, Type targetType) { }

	[Address(RVA = "0x12B7FDC", Offset = "0x12B7FDC", Length = "0xCC")]
	[Token(Token = "0x6000BDB")]
	internal static void ThrowWrongValueTypeArgumentException(object value, Type targetType) { }

}

