namespace UnityEngine;

[NativeHeader("Configuration/UnityConfigure.h")]
[NativeHeader("Runtime/Transform/ScriptBindings/TransformScriptBindings.h")]
[NativeHeader("Runtime/Transform/Transform.h")]
[RequiredByNativeCode]
[Token(Token = "0x20001BD")]
public class Transform : Component, IEnumerable
{
	[Token(Token = "0x20001BE")]
	private class Enumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400066E")]
		private Transform outer; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400066F")]
		private int currentIndex; //Field offset: 0x18

		[Token(Token = "0x17000229")]
		public override object Current
		{
			[Address(RVA = "0x1A4163C", Offset = "0x1A4163C", Length = "0x1C")]
			[Token(Token = "0x6000C87")]
			 get { } //Length: 28
		}

		[Address(RVA = "0x1A41528", Offset = "0x1A41528", Length = "0x30")]
		[Token(Token = "0x6000C86")]
		internal Enumerator(Transform outer) { }

		[Address(RVA = "0x1A4163C", Offset = "0x1A4163C", Length = "0x1C")]
		[Token(Token = "0x6000C87")]
		public override object get_Current() { }

		[Address(RVA = "0x1A41658", Offset = "0x1A41658", Length = "0x34")]
		[Token(Token = "0x6000C88")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1A4168C", Offset = "0x1A4168C", Length = "0xC")]
		[Token(Token = "0x6000C89")]
		public override void Reset() { }

	}


	[Token(Token = "0x17000226")]
	public int childCount
	{
		[Address(RVA = "0x1A40E3C", Offset = "0x1A40E3C", Length = "0x74")]
		[NativeMethod("GetChildrenCount")]
		[Token(Token = "0x6000C61")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000219")]
	public Vector3 eulerAngles
	{
		[Address(RVA = "0x1A3F844", Offset = "0x1A3F844", Length = "0x30")]
		[Token(Token = "0x6000C3C")]
		 get { } //Length: 48
		[Address(RVA = "0x1A3F904", Offset = "0x1A3F904", Length = "0x30")]
		[Token(Token = "0x6000C3D")]
		 set { } //Length: 48
	}

	[Token(Token = "0x1700021D")]
	public Vector3 forward
	{
		[Address(RVA = "0x1A3FC34", Offset = "0x1A3FC34", Length = "0x7C")]
		[Token(Token = "0x6000C42")]
		 get { } //Length: 124
	}

	[NativeProperty("HasChangedDeprecated")]
	[Token(Token = "0x17000228")]
	public bool hasChanged
	{
		[Address(RVA = "0x1A41414", Offset = "0x1A41414", Length = "0x74")]
		[Token(Token = "0x6000C67")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700021A")]
	public Vector3 localEulerAngles
	{
		[Address(RVA = "0x1A3F9C0", Offset = "0x1A3F9C0", Length = "0x30")]
		[Token(Token = "0x6000C3E")]
		 get { } //Length: 48
		[Address(RVA = "0x1A3FA80", Offset = "0x1A3FA80", Length = "0x30")]
		[Token(Token = "0x6000C3F")]
		 set { } //Length: 48
	}

	[Token(Token = "0x17000218")]
	public Vector3 localPosition
	{
		[Address(RVA = "0x1A3ECA4", Offset = "0x1A3ECA4", Length = "0x94")]
		[Token(Token = "0x6000C3A")]
		 get { } //Length: 148
		[Address(RVA = "0x1A3ED38", Offset = "0x1A3ED38", Length = "0x8C")]
		[Token(Token = "0x6000C3B")]
		 set { } //Length: 140
	}

	[Token(Token = "0x1700021F")]
	public Quaternion localRotation
	{
		[Address(RVA = "0x1A3F9F0", Offset = "0x1A3F9F0", Length = "0x90")]
		[Token(Token = "0x6000C45")]
		 get { } //Length: 144
		[Address(RVA = "0x1A3FAB0", Offset = "0x1A3FAB0", Length = "0x8C")]
		[Token(Token = "0x6000C46")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000220")]
	public Vector3 localScale
	{
		[Address(RVA = "0x1A3FDC0", Offset = "0x1A3FDC0", Length = "0x94")]
		[Token(Token = "0x6000C47")]
		 get { } //Length: 148
		[Address(RVA = "0x1A3FE98", Offset = "0x1A3FE98", Length = "0x8C")]
		[Token(Token = "0x6000C48")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000224")]
	public Matrix4x4 localToWorldMatrix
	{
		[Address(RVA = "0x1A3F25C", Offset = "0x1A3F25C", Length = "0xA4")]
		[Token(Token = "0x6000C51")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000227")]
	public Vector3 lossyScale
	{
		[Address(RVA = "0x1A41244", Offset = "0x1A41244", Length = "0x94")]
		[NativeMethod("GetWorldScaleLossy")]
		[Token(Token = "0x6000C65")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000221")]
	public Transform parent
	{
		[Address(RVA = "0x1A3F550", Offset = "0x1A3F550", Length = "0x4")]
		[Token(Token = "0x6000C49")]
		 get { } //Length: 4
		[Address(RVA = "0x1A3FF6C", Offset = "0x1A3FF6C", Length = "0xAC")]
		[Token(Token = "0x6000C4A")]
		 set { } //Length: 172
	}

	[Token(Token = "0x17000222")]
	internal Transform parentInternal
	{
		[Address(RVA = "0x1A3FF68", Offset = "0x1A3FF68", Length = "0x4")]
		[Token(Token = "0x6000C4B")]
		internal get { } //Length: 4
		[Address(RVA = "0x1A40018", Offset = "0x1A40018", Length = "0x8")]
		[Token(Token = "0x6000C4C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000217")]
	public Vector3 position
	{
		[Address(RVA = "0x1A3F614", Offset = "0x1A3F614", Length = "0x94")]
		[Token(Token = "0x6000C38")]
		 get { } //Length: 148
		[Address(RVA = "0x1A3F6EC", Offset = "0x1A3F6EC", Length = "0x8C")]
		[Token(Token = "0x6000C39")]
		 set { } //Length: 140
	}

	[Token(Token = "0x1700021B")]
	public Vector3 right
	{
		[Address(RVA = "0x1A3FB3C", Offset = "0x1A3FB3C", Length = "0x7C")]
		[Token(Token = "0x6000C40")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000225")]
	public Transform root
	{
		[Address(RVA = "0x1A40D6C", Offset = "0x1A40D6C", Length = "0x4")]
		[Token(Token = "0x6000C5F")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700021E")]
	public Quaternion rotation
	{
		[Address(RVA = "0x1A3F874", Offset = "0x1A3F874", Length = "0x90")]
		[Token(Token = "0x6000C43")]
		 get { } //Length: 144
		[Address(RVA = "0x1A3F934", Offset = "0x1A3F934", Length = "0x8C")]
		[Token(Token = "0x6000C44")]
		 set { } //Length: 140
	}

	[Token(Token = "0x1700021C")]
	public Vector3 up
	{
		[Address(RVA = "0x1A3FBB8", Offset = "0x1A3FBB8", Length = "0x7C")]
		[Token(Token = "0x6000C41")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000223")]
	public Matrix4x4 worldToLocalMatrix
	{
		[Address(RVA = "0x1A40200", Offset = "0x1A40200", Length = "0xA4")]
		[Token(Token = "0x6000C50")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x1A3F55C", Offset = "0x1A3F55C", Length = "0x8")]
	[Token(Token = "0x6000C37")]
	protected Transform() { }

	[Address(RVA = "0x1A411EC", Offset = "0x1A411EC", Length = "0x58")]
	[Token(Token = "0x6000C64")]
	public Transform Find(string n) { }

	[Address(RVA = "0x1A40F9C", Offset = "0x1A40F9C", Length = "0x1FC")]
	[FreeFunction(HasExplicitThis = True)]
	[Token(Token = "0x6000C63")]
	private Transform FindRelativeTransformWithPath(string path, bool isActiveOnly) { }

	[Address(RVA = "0x1A41198", Offset = "0x1A41198", Length = "0x54")]
	[Token(Token = "0x6000C81")]
	private static IntPtr FindRelativeTransformWithPath_Injected(IntPtr _unity_self, ref ManagedSpanWrapper path, bool isActiveOnly) { }

	[Address(RVA = "0x1A40E3C", Offset = "0x1A40E3C", Length = "0x74")]
	[NativeMethod("GetChildrenCount")]
	[Token(Token = "0x6000C61")]
	public int get_childCount() { }

	[Address(RVA = "0x1A40EB0", Offset = "0x1A40EB0", Length = "0x3C")]
	[Token(Token = "0x6000C7F")]
	private static int get_childCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A3F844", Offset = "0x1A3F844", Length = "0x30")]
	[Token(Token = "0x6000C3C")]
	public Vector3 get_eulerAngles() { }

	[Address(RVA = "0x1A3FC34", Offset = "0x1A3FC34", Length = "0x7C")]
	[Token(Token = "0x6000C42")]
	public Vector3 get_forward() { }

	[Address(RVA = "0x1A41414", Offset = "0x1A41414", Length = "0x74")]
	[Token(Token = "0x6000C67")]
	public bool get_hasChanged() { }

	[Address(RVA = "0x1A41488", Offset = "0x1A41488", Length = "0x3C")]
	[Token(Token = "0x6000C84")]
	private static bool get_hasChanged_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A3F9C0", Offset = "0x1A3F9C0", Length = "0x30")]
	[Token(Token = "0x6000C3E")]
	public Vector3 get_localEulerAngles() { }

	[Address(RVA = "0x1A3ECA4", Offset = "0x1A3ECA4", Length = "0x94")]
	[Token(Token = "0x6000C3A")]
	public Vector3 get_localPosition() { }

	[Address(RVA = "0x1A3F7BC", Offset = "0x1A3F7BC", Length = "0x44")]
	[Token(Token = "0x6000C6C")]
	private static void get_localPosition_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1A3F9F0", Offset = "0x1A3F9F0", Length = "0x90")]
	[Token(Token = "0x6000C45")]
	public Quaternion get_localRotation() { }

	[Address(RVA = "0x1A3FD38", Offset = "0x1A3FD38", Length = "0x44")]
	[Token(Token = "0x6000C70")]
	private static void get_localRotation_Injected(IntPtr _unity_self, out Quaternion ret) { }

	[Address(RVA = "0x1A3FDC0", Offset = "0x1A3FDC0", Length = "0x94")]
	[Token(Token = "0x6000C47")]
	public Vector3 get_localScale() { }

	[Address(RVA = "0x1A3FE54", Offset = "0x1A3FE54", Length = "0x44")]
	[Token(Token = "0x6000C72")]
	private static void get_localScale_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1A3F25C", Offset = "0x1A3F25C", Length = "0xA4")]
	[Token(Token = "0x6000C51")]
	public Matrix4x4 get_localToWorldMatrix() { }

	[Address(RVA = "0x1A402E8", Offset = "0x1A402E8", Length = "0x44")]
	[Token(Token = "0x6000C77")]
	private static void get_localToWorldMatrix_Injected(IntPtr _unity_self, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A41244", Offset = "0x1A41244", Length = "0x94")]
	[NativeMethod("GetWorldScaleLossy")]
	[Token(Token = "0x6000C65")]
	public Vector3 get_lossyScale() { }

	[Address(RVA = "0x1A412D8", Offset = "0x1A412D8", Length = "0x44")]
	[Token(Token = "0x6000C82")]
	private static void get_lossyScale_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1A3F550", Offset = "0x1A3F550", Length = "0x4")]
	[Token(Token = "0x6000C49")]
	public Transform get_parent() { }

	[Address(RVA = "0x1A3FF68", Offset = "0x1A3FF68", Length = "0x4")]
	[Token(Token = "0x6000C4B")]
	internal Transform get_parentInternal() { }

	[Address(RVA = "0x1A3F614", Offset = "0x1A3F614", Length = "0x94")]
	[Token(Token = "0x6000C38")]
	public Vector3 get_position() { }

	[Address(RVA = "0x1A3F6A8", Offset = "0x1A3F6A8", Length = "0x44")]
	[Token(Token = "0x6000C6A")]
	private static void get_position_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1A3FB3C", Offset = "0x1A3FB3C", Length = "0x7C")]
	[Token(Token = "0x6000C40")]
	public Vector3 get_right() { }

	[Address(RVA = "0x1A40D6C", Offset = "0x1A40D6C", Length = "0x4")]
	[Token(Token = "0x6000C5F")]
	public Transform get_root() { }

	[Address(RVA = "0x1A3F874", Offset = "0x1A3F874", Length = "0x90")]
	[Token(Token = "0x6000C43")]
	public Quaternion get_rotation() { }

	[Address(RVA = "0x1A3FCB0", Offset = "0x1A3FCB0", Length = "0x44")]
	[Token(Token = "0x6000C6E")]
	private static void get_rotation_Injected(IntPtr _unity_self, out Quaternion ret) { }

	[Address(RVA = "0x1A3FBB8", Offset = "0x1A3FBB8", Length = "0x7C")]
	[Token(Token = "0x6000C41")]
	public Vector3 get_up() { }

	[Address(RVA = "0x1A40200", Offset = "0x1A40200", Length = "0xA4")]
	[Token(Token = "0x6000C50")]
	public Matrix4x4 get_worldToLocalMatrix() { }

	[Address(RVA = "0x1A402A4", Offset = "0x1A402A4", Length = "0x44")]
	[Token(Token = "0x6000C76")]
	private static void get_worldToLocalMatrix_Injected(IntPtr _unity_self, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A41558", Offset = "0x1A41558", Length = "0xA0")]
	[FreeFunction("GetChild", HasExplicitThis = True)]
	[NativeThrows]
	[Token(Token = "0x6000C69")]
	public Transform GetChild(int index) { }

	[Address(RVA = "0x1A415F8", Offset = "0x1A415F8", Length = "0x44")]
	[Token(Token = "0x6000C85")]
	private static IntPtr GetChild_Injected(IntPtr _unity_self, int index) { }

	[Address(RVA = "0x1A414C4", Offset = "0x1A414C4", Length = "0x64")]
	[Token(Token = "0x6000C68")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1A40020", Offset = "0x1A40020", Length = "0x90")]
	[Token(Token = "0x6000C4D")]
	private Transform GetParent() { }

	[Address(RVA = "0x1A400B8", Offset = "0x1A400B8", Length = "0x3C")]
	[Token(Token = "0x6000C74")]
	private static IntPtr GetParent_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A40D70", Offset = "0x1A40D70", Length = "0x90")]
	[Token(Token = "0x6000C60")]
	private Transform GetRoot() { }

	[Address(RVA = "0x1A40E00", Offset = "0x1A40E00", Length = "0x3C")]
	[Token(Token = "0x6000C7E")]
	private static IntPtr GetRoot_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A408D4", Offset = "0x1A408D4", Length = "0x98")]
	[FreeFunction("Internal_LookAt", HasExplicitThis = True)]
	[Token(Token = "0x6000C5A")]
	private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp) { }

	[Address(RVA = "0x1A409E8", Offset = "0x1A409E8", Length = "0x54")]
	[Token(Token = "0x6000C79")]
	private static void Internal_LookAt_Injected(IntPtr _unity_self, in Vector3 worldPosition, in Vector3 worldUp) { }

	[Address(RVA = "0x1A40A90", Offset = "0x1A40A90", Length = "0xA0")]
	[Token(Token = "0x6000C5C")]
	public Vector3 InverseTransformDirection(Vector3 direction) { }

	[Address(RVA = "0x1A40B30", Offset = "0x1A40B30", Length = "0x54")]
	[Token(Token = "0x6000C7B")]
	private static void InverseTransformDirection_Injected(IntPtr _unity_self, in Vector3 direction, out Vector3 ret) { }

	[Address(RVA = "0x1A40C78", Offset = "0x1A40C78", Length = "0xA0")]
	[Token(Token = "0x6000C5E")]
	public Vector3 InverseTransformPoint(Vector3 position) { }

	[Address(RVA = "0x1A40D18", Offset = "0x1A40D18", Length = "0x54")]
	[Token(Token = "0x6000C7D")]
	private static void InverseTransformPoint_Injected(IntPtr _unity_self, in Vector3 position, out Vector3 ret) { }

	[Address(RVA = "0x1A4131C", Offset = "0x1A4131C", Length = "0xB4")]
	[FreeFunction("Internal_IsChildOrSameTransform", HasExplicitThis = True)]
	[Token(Token = "0x6000C66")]
	public bool IsChildOf(Transform parent) { }

	[Address(RVA = "0x1A413D0", Offset = "0x1A413D0", Length = "0x44")]
	[Token(Token = "0x6000C83")]
	private static bool IsChildOf_Injected(IntPtr _unity_self, IntPtr parent) { }

	[Address(RVA = "0x1A408D0", Offset = "0x1A408D0", Length = "0x4")]
	[Token(Token = "0x6000C58")]
	public void LookAt(Vector3 worldPosition, Vector3 worldUp) { }

	[Address(RVA = "0x1A4096C", Offset = "0x1A4096C", Length = "0x7C")]
	[Token(Token = "0x6000C59")]
	public void LookAt(Vector3 worldPosition) { }

	[Address(RVA = "0x1A407D8", Offset = "0x1A407D8", Length = "0xF8")]
	[Token(Token = "0x6000C57")]
	public void LookAt(Transform target) { }

	[Address(RVA = "0x1A407D0", Offset = "0x1A407D0", Length = "0x8")]
	[Token(Token = "0x6000C56")]
	public void Rotate(float xAngle, float yAngle, float zAngle) { }

	[Address(RVA = "0x1A40548", Offset = "0x1A40548", Length = "0x288")]
	[Token(Token = "0x6000C55")]
	public void Rotate(Vector3 eulers, Space relativeTo) { }

	[Address(RVA = "0x1A3F904", Offset = "0x1A3F904", Length = "0x30")]
	[Token(Token = "0x6000C3D")]
	public void set_eulerAngles(Vector3 value) { }

	[Address(RVA = "0x1A3FA80", Offset = "0x1A3FA80", Length = "0x30")]
	[Token(Token = "0x6000C3F")]
	public void set_localEulerAngles(Vector3 value) { }

	[Address(RVA = "0x1A3ED38", Offset = "0x1A3ED38", Length = "0x8C")]
	[Token(Token = "0x6000C3B")]
	public void set_localPosition(Vector3 value) { }

	[Address(RVA = "0x1A3F800", Offset = "0x1A3F800", Length = "0x44")]
	[Token(Token = "0x6000C6D")]
	private static void set_localPosition_Injected(IntPtr _unity_self, in Vector3 value) { }

	[Address(RVA = "0x1A3FAB0", Offset = "0x1A3FAB0", Length = "0x8C")]
	[Token(Token = "0x6000C46")]
	public void set_localRotation(Quaternion value) { }

	[Address(RVA = "0x1A3FD7C", Offset = "0x1A3FD7C", Length = "0x44")]
	[Token(Token = "0x6000C71")]
	private static void set_localRotation_Injected(IntPtr _unity_self, in Quaternion value) { }

	[Address(RVA = "0x1A3FE98", Offset = "0x1A3FE98", Length = "0x8C")]
	[Token(Token = "0x6000C48")]
	public void set_localScale(Vector3 value) { }

	[Address(RVA = "0x1A3FF24", Offset = "0x1A3FF24", Length = "0x44")]
	[Token(Token = "0x6000C73")]
	private static void set_localScale_Injected(IntPtr _unity_self, in Vector3 value) { }

	[Address(RVA = "0x1A3FF6C", Offset = "0x1A3FF6C", Length = "0xAC")]
	[Token(Token = "0x6000C4A")]
	public void set_parent(Transform value) { }

	[Address(RVA = "0x1A40018", Offset = "0x1A40018", Length = "0x8")]
	[Token(Token = "0x6000C4C")]
	internal void set_parentInternal(Transform value) { }

	[Address(RVA = "0x1A3F6EC", Offset = "0x1A3F6EC", Length = "0x8C")]
	[Token(Token = "0x6000C39")]
	public void set_position(Vector3 value) { }

	[Address(RVA = "0x1A3F778", Offset = "0x1A3F778", Length = "0x44")]
	[Token(Token = "0x6000C6B")]
	private static void set_position_Injected(IntPtr _unity_self, in Vector3 value) { }

	[Address(RVA = "0x1A3F934", Offset = "0x1A3F934", Length = "0x8C")]
	[Token(Token = "0x6000C44")]
	public void set_rotation(Quaternion value) { }

	[Address(RVA = "0x1A3FCF4", Offset = "0x1A3FCF4", Length = "0x44")]
	[Token(Token = "0x6000C6F")]
	private static void set_rotation_Injected(IntPtr _unity_self, in Quaternion value) { }

	[Address(RVA = "0x1A40EEC", Offset = "0x1A40EEC", Length = "0x74")]
	[Token(Token = "0x6000C62")]
	public void SetAsFirstSibling() { }

	[Address(RVA = "0x1A40F60", Offset = "0x1A40F60", Length = "0x3C")]
	[Token(Token = "0x6000C80")]
	private static void SetAsFirstSibling_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A400F4", Offset = "0x1A400F4", Length = "0xB8")]
	[FreeFunction("SetParent", HasExplicitThis = True)]
	[Token(Token = "0x6000C4F")]
	public void SetParent(Transform parent, bool worldPositionStays) { }

	[Address(RVA = "0x1A400B0", Offset = "0x1A400B0", Length = "0x8")]
	[Token(Token = "0x6000C4E")]
	public void SetParent(Transform p) { }

	[Address(RVA = "0x1A401AC", Offset = "0x1A401AC", Length = "0x54")]
	[Token(Token = "0x6000C75")]
	private static void SetParent_Injected(IntPtr _unity_self, IntPtr parent, bool worldPositionStays) { }

	[Address(RVA = "0x1A4032C", Offset = "0x1A4032C", Length = "0x98")]
	[Token(Token = "0x6000C52")]
	public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

	[Address(RVA = "0x1A403C4", Offset = "0x1A403C4", Length = "0x54")]
	[Token(Token = "0x6000C78")]
	private static void SetPositionAndRotation_Injected(IntPtr _unity_self, in Vector3 position, in Quaternion rotation) { }

	[Address(RVA = "0x1A404A0", Offset = "0x1A404A0", Length = "0xA0")]
	[Token(Token = "0x6000C5B")]
	public Vector3 TransformDirection(Vector3 direction) { }

	[Address(RVA = "0x1A40A3C", Offset = "0x1A40A3C", Length = "0x54")]
	[Token(Token = "0x6000C7A")]
	private static void TransformDirection_Injected(IntPtr _unity_self, in Vector3 direction, out Vector3 ret) { }

	[Address(RVA = "0x1A40B84", Offset = "0x1A40B84", Length = "0xA0")]
	[Token(Token = "0x6000C5D")]
	public Vector3 TransformPoint(Vector3 position) { }

	[Address(RVA = "0x1A40C24", Offset = "0x1A40C24", Length = "0x54")]
	[Token(Token = "0x6000C7C")]
	private static void TransformPoint_Injected(IntPtr _unity_self, in Vector3 position, out Vector3 ret) { }

	[Address(RVA = "0x1A40540", Offset = "0x1A40540", Length = "0x8")]
	[Token(Token = "0x6000C54")]
	public void Translate(Vector3 translation) { }

	[Address(RVA = "0x1A40418", Offset = "0x1A40418", Length = "0x88")]
	[Token(Token = "0x6000C53")]
	public void Translate(Vector3 translation, Space relativeTo) { }

}

