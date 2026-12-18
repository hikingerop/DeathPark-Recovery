namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeClass("Matrix4x4f")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[NativeType(Header = "Runtime/Math/Matrix4x4.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000127")]
public struct Matrix4x4 : IEquatable<Matrix4x4>, IFormattable
{
	[Token(Token = "0x4000517")]
	private static readonly Matrix4x4 zeroMatrix; //Field offset: 0x0
	[Token(Token = "0x4000518")]
	private static readonly Matrix4x4 identityMatrix; //Field offset: 0x40
	[FieldOffset(Offset = "0x0")]
	[NativeName("m_Data[0]")]
	[Token(Token = "0x4000507")]
	public float m00; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("m_Data[1]")]
	[Token(Token = "0x4000508")]
	public float m10; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[NativeName("m_Data[2]")]
	[Token(Token = "0x4000509")]
	public float m20; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[NativeName("m_Data[3]")]
	[Token(Token = "0x400050A")]
	public float m30; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[NativeName("m_Data[4]")]
	[Token(Token = "0x400050B")]
	public float m01; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[NativeName("m_Data[5]")]
	[Token(Token = "0x400050C")]
	public float m11; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[NativeName("m_Data[6]")]
	[Token(Token = "0x400050D")]
	public float m21; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[NativeName("m_Data[7]")]
	[Token(Token = "0x400050E")]
	public float m31; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[NativeName("m_Data[8]")]
	[Token(Token = "0x400050F")]
	public float m02; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[NativeName("m_Data[9]")]
	[Token(Token = "0x4000510")]
	public float m12; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[NativeName("m_Data[10]")]
	[Token(Token = "0x4000511")]
	public float m22; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[NativeName("m_Data[11]")]
	[Token(Token = "0x4000512")]
	public float m32; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[NativeName("m_Data[12]")]
	[Token(Token = "0x4000513")]
	public float m03; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[NativeName("m_Data[13]")]
	[Token(Token = "0x4000514")]
	public float m13; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[NativeName("m_Data[14]")]
	[Token(Token = "0x4000515")]
	public float m23; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[NativeName("m_Data[15]")]
	[Token(Token = "0x4000516")]
	public float m33; //Field offset: 0x3C

	[Token(Token = "0x1700016B")]
	public FrustumPlanes decomposeProjection
	{
		[Address(RVA = "0x1A204A4", Offset = "0x1A204A4", Length = "0x74")]
		[Token(Token = "0x60007D6")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000170")]
	public static Matrix4x4 identity
	{
		[Address(RVA = "0x1A21740", Offset = "0x1A21740", Length = "0x58")]
		[Token(Token = "0x60007F5")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700016C")]
	public Matrix4x4 inverse
	{
		[Address(RVA = "0x1A2073C", Offset = "0x1A2073C", Length = "0x88")]
		[Token(Token = "0x60007DA")]
		 get { } //Length: 136
	}

	[Token(Token = "0x1700016E")]
	public float Item
	{
		[Address(RVA = "0x1A20D14", Offset = "0x1A20D14", Length = "0x8")]
		[Token(Token = "0x60007E2")]
		 get { } //Length: 8
		[Address(RVA = "0x1A20E08", Offset = "0x1A20E08", Length = "0x8")]
		[Token(Token = "0x60007E3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700016F")]
	public float Item
	{
		[Address(RVA = "0x1A20D1C", Offset = "0x1A20D1C", Length = "0xEC")]
		[Token(Token = "0x60007E4")]
		 get { } //Length: 236
		[Address(RVA = "0x1A20E10", Offset = "0x1A20E10", Length = "0xEC")]
		[Token(Token = "0x60007E5")]
		 set { } //Length: 236
	}

	[Token(Token = "0x1700016A")]
	public Vector3 lossyScale
	{
		[Address(RVA = "0x1A204A0", Offset = "0x1A204A0", Length = "0x4")]
		[Token(Token = "0x60007D5")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000169")]
	public Quaternion rotation
	{
		[Address(RVA = "0x1A2049C", Offset = "0x1A2049C", Length = "0x4")]
		[Token(Token = "0x60007D4")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700016D")]
	public Matrix4x4 transpose
	{
		[Address(RVA = "0x1A20874", Offset = "0x1A20874", Length = "0x88")]
		[Token(Token = "0x60007DC")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x1A21CB0", Offset = "0x1A21CB0", Length = "0xA0C")]
	[Token(Token = "0x60007F8")]
	private static Matrix4x4() { }

	[Address(RVA = "0x1A20CF8", Offset = "0x1A20CF8", Length = "0x1C")]
	[Token(Token = "0x60007E1")]
	public Matrix4x4(Vector4 column0, Vector4 column1, Vector4 column2, Vector4 column3) { }

	[Address(RVA = "0x1A203F0", Offset = "0x1A203F0", Length = "0x68")]
	[ThreadSafe]
	[Token(Token = "0x60007D3")]
	private FrustumPlanes DecomposeProjection() { }

	[Address(RVA = "0x1A20458", Offset = "0x1A20458", Length = "0x44")]
	[Token(Token = "0x60007FB")]
	private static void DecomposeProjection_Injected(ref Matrix4x4 _unity_self, out FrustumPlanes ret) { }

	[Address(RVA = "0x1A21264", Offset = "0x1A21264", Length = "0x9C")]
	[Token(Token = "0x60007E8")]
	public override bool Equals(Matrix4x4 other) { }

	[Address(RVA = "0x1A2116C", Offset = "0x1A2116C", Length = "0xF8")]
	[Token(Token = "0x60007E7")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A20C48", Offset = "0x1A20C48", Length = "0xB0")]
	[Token(Token = "0x60007E0")]
	public static Matrix4x4 Frustum(FrustumPlanes fp) { }

	[Address(RVA = "0x1A20B18", Offset = "0x1A20B18", Length = "0xAC")]
	[FreeFunction("MatrixScripting::Frustum", IsThreadSafe = True)]
	[Token(Token = "0x60007DF")]
	public static Matrix4x4 Frustum(float left, float right, float bottom, float top, float zNear, float zFar) { }

	[Address(RVA = "0x1A20BC4", Offset = "0x1A20BC4", Length = "0x84")]
	[Token(Token = "0x6000802")]
	private static void Frustum_Injected(float left, float right, float bottom, float top, float zNear, float zFar, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A204A4", Offset = "0x1A204A4", Length = "0x74")]
	[Token(Token = "0x60007D6")]
	public FrustumPlanes get_decomposeProjection() { }

	[Address(RVA = "0x1A21740", Offset = "0x1A21740", Length = "0x58")]
	[Token(Token = "0x60007F5")]
	public static Matrix4x4 get_identity() { }

	[Address(RVA = "0x1A2073C", Offset = "0x1A2073C", Length = "0x88")]
	[Token(Token = "0x60007DA")]
	public Matrix4x4 get_inverse() { }

	[Address(RVA = "0x1A20D14", Offset = "0x1A20D14", Length = "0x8")]
	[Token(Token = "0x60007E2")]
	public float get_Item(int row, int column) { }

	[Address(RVA = "0x1A20D1C", Offset = "0x1A20D1C", Length = "0xEC")]
	[Token(Token = "0x60007E4")]
	public float get_Item(int index) { }

	[Address(RVA = "0x1A204A0", Offset = "0x1A204A0", Length = "0x4")]
	[Token(Token = "0x60007D5")]
	public Vector3 get_lossyScale() { }

	[Address(RVA = "0x1A2049C", Offset = "0x1A2049C", Length = "0x4")]
	[Token(Token = "0x60007D4")]
	public Quaternion get_rotation() { }

	[Address(RVA = "0x1A20874", Offset = "0x1A20874", Length = "0x88")]
	[Token(Token = "0x60007DC")]
	public Matrix4x4 get_transpose() { }

	[Address(RVA = "0x1A2109C", Offset = "0x1A2109C", Length = "0xD0")]
	[Token(Token = "0x60007EB")]
	public Vector4 GetColumn(int index) { }

	[Address(RVA = "0x1A20EFC", Offset = "0x1A20EFC", Length = "0x1A0")]
	[Token(Token = "0x60007E6")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A20350", Offset = "0x1A20350", Length = "0x5C")]
	[ThreadSafe]
	[Token(Token = "0x60007D2")]
	private Vector3 GetLossyScale() { }

	[Address(RVA = "0x1A203AC", Offset = "0x1A203AC", Length = "0x44")]
	[Token(Token = "0x60007FA")]
	private static void GetLossyScale_Injected(ref Matrix4x4 _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1A214A8", Offset = "0x1A214A8", Length = "0xC")]
	[Token(Token = "0x60007ED")]
	public Vector3 GetPosition() { }

	[Address(RVA = "0x1A202B4", Offset = "0x1A202B4", Length = "0x58")]
	[ThreadSafe]
	[Token(Token = "0x60007D1")]
	private Quaternion GetRotation() { }

	[Address(RVA = "0x1A2030C", Offset = "0x1A2030C", Length = "0x44")]
	[Token(Token = "0x60007F9")]
	private static void GetRotation_Injected(ref Matrix4x4 _unity_self, out Quaternion ret) { }

	[Address(RVA = "0x1A213D8", Offset = "0x1A213D8", Length = "0xD0")]
	[Token(Token = "0x60007EC")]
	public Vector4 GetRow(int index) { }

	[Address(RVA = "0x1A2068C", Offset = "0x1A2068C", Length = "0x6C")]
	[FreeFunction("MatrixScripting::Inverse", IsThreadSafe = True)]
	[Token(Token = "0x60007D9")]
	public static Matrix4x4 Inverse(Matrix4x4 m) { }

	[Address(RVA = "0x1A206F8", Offset = "0x1A206F8", Length = "0x44")]
	[Token(Token = "0x60007FE")]
	private static void Inverse_Injected(in Matrix4x4 m, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A20604", Offset = "0x1A20604", Length = "0x44")]
	[FreeFunction("MatrixScripting::Inverse3DAffine", IsThreadSafe = True)]
	[Token(Token = "0x60007D8")]
	public static bool Inverse3DAffine(Matrix4x4 input, ref Matrix4x4 result) { }

	[Address(RVA = "0x1A20648", Offset = "0x1A20648", Length = "0x44")]
	[Token(Token = "0x60007FD")]
	private static bool Inverse3DAffine_Injected(in Matrix4x4 input, ref Matrix4x4 result) { }

	[Address(RVA = "0x1A20A2C", Offset = "0x1A20A2C", Length = "0x90")]
	[FreeFunction("MatrixScripting::LookAt", IsThreadSafe = True)]
	[Token(Token = "0x60007DE")]
	public static Matrix4x4 LookAt(Vector3 from, Vector3 to, Vector3 up) { }

	[Address(RVA = "0x1A20ABC", Offset = "0x1A20ABC", Length = "0x5C")]
	[Token(Token = "0x6000801")]
	private static void LookAt_Injected(in Vector3 from, in Vector3 to, in Vector3 up, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A2151C", Offset = "0x1A2151C", Length = "0x8C")]
	[Token(Token = "0x60007EF")]
	public Vector3 MultiplyPoint(Vector3 point) { }

	[Address(RVA = "0x1A215A8", Offset = "0x1A215A8", Length = "0x58")]
	[Token(Token = "0x60007F0")]
	public Vector3 MultiplyPoint3x4(Vector3 point) { }

	[Address(RVA = "0x1A21600", Offset = "0x1A21600", Length = "0x48")]
	[Token(Token = "0x60007F1")]
	public Vector3 MultiplyVector(Vector3 vector) { }

	[Address(RVA = "0x1A213A4", Offset = "0x1A213A4", Length = "0x34")]
	[Token(Token = "0x60007EA")]
	public static Vector4 op_Multiply(Matrix4x4 lhs, Vector4 vector) { }

	[Address(RVA = "0x1A21300", Offset = "0x1A21300", Length = "0xA4")]
	[Token(Token = "0x60007E9")]
	public static Matrix4x4 op_Multiply(Matrix4x4 lhs, Matrix4x4 rhs) { }

	[Address(RVA = "0x1A208FC", Offset = "0x1A208FC", Length = "0xAC")]
	[FreeFunction("MatrixScripting::Ortho", IsThreadSafe = True)]
	[Token(Token = "0x60007DD")]
	public static Matrix4x4 Ortho(float left, float right, float bottom, float top, float zNear, float zFar) { }

	[Address(RVA = "0x1A209A8", Offset = "0x1A209A8", Length = "0x84")]
	[Token(Token = "0x6000800")]
	private static void Ortho_Injected(float left, float right, float bottom, float top, float zNear, float zFar, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A216A8", Offset = "0x1A216A8", Length = "0x98")]
	[Token(Token = "0x60007F4")]
	public static Matrix4x4 Rotate(Quaternion q) { }

	[Address(RVA = "0x1A21648", Offset = "0x1A21648", Length = "0x2C")]
	[Token(Token = "0x60007F2")]
	public static Matrix4x4 Scale(Vector3 vector) { }

	[Address(RVA = "0x1A20E08", Offset = "0x1A20E08", Length = "0x8")]
	[Token(Token = "0x60007E3")]
	public void set_Item(int row, int column, float value) { }

	[Address(RVA = "0x1A20E10", Offset = "0x1A20E10", Length = "0xEC")]
	[Token(Token = "0x60007E5")]
	public void set_Item(int index, float value) { }

	[Address(RVA = "0x1A214B4", Offset = "0x1A214B4", Length = "0x68")]
	[Token(Token = "0x60007EE")]
	public void SetRow(int index, Vector4 row) { }

	[Address(RVA = "0x1A21798", Offset = "0x1A21798", Length = "0x10")]
	[Token(Token = "0x60007F6")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A217A8", Offset = "0x1A217A8", Length = "0x508")]
	[Token(Token = "0x60007F7")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1A21674", Offset = "0x1A21674", Length = "0x34")]
	[Token(Token = "0x60007F3")]
	public static Matrix4x4 Translate(Vector3 vector) { }

	[Address(RVA = "0x1A207C4", Offset = "0x1A207C4", Length = "0x6C")]
	[FreeFunction("MatrixScripting::Transpose", IsThreadSafe = True)]
	[Token(Token = "0x60007DB")]
	public static Matrix4x4 Transpose(Matrix4x4 m) { }

	[Address(RVA = "0x1A20830", Offset = "0x1A20830", Length = "0x44")]
	[Token(Token = "0x60007FF")]
	private static void Transpose_Injected(in Matrix4x4 m, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A20518", Offset = "0x1A20518", Length = "0x90")]
	[FreeFunction("MatrixScripting::TRS", IsThreadSafe = True)]
	[Token(Token = "0x60007D7")]
	public static Matrix4x4 TRS(Vector3 pos, Quaternion q, Vector3 s) { }

	[Address(RVA = "0x1A205A8", Offset = "0x1A205A8", Length = "0x5C")]
	[Token(Token = "0x60007FC")]
	private static void TRS_Injected(in Vector3 pos, in Quaternion q, in Vector3 s, out Matrix4x4 ret) { }

}

