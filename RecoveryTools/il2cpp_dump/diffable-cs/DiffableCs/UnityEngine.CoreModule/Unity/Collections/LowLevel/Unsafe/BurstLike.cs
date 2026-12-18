namespace Unity.Collections.LowLevel.Unsafe;

[NativeHeader("Runtime/Export/BurstLike/BurstLike.bindings.h")]
[StaticAccessor("BurstLike", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200005C")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
internal static class BurstLike
{
	[Token(Token = "0x200005E")]
	public static class SharedStatic
	{

		[Address(RVA = "0x19F0620", Offset = "0x19F0620", Length = "0x74")]
		[Token(Token = "0x6000102")]
		public static Void* GetOrCreateSharedStaticInternal(long getHashCode64, long getSubHashCode64, uint sizeOf, uint alignment) { }

	}

	[IsReadOnly]
	[Token(Token = "0x200005D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ParticleSystemModule"})]
	public struct SharedStatic
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000108")]
		private readonly Void* _buffer; //Field offset: 0x0

		[Token(Token = "0x17000027")]
		public T Data
		{
			[Address(RVA = "0x104D878", Offset = "0x104D878", Length = "0x2C")]
			[Token(Token = "0x6000100")]
			 get { } //Length: 44
		}

		[Address(RVA = "0x104D870", Offset = "0x104D870", Length = "0x8")]
		[Token(Token = "0x60000FF")]
		private SharedStatic`1(Void* buffer) { }

		[Address(RVA = "0x104D878", Offset = "0x104D878", Length = "0x2C")]
		[Token(Token = "0x6000100")]
		public T get_Data() { }

		[Address(RVA = "0xEEE3D8", Offset = "0xEEE3D8", Length = "0xB8")]
		[Token(Token = "0x6000101")]
		public static SharedStatic<T> GetOrCreate(uint alignment = 0) { }

	}


}

