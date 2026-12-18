namespace GooglePlayGames.Android;

[Token(Token = "0x2000065")]
internal class AndroidTaskUtils
{
	[Token(Token = "0x2000066")]
	private class TaskOnCompleteProxy : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000101")]
		private Action<T> mCallback; //Field offset: 0x0

		[Address(RVA = "0x1061608", Offset = "0x1061608", Length = "0x84")]
		[Token(Token = "0x60001EA")]
		public TaskOnCompleteProxy`1(Action<T> callback) { }

		[Address(RVA = "0x106168C", Offset = "0x106168C", Length = "0x324")]
		[Token(Token = "0x60001EB")]
		public void onComplete(T result) { }

	}

	[Token(Token = "0x2000068")]
	private class TaskOnFailedProxy : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000104")]
		private Action<AndroidJavaObject> mCallback; //Field offset: 0x20

		[Address(RVA = "0x10EF640", Offset = "0x10EF640", Length = "0x84")]
		[Token(Token = "0x60001EE")]
		public TaskOnFailedProxy(Action<AndroidJavaObject> callback) { }

		[Address(RVA = "0x10EF6C4", Offset = "0x10EF6C4", Length = "0x12C")]
		[Token(Token = "0x60001EF")]
		public void onFailure(AndroidJavaObject exception) { }

	}

	[Token(Token = "0x2000067")]
	private class TaskOnSuccessProxy : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000102")]
		private Action<T> mCallback; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000103")]
		private bool mDisposeResult; //Field offset: 0x0

		[Address(RVA = "0x10619B0", Offset = "0x10619B0", Length = "0x90")]
		[Token(Token = "0x60001EC")]
		public TaskOnSuccessProxy`1(Action<T> callback, bool disposeResult) { }

		[Address(RVA = "0x1061A40", Offset = "0x1061A40", Length = "0x330")]
		[Token(Token = "0x60001ED")]
		public void onSuccess(T result) { }

	}


	[Address(RVA = "0x10EF638", Offset = "0x10EF638", Length = "0x8")]
	[Token(Token = "0x60001E5")]
	private AndroidTaskUtils() { }

	[Address(RVA = "0xEF8A90", Offset = "0xEF8A90", Length = "0x1A0")]
	[Token(Token = "0x60001E9")]
	public static void AddOnCompleteListener(AndroidJavaObject task, Action<T> callback) { }

	[Address(RVA = "0x10D3EB0", Offset = "0x10D3EB0", Length = "0x184")]
	[Token(Token = "0x60001E8")]
	public static void AddOnFailureListener(AndroidJavaObject task, Action<AndroidJavaObject> callback) { }

	[Address(RVA = "0xEF8C30", Offset = "0xEF8C30", Length = "0x1A4")]
	[Token(Token = "0x60001E6")]
	public static void AddOnSuccessListener(AndroidJavaObject task, Action<T> callback) { }

	[Address(RVA = "0xEF8DD4", Offset = "0xEF8DD4", Length = "0x1B4")]
	[Token(Token = "0x60001E7")]
	public static void AddOnSuccessListener(AndroidJavaObject task, bool disposeResult, Action<T> callback) { }

}

