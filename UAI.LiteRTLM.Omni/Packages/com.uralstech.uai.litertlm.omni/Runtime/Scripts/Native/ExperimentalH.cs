// Copyright 2026 URAV ADVANCED LEARNING SYSTEMS PRIVATE LIMITED
// Copyright 2026 The ODML Authors.
//
// Modified by URAV ADVANCED LEARNING SYSTEMS PRIVATE LIMITED:
// Ported to C# P/Invoke from LiteRT-LM.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.Runtime.InteropServices;

#nullable enable
namespace Uralstech.UAI.LiteRTLM.Omni.Native
{
    /// <summary>
    /// WARNING: The APIs declared in this class are EXPERIMENTAL and subject to
    /// change or removal without notice. API stability and backward compatibility
    /// are not guaranteed.
    /// </summary>
    public static class ExperimentalH
    {
        /// <summary>
        /// Updates whether to enable Metal residency set on GPU for the given engine at runtime.
        /// <para>
        /// To configure this setting during initialization, use
        /// <see cref="EngineH.litert_lm_engine_settings_set_gpu_enable_metal_residency_set"/> instead.
        /// </para>
        /// <para>
        /// When enabled on Apple platforms (macOS and iOS with Metal GPU backend), this
        /// uses Apple's <c>MTLResidencySet</c> API to ensure model weights and allocations
        /// remain resident in GPU memory, preventing memory swapping and reducing
        /// allocation overhead.
        /// </para>
        /// <para>
        /// This setting is only supported on Apple platforms (macOS / iOS) with the GPU
        /// backend. On other platforms (e.g. Linux, Android, Windows) or non-GPU
        /// backends, this setting has no effect and is safely ignored.
        /// </para>
        /// </summary>
        /// <param name="engine">The engine to update.</param>
        /// <param name="enableMetalResidencySet">Whether to enable Metal residency set.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on failure.
        /// <see cref="StatusCode.InvalidArgument"/> if <paramref name="engine"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_engine_update_gpu_enable_metal_residency_set(
            EngineHandle engine, [MarshalAs(UnmanagedType.I1)] bool enableMetalResidencySet);

        /// <summary>Sets whether to enable the AI Edge Debugger. Defaults to <see langword="false"/>.</summary>
        /// <remarks>
        /// <para>
        /// When enabled, the engine captures per-token traces (JSONL) and, on CPU/GPU
        /// backends, intermediate activations (Safetensors) under
        /// <c>&lt;cache_dir&gt;/litert_lm_debugger/&lt;session_id&gt;/</c>.
        /// A cache directory must be set with <see cref="EngineH.litert_lm_engine_settings_set_cache_dir"/>
        /// (not ":memory" or ":nocache") and must be a writable directory; otherwise engine creation
        /// fails. When weights are streamed, the setting is ignored with a warning and nothing is captured.
        /// Use <see cref="litert_lm_experimental_session_get_debug_info"/> to find the captures.
        /// </para>
        /// <para>
        /// Captures can grow large over long sessions.
        /// </para>
        /// <para>
        /// WARNING: The captures contain user-derived data (decoded generated text and
        /// activations computed from the prompt), stored unencrypted and never deleted
        /// by the engine. Enable only for development or diagnostics, not for
        /// production end-user traffic; the caller must delete the capture directory.
        /// </para>
        /// </remarks>
        /// <param name="settings">The engine settings.</param>
        /// <param name="enableDebugger">Whether to enable the AI Edge Debugger.</param>
        /// <returns><see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/>
        /// if <paramref name="settings"/> is invalid.</returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_engine_settings_set_enable_debugger(
            EngineSettingsHandle settings, [MarshalAs(UnmanagedType.I1)] bool enableDebugger);

        /// <summary>Sets whether the GPU backend uses the IrModel initialization path.</summary>
        /// <remarks>
        /// When unset, the engine uses its default. On non-GPU backends, this setting has no
        /// effect and is safely ignored.
        /// </remarks>
        /// <param name="settings">The engine settings.</param>
        /// <param name="useIrModel">Whether to use the IrModel path on the GPU backend.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/>
        /// if <paramref name="settings"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_engine_settings_set_gpu_use_ir_model(
            EngineSettingsHandle settings, [MarshalAs(UnmanagedType.I1)] bool useIrModel);

        /// <summary>Sets the target size in MiB for splitting multi-token GQA prefill attention scores across query-head chunks.</summary>
        /// <remarks>
        /// This reduces peak intermediate score buffer size. Negative values (for example,
        /// <c>-1</c>) disable head-chunked attention; <c>0</c> (the default) autosizes up to
        /// 768 MiB based on available GPU memory, using 768 MiB when GPU memory is unknown; and
        /// positive values set the per-chunk target size. This setting is supported only by the
        /// GPU Artisan backend. On other backends it has no effect.
        /// </remarks>
        /// <param name="settings">The engine settings.</param>
        /// <param name="headChunkedAttentionMib">Target chunk size in MiB: below <c>0</c> disables, <c>0</c> autosizes, above <c>0</c> sets the target.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/>
        /// if <paramref name="settings"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_engine_settings_set_head_chunked_attention_mib(
            EngineSettingsHandle settings, int headChunkedAttentionMib);

        /// <summary>Sets the KV cache quantization type for the engine.</summary>
        /// <remarks>
        /// <see cref="KvCacheType.Int8"/> enables dynamic INT8 KV cache quantization on global
        /// attention layers for supported Artisan GPU models when static range quantization is
        /// not used. If selected for another model or backend, a warning is logged and
        /// execution continues with the default KV cache.
        /// </remarks>
        /// <param name="settings">The engine settings.</param>
        /// <param name="kvCacheType">The KV cache type.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/>
        /// if <paramref name="settings"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_engine_settings_set_kv_cache_type(
            EngineSettingsHandle settings, KvCacheType kvCacheType);

        /// <summary>
        /// Gets debug info for the session. The caller is responsible for releasing the
        /// returned handle using <see cref="SessionDebugInfoHandle.Dispose"/>.
        /// <para>
        /// If debugging is unsupported or disabled for the session, this succeeds and
        /// <paramref name="outDebugInfo"/> is set to an invalid handle (<see cref="LiteRTHandle.IsInvalid"/>).
        /// </para>
        /// </summary>
        /// <param name="session">The session to query.</param>
        /// <param name="outDebugInfo">
        /// On success, receives the session debug info, or an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) if debugging is unsupported or disabled or on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on failure.
        /// <see cref="StatusCode.InvalidArgument"/> if <paramref name="session"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_session_get_debug_info(
            SessionHandle session, out SessionDebugInfoHandle outDebugInfo);

        /// <summary>
        /// Gets session debug info for the conversation's underlying session. The caller is
        /// responsible for releasing the returned handle using
        /// <see cref="SessionDebugInfoHandle.Dispose"/>.
        /// <para>
        /// If debugging is unsupported or disabled for the session, this succeeds and
        /// <paramref name="outDebugInfo"/> is set to an invalid handle (<see cref="LiteRTHandle.IsInvalid"/>).
        /// </para>
        /// </summary>
        /// <param name="conversation">The conversation to query.</param>
        /// <param name="outDebugInfo">
        /// On success, receives the session debug info, or an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) if debugging is unsupported or disabled or on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on failure.
        /// <see cref="StatusCode.InvalidArgument"/> if <paramref name="conversation"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_conversation_get_session_debug_info(
            ConversationHandle conversation, out SessionDebugInfoHandle outDebugInfo);

        /// <summary>
        /// Destroys a <c>LiteRtLmSessionDebugInfo</c> object.
        /// </summary>
        /// <param name="debugInfo">The session debug info object to destroy.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_experimental_session_debug_info_delete(
            IntPtr debugInfo);

        /// <summary>
        /// Gets the relative debug capture directory from a <c>LiteRtLmSessionDebugInfo</c>
        /// object (e.g. "litert_lm_debugger/0"), containing intermediate activation
        /// Safetensors dumps and token generation trace logs. The returned string is
        /// owned by the <paramref name="debugInfo"/> object and is valid only for its lifetime.
        /// </summary>
        /// <param name="debugInfo">The session debug info object.</param>
        /// <param name="outCaptureDir">
        /// On success, receives the relative capture directory string; set to
        /// <see cref="IntPtr.Zero"/> on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on failure.
        /// <see cref="StatusCode.InvalidArgument"/> if <paramref name="debugInfo"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_session_debug_info_get_capture_dir(
            SessionDebugInfoHandle debugInfo, out IntPtr outCaptureDir);
    }
}
