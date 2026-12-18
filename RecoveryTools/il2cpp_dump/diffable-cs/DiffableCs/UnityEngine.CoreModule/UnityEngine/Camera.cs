namespace UnityEngine;

[NativeHeader("Runtime/Misc/GameObjectUtility.h")]
[NativeHeader("Runtime/Shaders/Shader.h")]
[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
[NativeHeader("Runtime/Graphics/RenderTexture.h")]
[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
[NativeHeader("Runtime/Camera/RenderManager.h")]
[NativeHeader("Runtime/Camera/Camera.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x2000096")]
[UsedByNativeCode]
public sealed class Camera : Behaviour
{
	[Token(Token = "0x2000099")]
	internal sealed class CameraCallback : MulticastDelegate
	{

		[Address(RVA = "0x19F8E80", Offset = "0x19F8E80", Length = "0x9C")]
		[Token(Token = "0x6000267")]
		public CameraCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19F8F1C", Offset = "0x19F8F1C", Length = "0x14")]
		[Token(Token = "0x6000268")]
		public override void Invoke(Camera cam) { }

	}

	[Token(Token = "0x2000098")]
	internal enum MonoOrStereoscopicEye
	{
		Left = 0,
		Right = 1,
		Mono = 2,
	}

	[Token(Token = "0x2000097")]
	internal enum StereoscopicEye
	{
		Left = 0,
		Right = 1,
	}

	[Token(Token = "0x40001C8")]
	public const float kMinAperture = 0.7; //Field offset: 0x0
	[Token(Token = "0x40001C9")]
	public const float kMaxAperture = 32; //Field offset: 0x0
	[Token(Token = "0x40001CA")]
	public const int kMinBladeCount = 3; //Field offset: 0x0
	[Token(Token = "0x40001CB")]
	public const int kMaxBladeCount = 11; //Field offset: 0x0
	[Token(Token = "0x40001CD")]
	public static CameraCallback onPreCull; //Field offset: 0x0
	[Token(Token = "0x40001CE")]
	public static CameraCallback onPreRender; //Field offset: 0x8
	[Token(Token = "0x40001CF")]
	public static CameraCallback onPostRender; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001CC")]
	internal uint m_NonSerializedVersion; //Field offset: 0x18

	[Token(Token = "0x17000055")]
	public RenderingPath actualRenderingPath
	{
		[Address(RVA = "0x19F5C1C", Offset = "0x19F5C1C", Length = "0x78")]
		[NativeName("CalculateRenderingPath")]
		[Token(Token = "0x60001EB")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000078")]
	public static int allCamerasCount
	{
		[Address(RVA = "0x19F80FC", Offset = "0x19F80FC", Length = "0x28")]
		[Token(Token = "0x6000220")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000058")]
	public bool allowDynamicResolution
	{
		[Address(RVA = "0x19F5F0C", Offset = "0x19F5F0C", Length = "0x78")]
		[Token(Token = "0x60001EF")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000056")]
	public bool allowHDR
	{
		[Address(RVA = "0x19F5CD0", Offset = "0x19F5CD0", Length = "0x78")]
		[Token(Token = "0x60001EC")]
		 get { } //Length: 120
		[Address(RVA = "0x19F5D84", Offset = "0x19F5D84", Length = "0x80")]
		[Token(Token = "0x60001ED")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000057")]
	public bool allowMSAA
	{
		[Address(RVA = "0x19F5E48", Offset = "0x19F5E48", Length = "0x80")]
		[Token(Token = "0x60001EE")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700005D")]
	public float aspect
	{
		[Address(RVA = "0x19F62A0", Offset = "0x19F62A0", Length = "0x78")]
		[Token(Token = "0x60001F4")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000061")]
	public Color backgroundColor
	{
		[Address(RVA = "0x19F6570", Offset = "0x19F6570", Length = "0x90")]
		[Token(Token = "0x60001F8")]
		 set { } //Length: 144
	}

	[Token(Token = "0x1700006D")]
	public Matrix4x4 cameraToWorldMatrix
	{
		[Address(RVA = "0x19F71A8", Offset = "0x19F71A8", Length = "0xA8")]
		[Token(Token = "0x6000208")]
		 get { } //Length: 168
	}

	[Token(Token = "0x17000060")]
	public CameraType cameraType
	{
		[Address(RVA = "0x19F64BC", Offset = "0x19F64BC", Length = "0x78")]
		[Token(Token = "0x60001F7")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000062")]
	public CameraClearFlags clearFlags
	{
		[Address(RVA = "0x19F6644", Offset = "0x19F6644", Length = "0x78")]
		[Token(Token = "0x60001F9")]
		 get { } //Length: 120
		[Address(RVA = "0x19F66F8", Offset = "0x19F66F8", Length = "0x80")]
		[Token(Token = "0x60001FA")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700005E")]
	public int cullingMask
	{
		[Address(RVA = "0x19F6354", Offset = "0x19F6354", Length = "0x78")]
		[Token(Token = "0x60001F5")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000073")]
	public static Camera current
	{
		[Address(RVA = "0x19F7B74", Offset = "0x19F7B74", Length = "0x4")]
		[Token(Token = "0x6000216")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000074")]
	private static Camera currentInternal
	{
		[Address(RVA = "0x19F7B78", Offset = "0x19F7B78", Length = "0x60")]
		[FreeFunction("GetCurrentCameraPPtr")]
		[Token(Token = "0x6000217")]
		private get { } //Length: 96
	}

	[Token(Token = "0x1700005C")]
	public float depth
	{
		[Address(RVA = "0x19F61EC", Offset = "0x19F61EC", Length = "0x78")]
		[Token(Token = "0x60001F3")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000063")]
	public DepthTextureMode depthTextureMode
	{
		[Address(RVA = "0x19F67BC", Offset = "0x19F67BC", Length = "0x78")]
		[Token(Token = "0x60001FB")]
		 get { } //Length: 120
		[Address(RVA = "0x19F6870", Offset = "0x19F6870", Length = "0x80")]
		[Token(Token = "0x60001FC")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700005F")]
	public int eventMask
	{
		[Address(RVA = "0x19F6408", Offset = "0x19F6408", Length = "0x78")]
		[Token(Token = "0x60001F6")]
		 get { } //Length: 120
	}

	[NativeProperty("Far")]
	[Token(Token = "0x17000052")]
	public float farClipPlane
	{
		[Address(RVA = "0x19F5848", Offset = "0x19F5848", Length = "0x78")]
		[Token(Token = "0x60001E6")]
		 get { } //Length: 120
		[Address(RVA = "0x19F58FC", Offset = "0x19F58FC", Length = "0x88")]
		[Token(Token = "0x60001E7")]
		 set { } //Length: 136
	}

	[NativeProperty("VerticalFieldOfView")]
	[Token(Token = "0x17000053")]
	public float fieldOfView
	{
		[Address(RVA = "0x19F59D0", Offset = "0x19F59D0", Length = "0x78")]
		[Token(Token = "0x60001E8")]
		 get { } //Length: 120
		[Address(RVA = "0x19F5A84", Offset = "0x19F5A84", Length = "0x88")]
		[Token(Token = "0x60001E9")]
		 set { } //Length: 136
	}

	[NativeProperty("ForceIntoRT")]
	[Token(Token = "0x17000059")]
	public bool forceIntoRenderTexture
	{
		[Address(RVA = "0x19F5FC0", Offset = "0x19F5FC0", Length = "0x80")]
		[Token(Token = "0x60001F0")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000072")]
	public static Camera main
	{
		[Address(RVA = "0x19F7AEC", Offset = "0x19F7AEC", Length = "0x60")]
		[FreeFunction("FindMainCamera")]
		[Token(Token = "0x6000215")]
		 get { } //Length: 96
	}

	[NativeProperty("Near")]
	[Token(Token = "0x17000051")]
	public float nearClipPlane
	{
		[Address(RVA = "0x19F5794", Offset = "0x19F5794", Length = "0x78")]
		[Token(Token = "0x60001E5")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000070")]
	public Matrix4x4 nonJitteredProjectionMatrix
	{
		[Address(RVA = "0x19F7530", Offset = "0x19F7530", Length = "0x80")]
		[Token(Token = "0x600020C")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700005B")]
	public bool orthographic
	{
		[Address(RVA = "0x19F6138", Offset = "0x19F6138", Length = "0x78")]
		[Token(Token = "0x60001F2")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700005A")]
	public float orthographicSize
	{
		[Address(RVA = "0x19F6084", Offset = "0x19F6084", Length = "0x78")]
		[Token(Token = "0x60001F1")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000068")]
	public int pixelHeight
	{
		[Address(RVA = "0x19F6D10", Offset = "0x19F6D10", Length = "0x78")]
		[FreeFunction("CameraScripting::GetPixelHeight", HasExplicitThis = True)]
		[Token(Token = "0x6000202")]
		 get { } //Length: 120
	}

	[NativeProperty("ScreenViewportRect")]
	[Token(Token = "0x17000066")]
	public Rect pixelRect
	{
		[Address(RVA = "0x19F6B84", Offset = "0x19F6B84", Length = "0x94")]
		[Token(Token = "0x6000200")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000067")]
	public int pixelWidth
	{
		[Address(RVA = "0x19F6C5C", Offset = "0x19F6C5C", Length = "0x78")]
		[FreeFunction("CameraScripting::GetPixelWidth", HasExplicitThis = True)]
		[Token(Token = "0x6000201")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700006F")]
	public Matrix4x4 projectionMatrix
	{
		[Address(RVA = "0x19F7380", Offset = "0x19F7380", Length = "0xA8")]
		[Token(Token = "0x600020A")]
		 get { } //Length: 168
		[Address(RVA = "0x19F746C", Offset = "0x19F746C", Length = "0x80")]
		[Token(Token = "0x600020B")]
		 set { } //Length: 128
	}

	[NativeProperty("NormalizedViewportRect")]
	[Token(Token = "0x17000065")]
	public Rect rect
	{
		[Address(RVA = "0x19F6AAC", Offset = "0x19F6AAC", Length = "0x94")]
		[Token(Token = "0x60001FF")]
		 get { } //Length: 148
	}

	[Token(Token = "0x17000054")]
	public RenderingPath renderingPath
	{
		[Address(RVA = "0x19F5B58", Offset = "0x19F5B58", Length = "0x80")]
		[Token(Token = "0x60001EA")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700006A")]
	public int scaledPixelHeight
	{
		[Address(RVA = "0x19F6E78", Offset = "0x19F6E78", Length = "0x78")]
		[FreeFunction("CameraScripting::GetScaledPixelHeight", HasExplicitThis = True)]
		[Token(Token = "0x6000204")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000069")]
	public int scaledPixelWidth
	{
		[Address(RVA = "0x19F6DC4", Offset = "0x19F6DC4", Length = "0x78")]
		[FreeFunction("CameraScripting::GetScaledPixelWidth", HasExplicitThis = True)]
		[Token(Token = "0x6000203")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000077")]
	public MonoOrStereoscopicEye stereoActiveEye
	{
		[Address(RVA = "0x19F7CB8", Offset = "0x19F7CB8", Length = "0x78")]
		[FreeFunction("CameraScripting::GetStereoActiveEye", HasExplicitThis = True)]
		[Token(Token = "0x600021A")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000075")]
	public StereoTargetEyeMask stereoTargetEye
	{
		[Address(RVA = "0x19F7C00", Offset = "0x19F7C00", Length = "0x4")]
		[Token(Token = "0x6000218")]
		 get { } //Length: 4
	}

	[NativeProperty("StereoTargetEye")]
	[Token(Token = "0x17000076")]
	internal StereoTargetEyeMask stereoTargetEyeInternal
	{
		[Address(RVA = "0x19F7C04", Offset = "0x19F7C04", Length = "0x78")]
		[Token(Token = "0x6000219")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x1700006C")]
	public int targetDisplay
	{
		[Address(RVA = "0x19F70F4", Offset = "0x19F70F4", Length = "0x78")]
		[Token(Token = "0x6000207")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700006B")]
	public RenderTexture targetTexture
	{
		[Address(RVA = "0x19F6F2C", Offset = "0x19F6F2C", Length = "0x94")]
		[Token(Token = "0x6000205")]
		 get { } //Length: 148
		[Address(RVA = "0x19F6FFC", Offset = "0x19F6FFC", Length = "0xB4")]
		[Token(Token = "0x6000206")]
		 set { } //Length: 180
	}

	[NativeProperty("UseJitteredProjectionMatrixForTransparent")]
	[Token(Token = "0x17000071")]
	public bool useJitteredProjectionMatrixForTransparentRendering
	{
		[Address(RVA = "0x19F75F4", Offset = "0x19F75F4", Length = "0x80")]
		[Token(Token = "0x600020D")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000064")]
	public bool usePhysicalProperties
	{
		[Address(RVA = "0x19F6934", Offset = "0x19F6934", Length = "0x78")]
		[Token(Token = "0x60001FD")]
		 get { } //Length: 120
		[Address(RVA = "0x19F69E8", Offset = "0x19F69E8", Length = "0x80")]
		[Token(Token = "0x60001FE")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700006E")]
	public Matrix4x4 worldToCameraMatrix
	{
		[Address(RVA = "0x19F7294", Offset = "0x19F7294", Length = "0xA8")]
		[Token(Token = "0x6000209")]
		 get { } //Length: 168
	}

	[Address(RVA = "0x19F578C", Offset = "0x19F578C", Length = "0x8")]
	[Token(Token = "0x60001E4")]
	public Camera() { }

	[Address(RVA = "0x19F8830", Offset = "0x19F8830", Length = "0x1F4")]
	[Token(Token = "0x6000227")]
	public void AddCommandBuffer(CameraEvent evt, CommandBuffer buffer) { }

	[Address(RVA = "0x19F85B8", Offset = "0x19F85B8", Length = "0xE8")]
	[NativeName("AddCommandBuffer")]
	[Token(Token = "0x6000225")]
	private void AddCommandBufferImpl(CameraEvent evt, CommandBuffer buffer) { }

	[Address(RVA = "0x19F86A0", Offset = "0x19F86A0", Length = "0x54")]
	[Token(Token = "0x6000265")]
	private static void AddCommandBufferImpl_Injected(IntPtr _unity_self, CameraEvent evt, IntPtr buffer) { }

	[Address(RVA = "0x19F8E64", Offset = "0x19F8E64", Length = "0x1C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600022C")]
	private static void BumpNonSerializedVersion(Camera cam) { }

	[Address(RVA = "0x19F84C0", Offset = "0x19F84C0", Length = "0xB4")]
	[FreeFunction("CameraScripting::CopyFrom", HasExplicitThis = True)]
	[Token(Token = "0x6000224")]
	public void CopyFrom(Camera other) { }

	[Address(RVA = "0x19F8574", Offset = "0x19F8574", Length = "0x44")]
	[Token(Token = "0x6000264")]
	private static void CopyFrom_Injected(IntPtr _unity_self, IntPtr other) { }

	[Address(RVA = "0x19F7E78", Offset = "0x19F7E78", Length = "0x80")]
	[Token(Token = "0x600021C")]
	public void CopyStereoDeviceProjectionMatrixToNonJittered(StereoscopicEye eye) { }

	[Address(RVA = "0x19F7EF8", Offset = "0x19F7EF8", Length = "0x44")]
	[Token(Token = "0x600025F")]
	private static void CopyStereoDeviceProjectionMatrixToNonJittered_Injected(IntPtr _unity_self, StereoscopicEye eye) { }

	[Address(RVA = "0x19F8DF8", Offset = "0x19F8DF8", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600022B")]
	private static void FireOnPostRender(Camera cam) { }

	[Address(RVA = "0x19F8D20", Offset = "0x19F8D20", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000229")]
	private static void FireOnPreCull(Camera cam) { }

	[Address(RVA = "0x19F8D8C", Offset = "0x19F8D8C", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600022A")]
	private static void FireOnPreRender(Camera cam) { }

	[Address(RVA = "0x19F5C1C", Offset = "0x19F5C1C", Length = "0x78")]
	[NativeName("CalculateRenderingPath")]
	[Token(Token = "0x60001EB")]
	public RenderingPath get_actualRenderingPath() { }

	[Address(RVA = "0x19F5C94", Offset = "0x19F5C94", Length = "0x3C")]
	[Token(Token = "0x6000233")]
	private static RenderingPath get_actualRenderingPath_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F80FC", Offset = "0x19F80FC", Length = "0x28")]
	[Token(Token = "0x6000220")]
	public static int get_allCamerasCount() { }

	[Address(RVA = "0x19F5F0C", Offset = "0x19F5F0C", Length = "0x78")]
	[Token(Token = "0x60001EF")]
	public bool get_allowDynamicResolution() { }

	[Address(RVA = "0x19F5F84", Offset = "0x19F5F84", Length = "0x3C")]
	[Token(Token = "0x6000237")]
	private static bool get_allowDynamicResolution_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F5CD0", Offset = "0x19F5CD0", Length = "0x78")]
	[Token(Token = "0x60001EC")]
	public bool get_allowHDR() { }

	[Address(RVA = "0x19F5D48", Offset = "0x19F5D48", Length = "0x3C")]
	[Token(Token = "0x6000234")]
	private static bool get_allowHDR_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F62A0", Offset = "0x19F62A0", Length = "0x78")]
	[Token(Token = "0x60001F4")]
	public float get_aspect() { }

	[Address(RVA = "0x19F6318", Offset = "0x19F6318", Length = "0x3C")]
	[Token(Token = "0x600023C")]
	private static float get_aspect_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F71A8", Offset = "0x19F71A8", Length = "0xA8")]
	[Token(Token = "0x6000208")]
	public Matrix4x4 get_cameraToWorldMatrix() { }

	[Address(RVA = "0x19F7250", Offset = "0x19F7250", Length = "0x44")]
	[Token(Token = "0x6000250")]
	private static void get_cameraToWorldMatrix_Injected(IntPtr _unity_self, out Matrix4x4 ret) { }

	[Address(RVA = "0x19F64BC", Offset = "0x19F64BC", Length = "0x78")]
	[Token(Token = "0x60001F7")]
	public CameraType get_cameraType() { }

	[Address(RVA = "0x19F6534", Offset = "0x19F6534", Length = "0x3C")]
	[Token(Token = "0x600023F")]
	private static CameraType get_cameraType_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6644", Offset = "0x19F6644", Length = "0x78")]
	[Token(Token = "0x60001F9")]
	public CameraClearFlags get_clearFlags() { }

	[Address(RVA = "0x19F66BC", Offset = "0x19F66BC", Length = "0x3C")]
	[Token(Token = "0x6000241")]
	private static CameraClearFlags get_clearFlags_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6354", Offset = "0x19F6354", Length = "0x78")]
	[Token(Token = "0x60001F5")]
	public int get_cullingMask() { }

	[Address(RVA = "0x19F63CC", Offset = "0x19F63CC", Length = "0x3C")]
	[Token(Token = "0x600023D")]
	private static int get_cullingMask_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F7B74", Offset = "0x19F7B74", Length = "0x4")]
	[Token(Token = "0x6000216")]
	public static Camera get_current() { }

	[Address(RVA = "0x19F7B78", Offset = "0x19F7B78", Length = "0x60")]
	[FreeFunction("GetCurrentCameraPPtr")]
	[Token(Token = "0x6000217")]
	private static Camera get_currentInternal() { }

	[Address(RVA = "0x19F7BD8", Offset = "0x19F7BD8", Length = "0x28")]
	[Token(Token = "0x600025B")]
	private static IntPtr get_currentInternal_Injected() { }

	[Address(RVA = "0x19F61EC", Offset = "0x19F61EC", Length = "0x78")]
	[Token(Token = "0x60001F3")]
	public float get_depth() { }

	[Address(RVA = "0x19F6264", Offset = "0x19F6264", Length = "0x3C")]
	[Token(Token = "0x600023B")]
	private static float get_depth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F67BC", Offset = "0x19F67BC", Length = "0x78")]
	[Token(Token = "0x60001FB")]
	public DepthTextureMode get_depthTextureMode() { }

	[Address(RVA = "0x19F6834", Offset = "0x19F6834", Length = "0x3C")]
	[Token(Token = "0x6000243")]
	private static DepthTextureMode get_depthTextureMode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6408", Offset = "0x19F6408", Length = "0x78")]
	[Token(Token = "0x60001F6")]
	public int get_eventMask() { }

	[Address(RVA = "0x19F6480", Offset = "0x19F6480", Length = "0x3C")]
	[Token(Token = "0x600023E")]
	private static int get_eventMask_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F5848", Offset = "0x19F5848", Length = "0x78")]
	[Token(Token = "0x60001E6")]
	public float get_farClipPlane() { }

	[Address(RVA = "0x19F58C0", Offset = "0x19F58C0", Length = "0x3C")]
	[Token(Token = "0x600022E")]
	private static float get_farClipPlane_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F59D0", Offset = "0x19F59D0", Length = "0x78")]
	[Token(Token = "0x60001E8")]
	public float get_fieldOfView() { }

	[Address(RVA = "0x19F5A48", Offset = "0x19F5A48", Length = "0x3C")]
	[Token(Token = "0x6000230")]
	private static float get_fieldOfView_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F7AEC", Offset = "0x19F7AEC", Length = "0x60")]
	[FreeFunction("FindMainCamera")]
	[Token(Token = "0x6000215")]
	public static Camera get_main() { }

	[Address(RVA = "0x19F7B4C", Offset = "0x19F7B4C", Length = "0x28")]
	[Token(Token = "0x600025A")]
	private static IntPtr get_main_Injected() { }

	[Address(RVA = "0x19F5794", Offset = "0x19F5794", Length = "0x78")]
	[Token(Token = "0x60001E5")]
	public float get_nearClipPlane() { }

	[Address(RVA = "0x19F580C", Offset = "0x19F580C", Length = "0x3C")]
	[Token(Token = "0x600022D")]
	private static float get_nearClipPlane_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6138", Offset = "0x19F6138", Length = "0x78")]
	[Token(Token = "0x60001F2")]
	public bool get_orthographic() { }

	[Address(RVA = "0x19F61B0", Offset = "0x19F61B0", Length = "0x3C")]
	[Token(Token = "0x600023A")]
	private static bool get_orthographic_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6084", Offset = "0x19F6084", Length = "0x78")]
	[Token(Token = "0x60001F1")]
	public float get_orthographicSize() { }

	[Address(RVA = "0x19F60FC", Offset = "0x19F60FC", Length = "0x3C")]
	[Token(Token = "0x6000239")]
	private static float get_orthographicSize_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6D10", Offset = "0x19F6D10", Length = "0x78")]
	[FreeFunction("CameraScripting::GetPixelHeight", HasExplicitThis = True)]
	[Token(Token = "0x6000202")]
	public int get_pixelHeight() { }

	[Address(RVA = "0x19F6D88", Offset = "0x19F6D88", Length = "0x3C")]
	[Token(Token = "0x600024A")]
	private static int get_pixelHeight_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6B84", Offset = "0x19F6B84", Length = "0x94")]
	[Token(Token = "0x6000200")]
	public Rect get_pixelRect() { }

	[Address(RVA = "0x19F6C18", Offset = "0x19F6C18", Length = "0x44")]
	[Token(Token = "0x6000248")]
	private static void get_pixelRect_Injected(IntPtr _unity_self, out Rect ret) { }

	[Address(RVA = "0x19F6C5C", Offset = "0x19F6C5C", Length = "0x78")]
	[FreeFunction("CameraScripting::GetPixelWidth", HasExplicitThis = True)]
	[Token(Token = "0x6000201")]
	public int get_pixelWidth() { }

	[Address(RVA = "0x19F6CD4", Offset = "0x19F6CD4", Length = "0x3C")]
	[Token(Token = "0x6000249")]
	private static int get_pixelWidth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F7380", Offset = "0x19F7380", Length = "0xA8")]
	[Token(Token = "0x600020A")]
	public Matrix4x4 get_projectionMatrix() { }

	[Address(RVA = "0x19F7428", Offset = "0x19F7428", Length = "0x44")]
	[Token(Token = "0x6000252")]
	private static void get_projectionMatrix_Injected(IntPtr _unity_self, out Matrix4x4 ret) { }

	[Address(RVA = "0x19F6AAC", Offset = "0x19F6AAC", Length = "0x94")]
	[Token(Token = "0x60001FF")]
	public Rect get_rect() { }

	[Address(RVA = "0x19F6B40", Offset = "0x19F6B40", Length = "0x44")]
	[Token(Token = "0x6000247")]
	private static void get_rect_Injected(IntPtr _unity_self, out Rect ret) { }

	[Address(RVA = "0x19F6E78", Offset = "0x19F6E78", Length = "0x78")]
	[FreeFunction("CameraScripting::GetScaledPixelHeight", HasExplicitThis = True)]
	[Token(Token = "0x6000204")]
	public int get_scaledPixelHeight() { }

	[Address(RVA = "0x19F6EF0", Offset = "0x19F6EF0", Length = "0x3C")]
	[Token(Token = "0x600024C")]
	private static int get_scaledPixelHeight_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6DC4", Offset = "0x19F6DC4", Length = "0x78")]
	[FreeFunction("CameraScripting::GetScaledPixelWidth", HasExplicitThis = True)]
	[Token(Token = "0x6000203")]
	public int get_scaledPixelWidth() { }

	[Address(RVA = "0x19F6E3C", Offset = "0x19F6E3C", Length = "0x3C")]
	[Token(Token = "0x600024B")]
	private static int get_scaledPixelWidth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F7CB8", Offset = "0x19F7CB8", Length = "0x78")]
	[FreeFunction("CameraScripting::GetStereoActiveEye", HasExplicitThis = True)]
	[Token(Token = "0x600021A")]
	public MonoOrStereoscopicEye get_stereoActiveEye() { }

	[Address(RVA = "0x19F7D30", Offset = "0x19F7D30", Length = "0x3C")]
	[Token(Token = "0x600025D")]
	private static MonoOrStereoscopicEye get_stereoActiveEye_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F7C00", Offset = "0x19F7C00", Length = "0x4")]
	[Token(Token = "0x6000218")]
	public StereoTargetEyeMask get_stereoTargetEye() { }

	[Address(RVA = "0x19F7C04", Offset = "0x19F7C04", Length = "0x78")]
	[Token(Token = "0x6000219")]
	internal StereoTargetEyeMask get_stereoTargetEyeInternal() { }

	[Address(RVA = "0x19F7C7C", Offset = "0x19F7C7C", Length = "0x3C")]
	[Token(Token = "0x600025C")]
	private static StereoTargetEyeMask get_stereoTargetEyeInternal_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F70F4", Offset = "0x19F70F4", Length = "0x78")]
	[Token(Token = "0x6000207")]
	public int get_targetDisplay() { }

	[Address(RVA = "0x19F716C", Offset = "0x19F716C", Length = "0x3C")]
	[Token(Token = "0x600024F")]
	private static int get_targetDisplay_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6F2C", Offset = "0x19F6F2C", Length = "0x94")]
	[Token(Token = "0x6000205")]
	public RenderTexture get_targetTexture() { }

	[Address(RVA = "0x19F6FC0", Offset = "0x19F6FC0", Length = "0x3C")]
	[Token(Token = "0x600024D")]
	private static IntPtr get_targetTexture_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F6934", Offset = "0x19F6934", Length = "0x78")]
	[Token(Token = "0x60001FD")]
	public bool get_usePhysicalProperties() { }

	[Address(RVA = "0x19F69AC", Offset = "0x19F69AC", Length = "0x3C")]
	[Token(Token = "0x6000245")]
	private static bool get_usePhysicalProperties_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F7294", Offset = "0x19F7294", Length = "0xA8")]
	[Token(Token = "0x6000209")]
	public Matrix4x4 get_worldToCameraMatrix() { }

	[Address(RVA = "0x19F733C", Offset = "0x19F733C", Length = "0x44")]
	[Token(Token = "0x6000251")]
	private static void get_worldToCameraMatrix_Injected(IntPtr _unity_self, out Matrix4x4 ret) { }

	[Address(RVA = "0x19F8124", Offset = "0x19F8124", Length = "0xB4")]
	[Token(Token = "0x6000221")]
	public static int GetAllCameras(Camera[] cameras) { }

	[Address(RVA = "0x19F8020", Offset = "0x19F8020", Length = "0x28")]
	[FreeFunction("CameraScripting::GetAllCamerasCount")]
	[Token(Token = "0x600021E")]
	private static int GetAllCamerasCount() { }

	[Address(RVA = "0x19F8048", Offset = "0x19F8048", Length = "0x78")]
	[FreeFunction("CameraScripting::GetAllCameras")]
	[Token(Token = "0x600021F")]
	private static int GetAllCamerasImpl(out Camera[] cam) { }

	[Address(RVA = "0x19F80C0", Offset = "0x19F80C0", Length = "0x3C")]
	[Token(Token = "0x6000261")]
	private static int GetAllCamerasImpl_Injected(out Camera[] cam) { }

	[Address(RVA = "0x19F7D6C", Offset = "0x19F7D6C", Length = "0xB8")]
	[Token(Token = "0x600021B")]
	public Matrix4x4 GetStereoNonJitteredProjectionMatrix(StereoscopicEye eye) { }

	[Address(RVA = "0x19F7E24", Offset = "0x19F7E24", Length = "0x54")]
	[Token(Token = "0x600025E")]
	private static void GetStereoNonJitteredProjectionMatrix_Injected(IntPtr _unity_self, StereoscopicEye eye, out Matrix4x4 ret) { }

	[Address(RVA = "0x19F8B2C", Offset = "0x19F8B2C", Length = "0x1F4")]
	[Token(Token = "0x6000228")]
	public void RemoveCommandBuffer(CameraEvent evt, CommandBuffer buffer) { }

	[Address(RVA = "0x19F86F4", Offset = "0x19F86F4", Length = "0xE8")]
	[NativeName("RemoveCommandBuffer")]
	[Token(Token = "0x6000226")]
	private void RemoveCommandBufferImpl(CameraEvent evt, CommandBuffer buffer) { }

	[Address(RVA = "0x19F87DC", Offset = "0x19F87DC", Length = "0x54")]
	[Token(Token = "0x6000266")]
	private static void RemoveCommandBufferImpl_Injected(IntPtr _unity_self, CameraEvent evt, IntPtr buffer) { }

	[Address(RVA = "0x19F81D8", Offset = "0x19F81D8", Length = "0x1DC")]
	[FreeFunction("CameraScripting::RenderWithShader", HasExplicitThis = True)]
	[Token(Token = "0x6000222")]
	public void RenderWithShader(Shader shader, string replacementTag) { }

	[Address(RVA = "0x19F83B4", Offset = "0x19F83B4", Length = "0x54")]
	[Token(Token = "0x6000262")]
	private static void RenderWithShader_Injected(IntPtr _unity_self, IntPtr shader, ref ManagedSpanWrapper replacementTag) { }

	[Address(RVA = "0x19F76B8", Offset = "0x19F76B8", Length = "0x78")]
	[Token(Token = "0x600020E")]
	public void ResetProjectionMatrix() { }

	[Address(RVA = "0x19F7730", Offset = "0x19F7730", Length = "0x3C")]
	[Token(Token = "0x6000256")]
	private static void ResetProjectionMatrix_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19F7974", Offset = "0x19F7974", Length = "0xB8")]
	[Token(Token = "0x6000212")]
	private Ray ScreenPointToRay(Vector2 pos, MonoOrStereoscopicEye eye) { }

	[Address(RVA = "0x19F7AB8", Offset = "0x19F7AB8", Length = "0x34")]
	[Token(Token = "0x6000214")]
	public Ray ScreenPointToRay(Vector3 pos) { }

	[Address(RVA = "0x19F7A88", Offset = "0x19F7A88", Length = "0x30")]
	[Token(Token = "0x6000213")]
	public Ray ScreenPointToRay(Vector3 pos, MonoOrStereoscopicEye eye) { }

	[Address(RVA = "0x19F7A2C", Offset = "0x19F7A2C", Length = "0x5C")]
	[Token(Token = "0x6000259")]
	private static void ScreenPointToRay_Injected(IntPtr _unity_self, in Vector2 pos, MonoOrStereoscopicEye eye, out Ray ret) { }

	[Address(RVA = "0x19F787C", Offset = "0x19F787C", Length = "0xA4")]
	[Token(Token = "0x6000211")]
	public Vector3 ScreenToViewportPoint(Vector3 position) { }

	[Address(RVA = "0x19F7920", Offset = "0x19F7920", Length = "0x54")]
	[Token(Token = "0x6000258")]
	private static void ScreenToViewportPoint_Injected(IntPtr _unity_self, in Vector3 position, out Vector3 ret) { }

	[Address(RVA = "0x19F5D84", Offset = "0x19F5D84", Length = "0x80")]
	[Token(Token = "0x60001ED")]
	public void set_allowHDR(bool value) { }

	[Address(RVA = "0x19F5E04", Offset = "0x19F5E04", Length = "0x44")]
	[Token(Token = "0x6000235")]
	private static void set_allowHDR_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19F5E48", Offset = "0x19F5E48", Length = "0x80")]
	[Token(Token = "0x60001EE")]
	public void set_allowMSAA(bool value) { }

	[Address(RVA = "0x19F5EC8", Offset = "0x19F5EC8", Length = "0x44")]
	[Token(Token = "0x6000236")]
	private static void set_allowMSAA_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19F6570", Offset = "0x19F6570", Length = "0x90")]
	[Token(Token = "0x60001F8")]
	public void set_backgroundColor(Color value) { }

	[Address(RVA = "0x19F6600", Offset = "0x19F6600", Length = "0x44")]
	[Token(Token = "0x6000240")]
	private static void set_backgroundColor_Injected(IntPtr _unity_self, in Color value) { }

	[Address(RVA = "0x19F66F8", Offset = "0x19F66F8", Length = "0x80")]
	[Token(Token = "0x60001FA")]
	public void set_clearFlags(CameraClearFlags value) { }

	[Address(RVA = "0x19F6778", Offset = "0x19F6778", Length = "0x44")]
	[Token(Token = "0x6000242")]
	private static void set_clearFlags_Injected(IntPtr _unity_self, CameraClearFlags value) { }

	[Address(RVA = "0x19F6870", Offset = "0x19F6870", Length = "0x80")]
	[Token(Token = "0x60001FC")]
	public void set_depthTextureMode(DepthTextureMode value) { }

	[Address(RVA = "0x19F68F0", Offset = "0x19F68F0", Length = "0x44")]
	[Token(Token = "0x6000244")]
	private static void set_depthTextureMode_Injected(IntPtr _unity_self, DepthTextureMode value) { }

	[Address(RVA = "0x19F58FC", Offset = "0x19F58FC", Length = "0x88")]
	[Token(Token = "0x60001E7")]
	public void set_farClipPlane(float value) { }

	[Address(RVA = "0x19F5984", Offset = "0x19F5984", Length = "0x4C")]
	[Token(Token = "0x600022F")]
	private static void set_farClipPlane_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19F5A84", Offset = "0x19F5A84", Length = "0x88")]
	[Token(Token = "0x60001E9")]
	public void set_fieldOfView(float value) { }

	[Address(RVA = "0x19F5B0C", Offset = "0x19F5B0C", Length = "0x4C")]
	[Token(Token = "0x6000231")]
	private static void set_fieldOfView_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19F5FC0", Offset = "0x19F5FC0", Length = "0x80")]
	[Token(Token = "0x60001F0")]
	public void set_forceIntoRenderTexture(bool value) { }

	[Address(RVA = "0x19F6040", Offset = "0x19F6040", Length = "0x44")]
	[Token(Token = "0x6000238")]
	private static void set_forceIntoRenderTexture_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19F7530", Offset = "0x19F7530", Length = "0x80")]
	[Token(Token = "0x600020C")]
	public void set_nonJitteredProjectionMatrix(Matrix4x4 value) { }

	[Address(RVA = "0x19F75B0", Offset = "0x19F75B0", Length = "0x44")]
	[Token(Token = "0x6000254")]
	private static void set_nonJitteredProjectionMatrix_Injected(IntPtr _unity_self, in Matrix4x4 value) { }

	[Address(RVA = "0x19F746C", Offset = "0x19F746C", Length = "0x80")]
	[Token(Token = "0x600020B")]
	public void set_projectionMatrix(Matrix4x4 value) { }

	[Address(RVA = "0x19F74EC", Offset = "0x19F74EC", Length = "0x44")]
	[Token(Token = "0x6000253")]
	private static void set_projectionMatrix_Injected(IntPtr _unity_self, in Matrix4x4 value) { }

	[Address(RVA = "0x19F5B58", Offset = "0x19F5B58", Length = "0x80")]
	[Token(Token = "0x60001EA")]
	public void set_renderingPath(RenderingPath value) { }

	[Address(RVA = "0x19F5BD8", Offset = "0x19F5BD8", Length = "0x44")]
	[Token(Token = "0x6000232")]
	private static void set_renderingPath_Injected(IntPtr _unity_self, RenderingPath value) { }

	[Address(RVA = "0x19F6FFC", Offset = "0x19F6FFC", Length = "0xB4")]
	[Token(Token = "0x6000206")]
	public void set_targetTexture(RenderTexture value) { }

	[Address(RVA = "0x19F70B0", Offset = "0x19F70B0", Length = "0x44")]
	[Token(Token = "0x600024E")]
	private static void set_targetTexture_Injected(IntPtr _unity_self, IntPtr value) { }

	[Address(RVA = "0x19F75F4", Offset = "0x19F75F4", Length = "0x80")]
	[Token(Token = "0x600020D")]
	public void set_useJitteredProjectionMatrixForTransparentRendering(bool value) { }

	[Address(RVA = "0x19F7674", Offset = "0x19F7674", Length = "0x44")]
	[Token(Token = "0x6000255")]
	private static void set_useJitteredProjectionMatrixForTransparentRendering_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19F69E8", Offset = "0x19F69E8", Length = "0x80")]
	[Token(Token = "0x60001FE")]
	public void set_usePhysicalProperties(bool value) { }

	[Address(RVA = "0x19F6A68", Offset = "0x19F6A68", Length = "0x44")]
	[Token(Token = "0x6000246")]
	private static void set_usePhysicalProperties_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19F7F3C", Offset = "0x19F7F3C", Length = "0x90")]
	[Token(Token = "0x600021D")]
	public void SetStereoProjectionMatrix(StereoscopicEye eye, Matrix4x4 matrix) { }

	[Address(RVA = "0x19F7FCC", Offset = "0x19F7FCC", Length = "0x54")]
	[Token(Token = "0x6000260")]
	private static void SetStereoProjectionMatrix_Injected(IntPtr _unity_self, StereoscopicEye eye, in Matrix4x4 matrix) { }

	[Address(RVA = "0x19F8408", Offset = "0x19F8408", Length = "0x7C")]
	[FreeFunction("CameraScripting::SetupCurrent")]
	[Token(Token = "0x6000223")]
	public static void SetupCurrent(Camera cur) { }

	[Address(RVA = "0x19F8484", Offset = "0x19F8484", Length = "0x3C")]
	[Token(Token = "0x6000263")]
	private static void SetupCurrent_Injected(IntPtr cur) { }

	[Address(RVA = "0x19F776C", Offset = "0x19F776C", Length = "0xAC")]
	[Token(Token = "0x600020F")]
	public Vector3 WorldToScreenPoint(Vector3 position, MonoOrStereoscopicEye eye) { }

	[Address(RVA = "0x19F7874", Offset = "0x19F7874", Length = "0x8")]
	[Token(Token = "0x6000210")]
	public Vector3 WorldToScreenPoint(Vector3 position) { }

	[Address(RVA = "0x19F7818", Offset = "0x19F7818", Length = "0x5C")]
	[Token(Token = "0x6000257")]
	private static void WorldToScreenPoint_Injected(IntPtr _unity_self, in Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret) { }

}

