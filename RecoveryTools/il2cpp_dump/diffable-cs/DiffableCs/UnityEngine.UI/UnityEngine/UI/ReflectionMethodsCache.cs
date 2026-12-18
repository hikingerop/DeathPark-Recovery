namespace UnityEngine.UI;

[Token(Token = "0x200007A")]
internal class ReflectionMethodsCache
{
	[Token(Token = "0x200007D")]
	internal sealed class GetRaycastNonAllocCallback : MulticastDelegate
	{

		[Address(RVA = "0x1CFD4A0", Offset = "0x1CFD4A0", Length = "0x8C")]
		[Token(Token = "0x600050A")]
		public GetRaycastNonAllocCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1CFD568", Offset = "0x1CFD568", Length = "0xCC")]
		[Token(Token = "0x600050C")]
		public override IAsyncResult BeginInvoke(Ray r, RaycastHit[] results, float f, int i, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1CFD634", Offset = "0x1CFD634", Length = "0x28")]
		[Token(Token = "0x600050D")]
		public override int EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x1CFD52C", Offset = "0x1CFD52C", Length = "0x3C")]
		[Token(Token = "0x600050B")]
		public override int Invoke(Ray r, RaycastHit[] results, float f, int i) { }

	}

	[Token(Token = "0x200007F")]
	internal sealed class GetRayIntersectionAllCallback : MulticastDelegate
	{

		[Address(RVA = "0x1CFD810", Offset = "0x1CFD810", Length = "0x8C")]
		[Token(Token = "0x6000512")]
		public GetRayIntersectionAllCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1CFD8D8", Offset = "0x1CFD8D8", Length = "0xC8")]
		[Token(Token = "0x6000514")]
		public override IAsyncResult BeginInvoke(Ray r, float f, int i, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1CFD9A0", Offset = "0x1CFD9A0", Length = "0xC")]
		[Token(Token = "0x6000515")]
		public override RaycastHit2D[] EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x1CFD89C", Offset = "0x1CFD89C", Length = "0x3C")]
		[Token(Token = "0x6000513")]
		public override RaycastHit2D[] Invoke(Ray r, float f, int i) { }

	}

	[Token(Token = "0x2000080")]
	internal sealed class GetRayIntersectionAllNonAllocCallback : MulticastDelegate
	{

		[Address(RVA = "0x1CFD9AC", Offset = "0x1CFD9AC", Length = "0x8C")]
		[Token(Token = "0x6000516")]
		public GetRayIntersectionAllNonAllocCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1CFDA74", Offset = "0x1CFDA74", Length = "0xCC")]
		[Token(Token = "0x6000518")]
		public override IAsyncResult BeginInvoke(Ray r, RaycastHit2D[] results, float f, int i, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1CFDB40", Offset = "0x1CFDB40", Length = "0x28")]
		[Token(Token = "0x6000519")]
		public override int EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x1CFDA38", Offset = "0x1CFDA38", Length = "0x3C")]
		[Token(Token = "0x6000517")]
		public override int Invoke(Ray r, RaycastHit2D[] results, float f, int i) { }

	}

	[Token(Token = "0x200007E")]
	internal sealed class Raycast2DCallback : MulticastDelegate
	{

		[Address(RVA = "0x1CFD65C", Offset = "0x1CFD65C", Length = "0x8C")]
		[Token(Token = "0x600050E")]
		public Raycast2DCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1CFD6FC", Offset = "0x1CFD6FC", Length = "0xDC")]
		[Token(Token = "0x6000510")]
		public override IAsyncResult BeginInvoke(Vector2 p1, Vector2 p2, float f, int i, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1CFD7D8", Offset = "0x1CFD7D8", Length = "0x38")]
		[Token(Token = "0x6000511")]
		public override RaycastHit2D EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x1CFD6E8", Offset = "0x1CFD6E8", Length = "0x14")]
		[Token(Token = "0x600050F")]
		public override RaycastHit2D Invoke(Vector2 p1, Vector2 p2, float f, int i) { }

	}

	[Token(Token = "0x200007B")]
	internal sealed class Raycast3DCallback : MulticastDelegate
	{

		[Address(RVA = "0x1CFD110", Offset = "0x1CFD110", Length = "0x8C")]
		[Token(Token = "0x6000502")]
		public Raycast3DCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1CFD1DC", Offset = "0x1CFD1DC", Length = "0x100")]
		[Token(Token = "0x6000504")]
		public override IAsyncResult BeginInvoke(Ray r, out RaycastHit hit, float f, int i, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1CFD2DC", Offset = "0x1CFD2DC", Length = "0x28")]
		[Token(Token = "0x6000505")]
		public override bool EndInvoke(out RaycastHit hit, IAsyncResult result) { }

		[Address(RVA = "0x1CFD19C", Offset = "0x1CFD19C", Length = "0x40")]
		[Token(Token = "0x6000503")]
		public override bool Invoke(Ray r, out RaycastHit hit, float f, int i) { }

	}

	[Token(Token = "0x200007C")]
	internal sealed class RaycastAllCallback : MulticastDelegate
	{

		[Address(RVA = "0x1CFD304", Offset = "0x1CFD304", Length = "0x8C")]
		[Token(Token = "0x6000506")]
		public RaycastAllCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1CFD3CC", Offset = "0x1CFD3CC", Length = "0xC8")]
		[Token(Token = "0x6000508")]
		public override IAsyncResult BeginInvoke(Ray r, float f, int i, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1CFD494", Offset = "0x1CFD494", Length = "0xC")]
		[Token(Token = "0x6000509")]
		public override RaycastHit[] EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x1CFD390", Offset = "0x1CFD390", Length = "0x3C")]
		[Token(Token = "0x6000507")]
		public override RaycastHit[] Invoke(Ray r, float f, int i) { }

	}

	[Token(Token = "0x4000262")]
	private static ReflectionMethodsCache s_ReflectionMethodsCache; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400025C")]
	public Raycast3DCallback raycast3D; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400025D")]
	public RaycastAllCallback raycast3DAll; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400025E")]
	public GetRaycastNonAllocCallback getRaycastNonAlloc; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400025F")]
	public Raycast2DCallback raycast2D; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000260")]
	public GetRayIntersectionAllCallback getRayIntersectionAll; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000261")]
	public GetRayIntersectionAllNonAllocCallback getRayIntersectionAllNonAlloc; //Field offset: 0x38

	[Token(Token = "0x17000151")]
	public static ReflectionMethodsCache Singleton
	{
		[Address(RVA = "0x1CFD09C", Offset = "0x1CFD09C", Length = "0x74")]
		[Token(Token = "0x6000501")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1CFC4A0", Offset = "0x1CFC4A0", Length = "0xBFC")]
	[Token(Token = "0x6000500")]
	public ReflectionMethodsCache() { }

	[Address(RVA = "0x1CFD09C", Offset = "0x1CFD09C", Length = "0x74")]
	[Token(Token = "0x6000501")]
	public static ReflectionMethodsCache get_Singleton() { }

}

