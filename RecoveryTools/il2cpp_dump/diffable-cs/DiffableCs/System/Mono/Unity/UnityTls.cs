namespace Mono.Unity;

[Token(Token = "0x200000A")]
internal static class UnityTls
{
	[Token(Token = "0x2000017")]
	internal enum unitytls_ciphersuite
	{
		UNITYTLS_CIPHERSUITE_INVALID = 16777215,
	}

	[Token(Token = "0x200000B")]
	internal enum unitytls_error_code
	{
		UNITYTLS_SUCCESS = 0,
		UNITYTLS_INVALID_ARGUMENT = 1,
		UNITYTLS_INVALID_FORMAT = 2,
		UNITYTLS_INVALID_PASSWORD = 3,
		UNITYTLS_INVALID_STATE = 4,
		UNITYTLS_BUFFER_OVERFLOW = 5,
		UNITYTLS_OUT_OF_MEMORY = 6,
		UNITYTLS_INTERNAL_ERROR = 7,
		UNITYTLS_NOT_SUPPORTED = 8,
		UNITYTLS_ENTROPY_SOURCE_FAILED = 9,
		UNITYTLS_STREAM_CLOSED = 10,
		UNITYTLS_DER_PARSE_ERROR = 11,
		UNITYTLS_KEY_PARSE_ERROR = 12,
		UNITYTLS_SSL_ERROR = 13,
		UNITYTLS_USER_CUSTOM_ERROR_START = 1048576,
		UNITYTLS_USER_WOULD_BLOCK = 1048577,
		UNITYTLS_USER_WOULD_BLOCK_READ = 1048578,
		UNITYTLS_USER_WOULD_BLOCK_WRITE = 1048579,
		UNITYTLS_USER_READ_FAILED = 1048580,
		UNITYTLS_USER_WRITE_FAILED = 1048581,
		UNITYTLS_USER_UNKNOWN_ERROR = 1048582,
		UNITYTLS_SSL_NEEDS_VERIFY = 1048583,
		UNITYTLS_HANDSHAKE_STEP = 1048584,
		UNITYTLS_USER_CUSTOM_ERROR_END = 2097152,
	}

	[Token(Token = "0x200000D")]
	internal struct unitytls_errorstate
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002B")]
		private uint magic; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400002C")]
		public unitytls_error_code code; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400002D")]
		private ulong reserved; //Field offset: 0x8

	}

	[Token(Token = "0x2000020")]
	internal class unitytls_interface_struct
	{
		[Token(Token = "0x2000021")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_errorstate_create_t : MulticastDelegate
		{

			[Address(RVA = "0x1425740", Offset = "0x1425740", Length = "0x88")]
			[Token(Token = "0x6000037")]
			public unitytls_errorstate_create_t(object object, IntPtr method) { }

			[Address(RVA = "0x14257C8", Offset = "0x14257C8", Length = "0x14")]
			[Token(Token = "0x6000038")]
			public override unitytls_errorstate Invoke() { }

		}

		[Token(Token = "0x2000022")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_errorstate_raise_error_t : MulticastDelegate
		{

			[Address(RVA = "0x14257DC", Offset = "0x14257DC", Length = "0xA0")]
			[Token(Token = "0x6000039")]
			public unitytls_errorstate_raise_error_t(object object, IntPtr method) { }

			[Address(RVA = "0x142587C", Offset = "0x142587C", Length = "0x14")]
			[Token(Token = "0x600003A")]
			public override void Invoke(unitytls_errorstate* errorState, unitytls_error_code errorCode) { }

		}

		[Token(Token = "0x2000026")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_key_free_t : MulticastDelegate
		{

			[Address(RVA = "0x1425AAC", Offset = "0x1425AAC", Length = "0x9C")]
			[Token(Token = "0x6000041")]
			public unitytls_key_free_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425B48", Offset = "0x1425B48", Length = "0x14")]
			[Token(Token = "0x6000042")]
			public override void Invoke(unitytls_key* key) { }

		}

		[Token(Token = "0x2000023")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_key_get_ref_t : MulticastDelegate
		{

			[Address(RVA = "0x1425890", Offset = "0x1425890", Length = "0xA0")]
			[Token(Token = "0x600003B")]
			public unitytls_key_get_ref_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425930", Offset = "0x1425930", Length = "0x14")]
			[Token(Token = "0x600003C")]
			public override unitytls_key_ref Invoke(unitytls_key* key, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000024")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_key_parse_der_t : MulticastDelegate
		{

			[Address(RVA = "0x1425944", Offset = "0x1425944", Length = "0xA0")]
			[Token(Token = "0x600003D")]
			public unitytls_key_parse_der_t(object object, IntPtr method) { }

			[Address(RVA = "0x14259E4", Offset = "0x14259E4", Length = "0x14")]
			[Token(Token = "0x600003E")]
			public override unitytls_key* Invoke(Byte* buffer, IntPtr bufferLen, Byte* password, IntPtr passwordLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000025")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_key_parse_pem_t : MulticastDelegate
		{

			[Address(RVA = "0x14259F8", Offset = "0x14259F8", Length = "0xA0")]
			[Token(Token = "0x600003F")]
			public unitytls_key_parse_pem_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425A98", Offset = "0x1425A98", Length = "0x14")]
			[Token(Token = "0x6000040")]
			public override unitytls_key* Invoke(Byte* buffer, IntPtr bufferLen, Byte* password, IntPtr passwordLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200003E")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_random_generate_bytes_t : MulticastDelegate
		{

			[Address(RVA = "0x1426B58", Offset = "0x1426B58", Length = "0xA0")]
			[Token(Token = "0x6000071")]
			public unitytls_random_generate_bytes_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426BF8", Offset = "0x1426BF8", Length = "0x14")]
			[Token(Token = "0x6000072")]
			public override void Invoke(Byte* buffer, IntPtr bufferLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000031")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_create_client_t : MulticastDelegate
		{

			[Address(RVA = "0x1426224", Offset = "0x1426224", Length = "0x8C")]
			[Token(Token = "0x6000057")]
			public unitytls_tlsctx_create_client_t(object object, IntPtr method) { }

			[Address(RVA = "0x14262B0", Offset = "0x14262B0", Length = "0x3C")]
			[Token(Token = "0x6000058")]
			public override unitytls_tlsctx* Invoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, Byte* cn, IntPtr cnLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000030")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_create_server_t : MulticastDelegate
		{

			[Address(RVA = "0x142615C", Offset = "0x142615C", Length = "0x8C")]
			[Token(Token = "0x6000055")]
			public unitytls_tlsctx_create_server_t(object object, IntPtr method) { }

			[Address(RVA = "0x14261E8", Offset = "0x14261E8", Length = "0x3C")]
			[Token(Token = "0x6000056")]
			public override unitytls_tlsctx* Invoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200003D")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_free_t : MulticastDelegate
		{

			[Address(RVA = "0x1426AA8", Offset = "0x1426AA8", Length = "0x9C")]
			[Token(Token = "0x600006F")]
			public unitytls_tlsctx_free_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426B44", Offset = "0x1426B44", Length = "0x14")]
			[Token(Token = "0x6000070")]
			public override void Invoke(unitytls_tlsctx* ctx) { }

		}

		[Token(Token = "0x2000037")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_get_ciphersuite_t : MulticastDelegate
		{

			[Address(RVA = "0x1426670", Offset = "0x1426670", Length = "0xA0")]
			[Token(Token = "0x6000063")]
			public unitytls_tlsctx_get_ciphersuite_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426710", Offset = "0x1426710", Length = "0x14")]
			[Token(Token = "0x6000064")]
			public override unitytls_ciphersuite Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000038")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_get_protocol_t : MulticastDelegate
		{

			[Address(RVA = "0x1426724", Offset = "0x1426724", Length = "0xA0")]
			[Token(Token = "0x6000065")]
			public unitytls_tlsctx_get_protocol_t(object object, IntPtr method) { }

			[Address(RVA = "0x14267C4", Offset = "0x14267C4", Length = "0x14")]
			[Token(Token = "0x6000066")]
			public override unitytls_protocol Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200003C")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_notify_close_t : MulticastDelegate
		{

			[Address(RVA = "0x14269F4", Offset = "0x14269F4", Length = "0xA0")]
			[Token(Token = "0x600006D")]
			public unitytls_tlsctx_notify_close_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426A94", Offset = "0x1426A94", Length = "0x14")]
			[Token(Token = "0x600006E")]
			public override void Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000039")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_process_handshake_t : MulticastDelegate
		{

			[Address(RVA = "0x14267D8", Offset = "0x14267D8", Length = "0xA0")]
			[Token(Token = "0x6000067")]
			public unitytls_tlsctx_process_handshake_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426878", Offset = "0x1426878", Length = "0x14")]
			[Token(Token = "0x6000068")]
			public override unitytls_x509verify_result Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200003A")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_read_t : MulticastDelegate
		{

			[Address(RVA = "0x142688C", Offset = "0x142688C", Length = "0xA0")]
			[Token(Token = "0x6000069")]
			public unitytls_tlsctx_read_t(object object, IntPtr method) { }

			[Address(RVA = "0x142692C", Offset = "0x142692C", Length = "0x14")]
			[Token(Token = "0x600006A")]
			public override IntPtr Invoke(unitytls_tlsctx* ctx, Byte* buffer, IntPtr bufferLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000032")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_server_require_client_authentication_t : MulticastDelegate
		{

			[Address(RVA = "0x14262EC", Offset = "0x14262EC", Length = "0xA0")]
			[Token(Token = "0x6000059")]
			public unitytls_tlsctx_server_require_client_authentication_t(object object, IntPtr method) { }

			[Address(RVA = "0x142638C", Offset = "0x142638C", Length = "0x14")]
			[Token(Token = "0x600005A")]
			public override void Invoke(unitytls_tlsctx* ctx, unitytls_x509list_ref clientAuthCAList, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000033")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_set_certificate_callback_t : MulticastDelegate
		{

			[Address(RVA = "0x14263A0", Offset = "0x14263A0", Length = "0xA0")]
			[Token(Token = "0x600005B")]
			public unitytls_tlsctx_set_certificate_callback_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426440", Offset = "0x1426440", Length = "0x14")]
			[Token(Token = "0x600005C")]
			public override void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_certificate_callback cb, Void* userData, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000036")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_set_supported_ciphersuites_t : MulticastDelegate
		{

			[Address(RVA = "0x14265BC", Offset = "0x14265BC", Length = "0xA0")]
			[Token(Token = "0x6000061")]
			public unitytls_tlsctx_set_supported_ciphersuites_t(object object, IntPtr method) { }

			[Address(RVA = "0x142665C", Offset = "0x142665C", Length = "0x14")]
			[Token(Token = "0x6000062")]
			public override void Invoke(unitytls_tlsctx* ctx, unitytls_ciphersuite* supportedCiphersuites, IntPtr supportedCiphersuitesLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000034")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_set_trace_callback_t : MulticastDelegate
		{

			[Address(RVA = "0x1426454", Offset = "0x1426454", Length = "0xA0")]
			[Token(Token = "0x600005D")]
			public unitytls_tlsctx_set_trace_callback_t(object object, IntPtr method) { }

			[Address(RVA = "0x14264F4", Offset = "0x14264F4", Length = "0x14")]
			[Token(Token = "0x600005E")]
			public override void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_trace_callback cb, Void* userData, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000040")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_set_trace_level_t : MulticastDelegate
		{

			[Address(RVA = "0x1426CAC", Offset = "0x1426CAC", Length = "0xA0")]
			[Token(Token = "0x6000075")]
			public unitytls_tlsctx_set_trace_level_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426D4C", Offset = "0x1426D4C", Length = "0x14")]
			[Token(Token = "0x6000076")]
			public override void Invoke(unitytls_tlsctx* ctx, unitytls_log_level level) { }

		}

		[Token(Token = "0x2000035")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_set_x509verify_callback_t : MulticastDelegate
		{

			[Address(RVA = "0x1426508", Offset = "0x1426508", Length = "0xA0")]
			[Token(Token = "0x600005F")]
			public unitytls_tlsctx_set_x509verify_callback_t(object object, IntPtr method) { }

			[Address(RVA = "0x14265A8", Offset = "0x14265A8", Length = "0x14")]
			[Token(Token = "0x6000060")]
			public override void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_x509verify_callback cb, Void* userData, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200003B")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_tlsctx_write_t : MulticastDelegate
		{

			[Address(RVA = "0x1426940", Offset = "0x1426940", Length = "0xA0")]
			[Token(Token = "0x600006B")]
			public unitytls_tlsctx_write_t(object object, IntPtr method) { }

			[Address(RVA = "0x14269E0", Offset = "0x14269E0", Length = "0x14")]
			[Token(Token = "0x600006C")]
			public override IntPtr Invoke(unitytls_tlsctx* ctx, Byte* data, IntPtr bufferLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000027")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509_export_der_t : MulticastDelegate
		{

			[Address(RVA = "0x1425B5C", Offset = "0x1425B5C", Length = "0x8C")]
			[Token(Token = "0x6000043")]
			public unitytls_x509_export_der_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425BE8", Offset = "0x1425BE8", Length = "0x14")]
			[Token(Token = "0x6000044")]
			public override IntPtr Invoke(unitytls_x509_ref cert, Byte* buffer, IntPtr bufferLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200002C")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509list_append_der_t : MulticastDelegate
		{

			[Address(RVA = "0x1425EB4", Offset = "0x1425EB4", Length = "0xA0")]
			[Token(Token = "0x600004D")]
			public unitytls_x509list_append_der_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425F54", Offset = "0x1425F54", Length = "0x14")]
			[Token(Token = "0x600004E")]
			public override void Invoke(unitytls_x509list* list, Byte* buffer, IntPtr bufferLen, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200002B")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509list_append_t : MulticastDelegate
		{

			[Address(RVA = "0x1425E00", Offset = "0x1425E00", Length = "0xA0")]
			[Token(Token = "0x600004B")]
			public unitytls_x509list_append_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425EA0", Offset = "0x1425EA0", Length = "0x14")]
			[Token(Token = "0x600004C")]
			public override void Invoke(unitytls_x509list* list, unitytls_x509_ref cert, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200002A")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509list_create_t : MulticastDelegate
		{

			[Address(RVA = "0x1425D50", Offset = "0x1425D50", Length = "0x9C")]
			[Token(Token = "0x6000049")]
			public unitytls_x509list_create_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425DEC", Offset = "0x1425DEC", Length = "0x14")]
			[Token(Token = "0x600004A")]
			public override unitytls_x509list* Invoke(unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200002D")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509list_free_t : MulticastDelegate
		{

			[Address(RVA = "0x1425F68", Offset = "0x1425F68", Length = "0x9C")]
			[Token(Token = "0x600004F")]
			public unitytls_x509list_free_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426004", Offset = "0x1426004", Length = "0x14")]
			[Token(Token = "0x6000050")]
			public override void Invoke(unitytls_x509list* list) { }

		}

		[Token(Token = "0x2000028")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509list_get_ref_t : MulticastDelegate
		{

			[Address(RVA = "0x1425BFC", Offset = "0x1425BFC", Length = "0xA0")]
			[Token(Token = "0x6000045")]
			public unitytls_x509list_get_ref_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425C9C", Offset = "0x1425C9C", Length = "0x14")]
			[Token(Token = "0x6000046")]
			public override unitytls_x509list_ref Invoke(unitytls_x509list* list, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x2000029")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509list_get_x509_t : MulticastDelegate
		{

			[Address(RVA = "0x1425CB0", Offset = "0x1425CB0", Length = "0x8C")]
			[Token(Token = "0x6000047")]
			public unitytls_x509list_get_x509_t(object object, IntPtr method) { }

			[Address(RVA = "0x1425D3C", Offset = "0x1425D3C", Length = "0x14")]
			[Token(Token = "0x6000048")]
			public override unitytls_x509_ref Invoke(unitytls_x509list_ref list, IntPtr index, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200002E")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509verify_default_ca_t : MulticastDelegate
		{

			[Address(RVA = "0x1426018", Offset = "0x1426018", Length = "0x8C")]
			[Token(Token = "0x6000051")]
			public unitytls_x509verify_default_ca_t(object object, IntPtr method) { }

			[Address(RVA = "0x14260A4", Offset = "0x14260A4", Length = "0x14")]
			[Token(Token = "0x6000052")]
			public override unitytls_x509verify_result Invoke(unitytls_x509list_ref chain, Byte* cn, IntPtr cnLen, unitytls_x509verify_callback cb, Void* userData, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200002F")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509verify_explicit_ca_t : MulticastDelegate
		{

			[Address(RVA = "0x14260B8", Offset = "0x14260B8", Length = "0x8C")]
			[Token(Token = "0x6000053")]
			public unitytls_x509verify_explicit_ca_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426144", Offset = "0x1426144", Length = "0x18")]
			[Token(Token = "0x6000054")]
			public override unitytls_x509verify_result Invoke(unitytls_x509list_ref chain, unitytls_x509list_ref trustCA, Byte* cn, IntPtr cnLen, unitytls_x509verify_callback cb, Void* userData, unitytls_errorstate* errorState) { }

		}

		[Token(Token = "0x200003F")]
		[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
		internal sealed class unitytls_x509verify_result_to_string_t : MulticastDelegate
		{

			[Address(RVA = "0x1426C0C", Offset = "0x1426C0C", Length = "0x8C")]
			[Token(Token = "0x6000073")]
			public unitytls_x509verify_result_to_string_t(object object, IntPtr method) { }

			[Address(RVA = "0x1426C98", Offset = "0x1426C98", Length = "0x14")]
			[Token(Token = "0x6000074")]
			public override Char* Invoke(unitytls_x509verify_result v) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005E")]
		public readonly ulong UNITYTLS_INVALID_HANDLE; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005F")]
		public readonly unitytls_tlsctx_protocolrange UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000060")]
		public unitytls_errorstate_create_t unitytls_errorstate_create; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000061")]
		public unitytls_errorstate_raise_error_t unitytls_errorstate_raise_error; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000062")]
		public unitytls_key_get_ref_t unitytls_key_get_ref; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000063")]
		public unitytls_key_parse_der_t unitytls_key_parse_der; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000064")]
		public unitytls_key_parse_pem_t unitytls_key_parse_pem; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000065")]
		public unitytls_key_free_t unitytls_key_free; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000066")]
		public unitytls_x509_export_der_t unitytls_x509_export_der; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000067")]
		public unitytls_x509list_get_ref_t unitytls_x509list_get_ref; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000068")]
		public unitytls_x509list_get_x509_t unitytls_x509list_get_x509; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000069")]
		public unitytls_x509list_create_t unitytls_x509list_create; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400006A")]
		public unitytls_x509list_append_t unitytls_x509list_append; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400006B")]
		public unitytls_x509list_append_der_t unitytls_x509list_append_der; //Field offset: 0x78
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400006C")]
		public unitytls_x509list_append_der_t unitytls_x509list_append_pem; //Field offset: 0x80
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400006D")]
		public unitytls_x509list_free_t unitytls_x509list_free; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400006E")]
		public unitytls_x509verify_default_ca_t unitytls_x509verify_default_ca; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400006F")]
		public unitytls_x509verify_explicit_ca_t unitytls_x509verify_explicit_ca; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000070")]
		public unitytls_tlsctx_create_server_t unitytls_tlsctx_create_server; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000071")]
		public unitytls_tlsctx_create_client_t unitytls_tlsctx_create_client; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000072")]
		public unitytls_tlsctx_server_require_client_authentication_t unitytls_tlsctx_server_require_client_authentication; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000073")]
		public unitytls_tlsctx_set_certificate_callback_t unitytls_tlsctx_set_certificate_callback; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000074")]
		public unitytls_tlsctx_set_trace_callback_t unitytls_tlsctx_set_trace_callback; //Field offset: 0xC0
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000075")]
		public unitytls_tlsctx_set_x509verify_callback_t unitytls_tlsctx_set_x509verify_callback; //Field offset: 0xC8
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000076")]
		public unitytls_tlsctx_set_supported_ciphersuites_t unitytls_tlsctx_set_supported_ciphersuites; //Field offset: 0xD0
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x4000077")]
		public unitytls_tlsctx_get_ciphersuite_t unitytls_tlsctx_get_ciphersuite; //Field offset: 0xD8
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000078")]
		public unitytls_tlsctx_get_protocol_t unitytls_tlsctx_get_protocol; //Field offset: 0xE0
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x4000079")]
		public unitytls_tlsctx_process_handshake_t unitytls_tlsctx_process_handshake; //Field offset: 0xE8
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x400007A")]
		public unitytls_tlsctx_read_t unitytls_tlsctx_read; //Field offset: 0xF0
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x400007B")]
		public unitytls_tlsctx_write_t unitytls_tlsctx_write; //Field offset: 0xF8
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x400007C")]
		public unitytls_tlsctx_notify_close_t unitytls_tlsctx_notify_close; //Field offset: 0x100
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x400007D")]
		public unitytls_tlsctx_free_t unitytls_tlsctx_free; //Field offset: 0x108
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x400007E")]
		public unitytls_random_generate_bytes_t unitytls_random_generate_bytes; //Field offset: 0x110
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x400007F")]
		public unitytls_x509verify_result_to_string_t unitytls_x509verify_result_to_string; //Field offset: 0x118
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x4000080")]
		public unitytls_tlsctx_set_trace_level_t unitytls_tlsctx_set_trace_level; //Field offset: 0x120

		[Address(RVA = "0x1425738", Offset = "0x1425738", Length = "0x8")]
		[Token(Token = "0x6000036")]
		public unitytls_interface_struct() { }

	}

	[Token(Token = "0x200000E")]
	internal struct unitytls_key
	{

	}

	[Token(Token = "0x200000F")]
	internal struct unitytls_key_ref
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002E")]
		public ulong handle; //Field offset: 0x0

	}

	[Token(Token = "0x200000C")]
	internal enum unitytls_log_level
	{
		UNITYTLS_LOGLEVEL_MIN = 0,
		UNITYTLS_LOGLEVEL_FATAL = 0,
		UNITYTLS_LOGLEVEL_ERROR = 1,
		UNITYTLS_LOGLEVEL_WARN = 2,
		UNITYTLS_LOGLEVEL_INFO = 3,
		UNITYTLS_LOGLEVEL_DEBUG = 4,
		UNITYTLS_LOGLEVEL_TRACE = 5,
		UNITYTLS_LOGLEVEL_MAX = 5,
	}

	[Token(Token = "0x2000018")]
	internal enum unitytls_protocol
	{
		UNITYTLS_PROTOCOL_TLS_1_0 = 0,
		UNITYTLS_PROTOCOL_TLS_1_1 = 1,
		UNITYTLS_PROTOCOL_TLS_1_2 = 2,
		UNITYTLS_PROTOCOL_INVALID = 3,
	}

	[Token(Token = "0x2000015")]
	internal struct unitytls_tlsctx
	{

	}

	[Token(Token = "0x200001F")]
	internal struct unitytls_tlsctx_callbacks
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005B")]
		public unitytls_tlsctx_read_callback read; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005C")]
		public unitytls_tlsctx_write_callback write; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005D")]
		public Void* data; //Field offset: 0x10

	}

	[Token(Token = "0x200001D")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class unitytls_tlsctx_certificate_callback : MulticastDelegate
	{

		[Address(RVA = "0x14255C4", Offset = "0x14255C4", Length = "0xA0")]
		[Token(Token = "0x6000032")]
		public unitytls_tlsctx_certificate_callback(object object, IntPtr method) { }

		[Address(RVA = "0x1425664", Offset = "0x1425664", Length = "0x20")]
		[Token(Token = "0x6000033")]
		public override void Invoke(Void* userData, unitytls_tlsctx* ctx, Byte* cn, IntPtr cnLen, unitytls_x509name* caList, IntPtr caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState) { }

	}

	[Token(Token = "0x2000019")]
	internal struct unitytls_tlsctx_protocolrange
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000059")]
		public unitytls_protocol min; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400005A")]
		public unitytls_protocol max; //Field offset: 0x4

	}

	[Token(Token = "0x200001B")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class unitytls_tlsctx_read_callback : MulticastDelegate
	{

		[Address(RVA = "0x142545C", Offset = "0x142545C", Length = "0xA0")]
		[Token(Token = "0x600002E")]
		public unitytls_tlsctx_read_callback(object object, IntPtr method) { }

		[Address(RVA = "0x14254FC", Offset = "0x14254FC", Length = "0x14")]
		[Token(Token = "0x600002F")]
		public override IntPtr Invoke(Void* userData, Byte* buffer, IntPtr bufferLen, unitytls_errorstate* errorState) { }

	}

	[Token(Token = "0x200001C")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class unitytls_tlsctx_trace_callback : MulticastDelegate
	{

		[Address(RVA = "0x1425510", Offset = "0x1425510", Length = "0xA0")]
		[Token(Token = "0x6000030")]
		public unitytls_tlsctx_trace_callback(object object, IntPtr method) { }

		[Address(RVA = "0x14255B0", Offset = "0x14255B0", Length = "0x14")]
		[Token(Token = "0x6000031")]
		public override void Invoke(Void* userData, unitytls_tlsctx* ctx, Byte* traceMessage, IntPtr traceMessageLen) { }

	}

	[Token(Token = "0x200001A")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class unitytls_tlsctx_write_callback : MulticastDelegate
	{

		[Address(RVA = "0x14253A8", Offset = "0x14253A8", Length = "0xA0")]
		[Token(Token = "0x600002C")]
		public unitytls_tlsctx_write_callback(object object, IntPtr method) { }

		[Address(RVA = "0x1425448", Offset = "0x1425448", Length = "0x14")]
		[Token(Token = "0x600002D")]
		public override IntPtr Invoke(Void* userData, Byte* data, IntPtr bufferLen, unitytls_errorstate* errorState) { }

	}

	[Token(Token = "0x200001E")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class unitytls_tlsctx_x509verify_callback : MulticastDelegate
	{

		[Address(RVA = "0x1425684", Offset = "0x1425684", Length = "0xA0")]
		[Token(Token = "0x6000034")]
		public unitytls_tlsctx_x509verify_callback(object object, IntPtr method) { }

		[Address(RVA = "0x1425724", Offset = "0x1425724", Length = "0x14")]
		[Token(Token = "0x6000035")]
		public override unitytls_x509verify_result Invoke(Void* userData, unitytls_x509list_ref chain, unitytls_errorstate* errorState) { }

	}

	[Token(Token = "0x2000010")]
	internal struct unitytls_x509_ref
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002F")]
		public ulong handle; //Field offset: 0x0

	}

	[Token(Token = "0x2000011")]
	internal struct unitytls_x509list
	{

	}

	[Token(Token = "0x2000012")]
	internal struct unitytls_x509list_ref
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000030")]
		public ulong handle; //Field offset: 0x0

	}

	[Token(Token = "0x2000016")]
	internal struct unitytls_x509name
	{

	}

	[Token(Token = "0x2000014")]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class unitytls_x509verify_callback : MulticastDelegate
	{

		[Address(RVA = "0x14252F4", Offset = "0x14252F4", Length = "0xA0")]
		[Token(Token = "0x600002A")]
		public unitytls_x509verify_callback(object object, IntPtr method) { }

		[Address(RVA = "0x1425394", Offset = "0x1425394", Length = "0x14")]
		[Token(Token = "0x600002B")]
		public override unitytls_x509verify_result Invoke(Void* userData, unitytls_x509_ref cert, unitytls_x509verify_result result, unitytls_errorstate* errorState) { }

	}

	[Flags]
	[Token(Token = "0x2000013")]
	internal enum unitytls_x509verify_result
	{
		UNITYTLS_X509VERIFY_SUCCESS = 0,
		UNITYTLS_X509VERIFY_NOT_DONE = 2147483648,
		UNITYTLS_X509VERIFY_FATAL_ERROR = 4294967295,
		UNITYTLS_X509VERIFY_FLAG_EXPIRED = 1,
		UNITYTLS_X509VERIFY_FLAG_REVOKED = 2,
		UNITYTLS_X509VERIFY_FLAG_CN_MISMATCH = 4,
		UNITYTLS_X509VERIFY_FLAG_NOT_TRUSTED = 8,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_NOT_TRUSTED = 16,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_EXPIRED = 32,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_MISSING = 64,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_SKIP_VERIFY = 128,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_OTHER = 256,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_FUTURE = 512,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_FUTURE = 1024,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_KEY_USAGE = 2048,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_EXT_KEY_USAGE = 4096,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_NS_CERT_TYPE = 8192,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_BAD_MD = 16384,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_BAD_PK = 32768,
		UNITYTLS_X509VERIFY_FLAG_BADCERT_BAD_KEY = 65536,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_BAD_MD = 131072,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_BAD_PK = 262144,
		UNITYTLS_X509VERIFY_FLAG_BADCRL_BAD_KEY = 524288,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR1 = 65536,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR2 = 131072,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR3 = 262144,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR4 = 524288,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR5 = 1048576,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR6 = 2097152,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR7 = 4194304,
		UNITYTLS_X509VERIFY_FLAG_USER_ERROR8 = 8388608,
		UNITYTLS_X509VERIFY_FLAG_UNKNOWN_ERROR = 134217728,
	}

	[Token(Token = "0x4000008")]
	private static unitytls_interface_struct marshalledInterface; //Field offset: 0x0

	[Token(Token = "0x17000008")]
	public static bool IsSupported
	{
		[Address(RVA = "0x14252DC", Offset = "0x14252DC", Length = "0x18")]
		[Token(Token = "0x6000028")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000009")]
	public static unitytls_interface_struct NativeInterface
	{
		[Address(RVA = "0x1425060", Offset = "0x1425060", Length = "0xBC")]
		[Token(Token = "0x6000029")]
		 get { } //Length: 188
	}

	[Address(RVA = "0x14252DC", Offset = "0x14252DC", Length = "0x18")]
	[Token(Token = "0x6000028")]
	public static bool get_IsSupported() { }

	[Address(RVA = "0x1425060", Offset = "0x1425060", Length = "0xBC")]
	[Token(Token = "0x6000029")]
	public static unitytls_interface_struct get_NativeInterface() { }

	[Address(RVA = "0x14252D8", Offset = "0x14252D8", Length = "0x4")]
	[Token(Token = "0x6000027")]
	private static IntPtr GetUnityTlsInterface() { }

}

