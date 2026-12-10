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
    /// LiteRT-LM ModelSync C API.
    /// </summary>
    public static class ModelSyncH
    {
        /// <summary>
        /// Streams a chunk of fetched bytes into <paramref name="writer"/> from inside a
        /// <see cref="ModelSyncRangeFetcherCallback"/>.
        /// </summary>
        /// <param name="writer">The writer handle passed to the fetcher callback.</param>
        /// <param name="data">
        /// Byte buffer to write (may be <see cref="IntPtr.Zero"/> only when
        /// <paramref name="size"/> is <c>0</c>).
        /// </param>
        /// <param name="size">Number of bytes to write from <paramref name="data"/>.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="writer"/> is invalid (or <paramref name="data"/> is
        /// <see cref="IntPtr.Zero"/> when <c>size &gt; 0</c>), or
        /// <see cref="StatusCode.DataLoss"/> if writing into the underlying sink fails.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_range_writer_write(
            ModelSyncRangeWriterHandle writer, IntPtr data, UIntPtr size);

        /// <summary>
        /// Records an optional diagnostic error message on <paramref name="writer"/> from inside a
        /// <see cref="ModelSyncRangeFetcherCallback"/>.
        /// <para>
        /// Setting an error message does not fail the fetch on its own; the callback must still
        /// return a non-OK <see cref="StatusCode"/>. Passing <see langword="null"/> for
        /// <paramref name="message"/> clears any previously recorded message on
        /// <paramref name="writer"/>.
        /// </para>
        /// </summary>
        /// <param name="writer">The writer handle passed to the fetcher callback.</param>
        /// <param name="message">
        /// NUL-terminated UTF-8 error message, or <see langword="null"/> to clear.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="writer"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_range_writer_set_error(
            ModelSyncRangeWriterHandle writer, [MarshalAs(UnmanagedType.LPUTF8Str)] string? message);

        /// <summary>
        /// Callback invoked by ModelSync to fetch a byte range starting at <paramref name="offset"/>
        /// of <paramref name="length"/> bytes (<c>[offset, offset + length)</c>).
        /// <para>
        /// Implementations must pass received byte chunks via
        /// <see cref="litert_lm_model_sync_range_writer_write"/> and return
        /// <see cref="StatusCode.Ok"/> on success or a non-OK <see cref="StatusCode"/> on failure
        /// (optionally calling <see cref="litert_lm_model_sync_range_writer_set_error"/> first).
        /// </para>
        /// </summary>
        /// <param name="offset">Byte offset of the start of the range to fetch.</param>
        /// <param name="length">Number of bytes to fetch starting from <paramref name="offset"/>.</param>
        /// <param name="writer">Opaque writer handle valid for the duration of the callback.</param>
        /// <param name="userData">Caller-supplied context pointer.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success or a non-OK <see cref="StatusCode"/>.
        /// </returns>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate StatusCode ModelSyncRangeFetcherCallback(
            ulong offset, ulong length, IntPtr writer, IntPtr userData); // Adopt writer as ModelSyncRangeWriterHandle

        // =============================================================================
        // Options
        // =============================================================================

        /// <summary>
        /// Creates ModelSync options initialized to the C++ engine defaults (the same
        /// defaults used when <see cref="ModelSyncOptionsHandle.Null"/> is passed for
        /// <c>options</c>).
        /// </summary>
        /// <param name="outOptions">
        /// On success, receives the newly created options handle, owned by the caller; release with
        /// <see cref="ModelSyncOptionsHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="outOptions"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_options_create(
            out ModelSyncOptionsHandle outOptions);

        /// <summary>
        /// Deletes a ModelSync options handle. Safe to call with <see cref="IntPtr.Zero"/>.
        /// </summary>
        /// <param name="options">The options handle to delete, or <see cref="IntPtr.Zero"/>.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_model_sync_options_delete(IntPtr options);

        /// <summary>
        /// Sets the change-ratio threshold (<c>0.0</c> to <c>1.0</c>) above which ModelSync falls
        /// back to a full download instead of differential slice assembly (default: <c>0.80</c>).
        /// Passing <c>0.0</c> disables threshold-based full-download fallback.
        /// </summary>
        /// <param name="options">The options handle to modify.</param>
        /// <param name="threshold">Ratio in <c>[0.0, 1.0]</c>.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="options"/> is invalid or <paramref name="threshold"/> is outside
        /// <c>[0.0, 1.0]</c> or <see cref="double.NaN"/>.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_options_set_full_download_threshold(
            ModelSyncOptionsHandle options, double threshold);

        /// <summary>
        /// Sets whether to delete the local model upfront before downloading when disk
        /// space is constrained (default: <see langword="false"/>).
        /// </summary>
        /// <param name="options">The options handle to modify.</param>
        /// <param name="clean">
        /// <see langword="true"/> to enable in-place cleanup on constrained storage.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="options"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_options_set_clean(
            ModelSyncOptionsHandle options, [MarshalAs(UnmanagedType.I1)] bool clean);

        /// <summary>
        /// Sets whether to verify available disk space before staging downloads
        /// (default: <see langword="true"/>).
        /// </summary>
        /// <param name="options">The options handle to modify.</param>
        /// <param name="checkDiskSpace">
        /// <see langword="true"/> to perform pre-flight disk space checks.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="options"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_options_set_check_disk_space(
            ModelSyncOptionsHandle options, [MarshalAs(UnmanagedType.I1)] bool checkDiskSpace);

        /// <summary>
        /// Sets whether <see cref="litert_lm_model_sync_cache_sync"/> falls back to an existing
        /// cached model when remote fetches fail with <see cref="StatusCode.Unavailable"/> or
        /// <see cref="StatusCode.DeadlineExceeded"/> (default: <see langword="true"/>).
        /// </summary>
        /// <param name="options">The options handle to modify.</param>
        /// <param name="allowOfflineFallback">
        /// <see langword="true"/> to allow offline cached fallback.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="options"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_options_set_allow_offline_fallback(
            ModelSyncOptionsHandle options, [MarshalAs(UnmanagedType.I1)] bool allowOfflineFallback);

        // =============================================================================
        // Sync Plan
        // =============================================================================

        /// <summary>
        /// Computes a sync plan comparing a local file against a remote fetcher.
        /// <para>
        /// A local model that is missing, unreadable, or has an invalid header is
        /// ignored rather than reported as an error: every section is then planned for
        /// download.
        /// </para>
        /// </summary>
        /// <param name="localModelPath">
        /// Path to the local <c>.litertlm</c> file (can be <see langword="null"/> or empty).
        /// </param>
        /// <param name="remoteFetcher">
        /// Remote <see cref="ModelSyncRangeFetcherCallback"/> function pointer.
        /// </param>
        /// <param name="userData">User context pointer passed to <paramref name="remoteFetcher"/>.</param>
        /// <param name="options">
        /// Optional configuration, or <see cref="ModelSyncOptionsHandle.Null"/> for defaults.
        /// </param>
        /// <param name="outPlan">
        /// On success, receives the newly allocated plan, owned by the caller; release with
        /// <see cref="ModelSyncPlanHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on
        /// failure (see <c>error_reporter.h</c>). <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="remoteFetcher"/> is <see cref="IntPtr.Zero"/>; otherwise the code of
        /// the error that prevented the plan from being computed (e.g. a failed range fetch or
        /// an invalid model header).
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_plan_create_from_file(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string? localModelPath,
            IntPtr /*ModelSyncRangeFetcherCallback*/ remoteFetcher, IntPtr userData,
            ModelSyncOptionsHandle options, out ModelSyncPlanHandle outPlan);

        /// <summary>
        /// Releases a sync plan handle. Safe to call with <see cref="IntPtr.Zero"/>.
        /// </summary>
        /// <param name="plan">The sync plan to delete, or <see cref="IntPtr.Zero"/>.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_model_sync_plan_delete(IntPtr plan);

        /// <summary>
        /// Gets whether the local model is already completely up-to-date with remote.
        /// </summary>
        /// <param name="plan">The sync plan to inspect.</param>
        /// <param name="outIsUpToDate">
        /// On success, receives <see langword="true"/> if nothing needs to be downloaded,
        /// <see langword="false"/> otherwise; not written on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="plan"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_plan_is_up_to_date(
            ModelSyncPlanHandle plan, [MarshalAs(UnmanagedType.I1)] out bool outIsUpToDate);

        /// <summary>
        /// Gets the total number of bytes to download over the network.
        /// </summary>
        /// <param name="plan">The sync plan to inspect.</param>
        /// <param name="outBytes">
        /// On success, receives the number of bytes; not written on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="plan"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_plan_get_bytes_to_download(
            ModelSyncPlanHandle plan, out ulong outBytes);

        /// <summary>
        /// Gets the total number of bytes to reuse from the local model.
        /// </summary>
        /// <param name="plan">The sync plan to inspect.</param>
        /// <param name="outBytes">
        /// On success, receives the number of bytes; not written on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="plan"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_plan_get_bytes_to_reuse(
            ModelSyncPlanHandle plan, out ulong outBytes);

        /// <summary>
        /// Gets the total size of the remote model in bytes.
        /// </summary>
        /// <param name="plan">The sync plan to inspect.</param>
        /// <param name="outBytes">
        /// On success, receives the size in bytes; not written on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="plan"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_plan_get_total_remote_size(
            ModelSyncPlanHandle plan, out ulong outBytes);

        /// <summary>
        /// Gets a human-readable summary of the sync plan.
        /// </summary>
        /// <param name="plan">The sync plan to format.</param>
        /// <param name="outFormattedString">
        /// On success, receives the NUL-terminated summary. The string is owned by
        /// <paramref name="plan"/> and is valid until <paramref name="plan"/> is deleted.
        /// Set to <see cref="IntPtr.Zero"/> on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="plan"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_plan_format(
            ModelSyncPlanHandle plan, out IntPtr outFormattedString);

        // =============================================================================
        // Execution & Cache Management
        // =============================================================================

        /// <summary>
        /// Synchronizes <paramref name="localModelPath"/> against <paramref name="remoteFetcher"/>,
        /// writing the result to <paramref name="outputModelPath"/>. If
        /// <paramref name="localModelPath"/> equals <paramref name="outputModelPath"/>, updates
        /// in-place atomically.
        /// </summary>
        /// <param name="localModelPath">
        /// Path to the local <c>.litertlm</c> file to reuse unchanged sections from (can be
        /// <see langword="null"/> or empty).
        /// </param>
        /// <param name="outputModelPath">
        /// Path that the synchronized model is written to; must not be <see langword="null"/> or
        /// empty.
        /// </param>
        /// <param name="remoteFetcher">
        /// Remote <see cref="ModelSyncRangeFetcherCallback"/> function pointer.
        /// </param>
        /// <param name="userData">User context pointer passed to <paramref name="remoteFetcher"/>.</param>
        /// <param name="options">
        /// Optional configuration, or <see cref="ModelSyncOptionsHandle.Null"/> for defaults.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on
        /// failure (see <c>error_reporter.h</c>). <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="outputModelPath"/> is <see langword="null"/> or empty, or
        /// <paramref name="remoteFetcher"/> is <see cref="IntPtr.Zero"/>; otherwise the code of the
        /// error that stopped the update.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_update(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string? localModelPath,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string outputModelPath,
            IntPtr /*ModelSyncRangeFetcherCallback*/ remoteFetcher,
            IntPtr userData, ModelSyncOptionsHandle options);

        /// <summary>
        /// High-level cache manager: checks <paramref name="cacheDir"/> for
        /// <paramref name="modelId"/>, differentially updates it, and returns an opaque
        /// <see cref="ModelSyncResultHandle"/> containing the cached model path.
        /// <para>
        /// If <c>allow_offline_fallback</c> is enabled (the default) and
        /// <paramref name="remoteFetcher"/> fails with <see cref="StatusCode.Unavailable"/> or
        /// <see cref="StatusCode.DeadlineExceeded"/>, returns <see cref="StatusCode.Ok"/> with a
        /// result pointing to the existing cached model path if a cached file with a valid
        /// LiteRT-LM header already exists on disk.
        /// </para>
        /// </summary>
        /// <param name="cacheDir">
        /// Directory that holds the cached models; created if it does not exist. Must not be
        /// <see langword="null"/> or empty.
        /// </param>
        /// <param name="modelId">
        /// Identifier of the model within <paramref name="cacheDir"/>; must not be
        /// <see langword="null"/> or empty.
        /// </param>
        /// <param name="remoteFetcher">
        /// Remote <see cref="ModelSyncRangeFetcherCallback"/> function pointer.
        /// </param>
        /// <param name="userData">User context pointer passed to <paramref name="remoteFetcher"/>.</param>
        /// <param name="options">
        /// Optional configuration, or <see cref="ModelSyncOptionsHandle.Null"/> for defaults.
        /// </param>
        /// <param name="outResult">
        /// On success, receives a newly allocated result handle, owned by the caller; release with
        /// <see cref="ModelSyncResultHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on
        /// failure (see <c>error_reporter.h</c>). <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="cacheDir"/> or <paramref name="modelId"/> is <see langword="null"/> or
        /// empty, or <paramref name="remoteFetcher"/> is <see cref="IntPtr.Zero"/>;
        /// <see cref="StatusCode.ResourceExhausted"/> if disk space is insufficient (when
        /// <c>check_disk_space</c> is enabled); otherwise the code of the error that stopped the
        /// sync.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_cache_sync(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string cacheDir,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string modelId,
            IntPtr /*ModelSyncRangeFetcherCallback*/ remoteFetcher,
            IntPtr userData, ModelSyncOptionsHandle options,
            out ModelSyncResultHandle outResult);

        /// <summary>
        /// Releases a sync result handle. Safe to call with <see cref="IntPtr.Zero"/>.
        /// </summary>
        /// <param name="result">The sync result to delete, or <see cref="IntPtr.Zero"/>.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_model_sync_result_delete(IntPtr result);

        /// <summary>
        /// Gets the filesystem path of the synchronized cached model file.
        /// </summary>
        /// <param name="result">The sync result to inspect.</param>
        /// <param name="outCachedPath">
        /// On success, receives a NUL-terminated UTF-8 path owned by <paramref name="result"/> and
        /// valid until <paramref name="result"/> is deleted. Set to <see cref="IntPtr.Zero"/> on
        /// failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="result"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_model_sync_result_get_cached_path(
            ModelSyncResultHandle result, out IntPtr outCachedPath);
    }
}