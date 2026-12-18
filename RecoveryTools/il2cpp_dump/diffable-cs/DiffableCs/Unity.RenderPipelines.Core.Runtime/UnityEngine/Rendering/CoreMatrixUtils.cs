namespace UnityEngine.Rendering;

[Token(Token = "0x20001B3")]
public static class CoreMatrixUtils
{

	[Address(RVA = "0x194A4C8", Offset = "0x194A4C8", Length = "0x5C")]
	[Token(Token = "0x6000CC6")]
	public static void MatrixTimesTranslation(ref Matrix4x4 inOutMatrix, Vector3 translation) { }

	[Address(RVA = "0x194A6EC", Offset = "0x194A6EC", Length = "0xBC")]
	[Token(Token = "0x6000CCA")]
	private static Matrix4x4 MultiplyGenericOrthoMatrix(Matrix4x4 ortho, Matrix4x4 rhs) { }

	[Address(RVA = "0x194A7A8", Offset = "0x194A7A8", Length = "0xF4")]
	[Token(Token = "0x6000CCB")]
	public static Matrix4x4 MultiplyOrthoMatrix(Matrix4x4 ortho, Matrix4x4 rhs, bool centered) { }

	[Address(RVA = "0x194A654", Offset = "0x194A654", Length = "0x98")]
	[Token(Token = "0x6000CC9")]
	private static Matrix4x4 MultiplyOrthoMatrixCentered(Matrix4x4 ortho, Matrix4x4 rhs) { }

	[Address(RVA = "0x194A5AC", Offset = "0x194A5AC", Length = "0xA8")]
	[Token(Token = "0x6000CC8")]
	public static Matrix4x4 MultiplyPerspectiveMatrix(Matrix4x4 perspective, Matrix4x4 rhs) { }

	[Address(RVA = "0x194A89C", Offset = "0x194A89C", Length = "0xBC")]
	[Token(Token = "0x6000CCC")]
	public static Matrix4x4 MultiplyProjectionMatrix(Matrix4x4 projMatrix, Matrix4x4 rhs, bool orthoCentered) { }

	[Address(RVA = "0x194A524", Offset = "0x194A524", Length = "0x88")]
	[Token(Token = "0x6000CC7")]
	public static void TranslationTimesMatrix(ref Matrix4x4 inOutMatrix, Vector3 translation) { }

}

