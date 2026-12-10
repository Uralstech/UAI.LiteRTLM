// Copyright 2026 URAV ADVANCED LEARNING SYSTEMS PRIVATE LIMITED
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
using Uralstech.UAI.LiteRTLM.Omni.Native;

#nullable enable
namespace Uralstech.UAI.LiteRTLM.Omni
{
    /// <summary>
    /// Writer passed to a <see cref="ModelSyncRangeFetcherCallback"/> to stream fetched bytes into the sync engine
    /// and optionally record an error message; valid only for the duration of the callback.
    /// </summary>
    public sealed class ModelSyncRangeWriter : LiteRTLMWrapper<ModelSyncRangeWriterHandle>
    {
        internal ModelSyncRangeWriter(ModelSyncRangeWriterHandle handle)
        {
            SetHandle(handle);
            GC.SuppressFinalize(this);
        }

        /// <summary>Streams a chunk of fetched bytes into the sync engine.</summary>
        /// <param name="data">Byte buffer to write.</param>
        public unsafe void Write(ReadOnlySpan<byte> data)
        {
            LockedExecute(data, static (dataSpan, handle) =>
            {
                fixed (byte* dataPtr = dataSpan)
                {
                    return ModelSyncH.litert_lm_model_sync_range_writer_write(
                        handle, (IntPtr)dataPtr, (UIntPtr)dataSpan.Length);
                }
            });
        }

        /// <summary>Streams a chunk of fetched bytes from a native buffer into the sync engine.</summary>
        /// <param name="data">
        /// Byte buffer to write (may be <see cref="IntPtr.Zero"/> only when <paramref name="size"/> is <c>0</c>).
        /// </param>
        /// <param name="size">Number of bytes to write from <paramref name="data"/>.</param>
        public void Write(IntPtr data, UIntPtr size) =>
            LockedExecute(handle => ModelSyncH.litert_lm_model_sync_range_writer_write(handle, data, size));

        /// <summary>
        /// Records an optional diagnostic error message on this writer, or clears it when
        /// <paramref name="message"/> is <see langword="null"/>.
        /// </summary>
        /// <remarks>
        /// Setting an error message does not fail the fetch on its own; the callback must still return
        /// a non-OK <see cref="StatusCode"/>.
        /// </remarks>
        /// <param name="message">UTF-8 error message, or <see langword="null"/> to clear.</param>
        public void SetError(string? message) =>
            LockedExecute(handle => ModelSyncH.litert_lm_model_sync_range_writer_set_error(handle, message));
    }

    /// <summary>Configuration options for LiteRT LM ModelSync operations.</summary>
    public sealed class ModelSyncOptions : LiteRTLMWrapper<ModelSyncOptionsHandle>
    {
        /// <summary>Creates ModelSync options initialized to the C++ engine defaults.</summary>
        public ModelSyncOptions()
        {
            LiteRTLMException.Check(
                ModelSyncH.litert_lm_model_sync_options_create(out ModelSyncOptionsHandle handle));
            SetHandle(handle);
        }

        /// <summary>
        /// Sets the change-ratio threshold (<c>0.0</c> to <c>1.0</c>) above which ModelSync falls back
        /// to a full download instead of differential slice assembly (default: <c>0.80</c>).
        /// Passing <c>0.0</c> disables threshold-based full-download fallback.
        /// </summary>
        /// <param name="threshold">Ratio in <c>[0.0, 1.0]</c>.</param>
        public void SetFullDownloadThreshold(double threshold) =>
            LockedExecute(handle => ModelSyncH.litert_lm_model_sync_options_set_full_download_threshold(handle, threshold));

        /// <summary>
        /// Sets whether to delete the local model upfront before downloading when disk space is constrained
        /// (default: <see langword="false"/>).
        /// </summary>
        /// <param name="clean"><see langword="true"/> to enable in-place cleanup on constrained storage.</param>
        public void SetClean(bool clean) =>
            LockedExecute(handle => ModelSyncH.litert_lm_model_sync_options_set_clean(handle, clean));

        /// <summary>
        /// Sets whether to verify available disk space before staging downloads (default: <see langword="true"/>).
        /// </summary>
        /// <param name="checkDiskSpace"><see langword="true"/> to perform pre-flight disk space checks.</param>
        public void SetCheckDiskSpace(bool checkDiskSpace) =>
            LockedExecute(handle => ModelSyncH.litert_lm_model_sync_options_set_check_disk_space(handle, checkDiskSpace));

        /// <summary>
        /// Sets whether <see cref="ModelSync.CacheSync"/> falls back to an existing cached model when
        /// remote fetches fail with <see cref="StatusCode.Unavailable"/> or <see cref="StatusCode.DeadlineExceeded"/>
        /// (default: <see langword="true"/>).
        /// </summary>
        /// <param name="allowOfflineFallback"><see langword="true"/> to allow offline cached fallback.</param>
        public void SetAllowOfflineFallback(bool allowOfflineFallback) =>
            LockedExecute(handle => ModelSyncH.litert_lm_model_sync_options_set_allow_offline_fallback(handle, allowOfflineFallback));
    }

    /// <summary>Computed synchronization plan comparing a local model file against a remote source.</summary>
    public sealed class ModelSyncPlan : LiteRTLMWrapper<ModelSyncPlanHandle>
    {
        /// <summary>Computes a sync plan comparing a local file against a remote fetcher.</summary>
        /// <param name="localModelPath">Path to the local <c>.litertlm</c> file (can be <see langword="null"/> or empty).</param>
        /// <param name="remoteFetcher">Callback invoked to fetch remote byte ranges.</param>
        /// <param name="options">Optional configuration, or <see langword="null"/> for defaults.</param>
        public ModelSyncPlan(
            string? localModelPath,
            ModelSyncRangeFetcherCallback remoteFetcher,
            ModelSyncOptions? options = null)
        {
            ModelSyncRangeFetcherCallbackHandler.ExecuteWithCallback(remoteFetcher, userData =>
            {
                LiteRTLMException.Check(
                    ModelSyncH.litert_lm_model_sync_plan_create_from_file(localModelPath,
                        ModelSyncRangeFetcherCallbackHandler.GetGlobalCallbackListenerPtr(),
                        userData, options?.DangerousGetHandle() ?? ModelSyncOptionsHandle.Null,
                        out ModelSyncPlanHandle handle));
                SetHandle(handle);
                GC.KeepAlive(options);
                return StatusCode.Ok;
            });
        }

        /// <summary>Gets whether the local model is already completely up-to-date with remote.</summary>
        public bool IsUpToDate() =>
            LockedExecute(handle => (ModelSyncH.litert_lm_model_sync_plan_is_up_to_date(handle, out bool isUpToDate), isUpToDate));

        /// <summary>Gets the total number of bytes to download over the network.</summary>
        public ulong GetBytesToDownload() =>
            LockedExecute(handle => (ModelSyncH.litert_lm_model_sync_plan_get_bytes_to_download(handle, out ulong bytes), bytes));

        /// <summary>Gets the total number of bytes to reuse from the local model.</summary>
        public ulong GetBytesToReuse() =>
            LockedExecute(handle => (ModelSyncH.litert_lm_model_sync_plan_get_bytes_to_reuse(handle, out ulong bytes), bytes));

        /// <summary>Gets the total size of the remote model in bytes.</summary>
        public ulong GetTotalRemoteSize() =>
            LockedExecute(handle => (ModelSyncH.litert_lm_model_sync_plan_get_total_remote_size(handle, out ulong bytes), bytes));

        /// <summary>Gets a human-readable summary of the sync plan.</summary>
        public string? Format() =>
            LockedExecute(handle =>
            {
                StatusCode result = ModelSyncH.litert_lm_model_sync_plan_format(handle, out IntPtr strPtr);
                string? str = result is StatusCode.Ok && strPtr != IntPtr.Zero
                    ? Marshal.PtrToStringUTF8(strPtr) : null;

                return (result, str);
            });
    }

    /// <summary>Outcome of a <see cref="ModelSync.CacheSync"/> operation.</summary>
    public sealed class ModelSyncResult : LiteRTLMWrapper<ModelSyncResultHandle>
    {
        internal ModelSyncResult(ModelSyncResultHandle handle)
        {
            SetHandle(handle);
        }

        /// <summary>Gets the filesystem path of the synchronized cached model file.</summary>
        public string? GetCachedPath() =>
            LockedExecute(handle =>
            {
                StatusCode result = ModelSyncH.litert_lm_model_sync_result_get_cached_path(handle, out IntPtr pathPtr);
                string? path = result is StatusCode.Ok && pathPtr != IntPtr.Zero
                    ? Marshal.PtrToStringUTF8(pathPtr) : null;
                
                return (result, path);
            });
    }

    /// <summary>High-level LiteRT-LM ModelSync operations.</summary>
    public static class ModelSync
    {
        /// <summary>
        /// Synchronizes <paramref name="localModelPath"/> against <paramref name="remoteFetcher"/>,
        /// writing the result to <paramref name="outputModelPath"/>. If <paramref name="localModelPath"/>
        /// equals <paramref name="outputModelPath"/>, updates in-place atomically.
        /// </summary>
        /// <param name="localModelPath">
        /// Path to the local <c>.litertlm</c> file to reuse unchanged sections from (can be <see langword="null"/> or empty).
        /// </param>
        /// <param name="outputModelPath">
        /// Path that the synchronized model is written to; must not be <see langword="null"/> or empty.
        /// </param>
        /// <param name="remoteFetcher">Callback invoked to fetch remote byte ranges.</param>
        /// <param name="options">Optional configuration, or <see langword="null"/> for defaults.</param>
        public static void Update(
            string? localModelPath,
            string outputModelPath,
            ModelSyncRangeFetcherCallback remoteFetcher,
            ModelSyncOptions? options = null) =>
            ModelSyncRangeFetcherCallbackHandler.ExecuteWithCallback(remoteFetcher, userData =>
            {
                LiteRTLMException.Check(
                    ModelSyncH.litert_lm_model_sync_update(localModelPath, outputModelPath,
                        ModelSyncRangeFetcherCallbackHandler.GetGlobalCallbackListenerPtr(),
                        userData, options?.DangerousGetHandle() ?? ModelSyncOptionsHandle.Null));
                GC.KeepAlive(options);
                return StatusCode.Ok;
            });

        /// <summary>
        /// Checks <paramref name="cacheDir"/> for <paramref name="modelId"/>, differentially updates it,
        /// and returns a <see cref="ModelSyncResult"/> containing the cached model path.
        /// </summary>
        /// <param name="cacheDir">
        /// Directory that holds the cached models; created if it does not exist. Must not be <see langword="null"/> or empty.
        /// </param>
        /// <param name="modelId">Identifier of the model within <paramref name="cacheDir"/>; must not be <see langword="null"/> or empty.</param>
        /// <param name="remoteFetcher">Callback invoked to fetch remote byte ranges.</param>
        /// <param name="options">Optional configuration, or <see langword="null"/> for defaults.</param>
        /// <returns>The sync result, owned by the caller.</returns>
        public static ModelSyncResult CacheSync(
            string cacheDir,
            string modelId,
            ModelSyncRangeFetcherCallback remoteFetcher,
            ModelSyncOptions? options = null) =>
            ModelSyncRangeFetcherCallbackHandler.ExecuteWithCallback(remoteFetcher, userData =>
            {
                LiteRTLMException.Check(
                    ModelSyncH.litert_lm_model_sync_cache_sync(cacheDir, modelId,
                        ModelSyncRangeFetcherCallbackHandler.GetGlobalCallbackListenerPtr(),
                        userData, options?.DangerousGetHandle() ?? ModelSyncOptionsHandle.Null,
                        out ModelSyncResultHandle handle));
                GC.KeepAlive(options);
                return new ModelSyncResult(handle);
            });
    }
}