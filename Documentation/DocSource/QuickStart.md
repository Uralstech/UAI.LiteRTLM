# Quick Start

The example code in this quick start guide is provided for educational and demonstration purposes only.
It may not represent best practices for production use.

## Aim

UAI.LiteRTLM aims to provide a 1:1 low-level P/Invoke interface with the LiteRT-LM C API at its core, and provide an OOP-oriented wrapper for a high-level API.

### Prebuilt Binaries

While UAI.LiteRTLM aims to support all platforms supported by LiteRT-LM, it currently only includes prebuilt native binaries for a
subset of them, depending on the package version. The package aims to provide LiteRT-LM binaries without C patches when possible and
build the default `c:litert-lm` Bazel target with platform-specific command-line arguments. The build scripts for all platforms are
available in [`Native/`](https://github.com/Uralstech/UAI.LiteRTLM/blob/master/Native). Please note that the scripts may apply patches
to the LiteRT-LM submodule's working tree during execution. These patches are reverted on a successful build. You can build your own
binaries for additional platforms and include them in your project's `Plugins` directory, and UAI.LiteRTLM should use them as-is
for that platform. Build script contributions are always welcome!

### API

The package API is roughly split into two parts: the [low-level](~/api/Uralstech.UAI.LiteRTLM.Native.yml) API and the [high-level](~/api/Uralstech.UAI.LiteRTLM.yml) API.

#### Low-level API

The low-level API, exposed by various static classes, is a simple P/Invoke wrapper around all functions exposed by the LiteRT-LM C API.
It works directly with SafeHandle derivatives and `MonoPInvokeCallback`s, so using this API requires you to manage native resources yourself.

There's no error handling in the low level API. All native methods return a `StatusCode` indicating success or failure.

#### High-level API

The high-level API is a collection of classes that wrap all native structures and handles defined by the
native API and implement `IDisposable`. References, callbacks, and threading are handled automatically, and some wrappers also
provide additional abstractions to make them easier to use.

Only two features wrapped by the native API are **not** exposed by the managed API:
You cannot pass custom additional data to ModelSync remote fetchers and to streamed LLM operations
because the wrappers use their own data to track managed callbacks.

The high-level API wraps all failures into `LiteRTLMException`s, including messages from the native plugin.
Technically, all native functions can fail, so every operation *can* throw a `LiteRTLMException`.

### Compatibility Table

| UAI.LiteRTLM     | LiteRT-LM                      | Included Platforms                                                                | Included Accelerators                                                     |
| ---------------- | ------------------------------ | --------------------------------------------------------------------------------- | ------------------------------------------------------------------------- |
| 3.0.0            | v0.20.2 (`5a1cfa1`)            | Android (arm64)<br/>macOS (arm64)<br/>iOS (arm64, sim_arm64)<br/>Windows (x64)    | CPU<br/>OpenCL/GL (Android)<br/>Metal (macOS, iOS)<br/>WebGPU (Windows)   |
| 3.0.0-preview.5  | v0.20.2 (`5a1cfa1`)            | Android (arm64)<br/>macOS (arm64)<br/>iOS (arm64, sim_arm64)<br/>Windows (x64)    | CPU<br/>OpenCL/GL (Android)<br/>Metal (macOS, iOS)<br/>WebGPU (Windows)   |
| 3.0.0-preview.4  | v0.20.1 (`e88157c`)            | Android (arm64)<br/>macOS (arm64)<br/>iOS (arm64, sim_arm64)<br/>Windows (x64)    | CPU<br/>OpenCL/GL (Android)<br/>Metal (iOS)<br/>WebGPU (Windows, macOS)   |
| 3.0.0-preview.3  | v0.20.1 (`12e5b65`)            | Android (arm64)<br/>macOS (arm64)<br/>iOS (arm64, sim_arm64)<br/>Windows (x64)    | CPU<br/>OpenCL/GL (Android)<br/>Metal (iOS)<br/>WebGPU (Windows, macOS)   |
| 3.0.0-preview.2  | v0.20.0 (`95df4c2`)            | Android (arm64)<br/>macOS (arm64)<br/>iOS (arm64, sim_arm64)<br/>Windows (x64)    | CPU<br/>OpenCL/GL (Android)<br/>Metal (iOS)<br/>WebGPU (Windows, macOS)   |
| 3.0.0-preview.1  | v0.19.1 (`7a03724`)            | Android (arm64)<br/>macOS (arm64)<br/>iOS (arm64, sim_arm64)<br/>Windows (x64)    | CPU<br/>OpenCL (Android)<br/>Metal (macOS, iOS)<br/>WebGPU (Windows)      |

#### LiteRT-LM Notes

# [v0.20.2](#tab/litert-lm-notes-v0202)

There are no patches for this release.

This package version does not contain Linux binaries. You can build your own or use these untested ones,
built from [GitHub actions](https://github.com/Uralstech/UAI.LiteRTLM/actions/workflows/build-artifacts.yml):
- [v0.20.2 (`5a1cfa1`), x64+WebGPU](https://github.com/Uralstech/UAI.LiteRTLM/actions/runs/48468423682/artifacts/16365196345)

# [v0.20.1](#tab/litert-lm-notes-v0201)

- Patched to fix [`C API build fails on Windows due to #if directives inside LITERT_LM_C_ASSIGN_OR_RETURN in engine.cc`](https://github.com/google-ai-edge/LiteRT-LM/issues/4891).
- Uses WebGPU instead of Metal on macOS due to [`Gemma 4 E2B fails on Metal GPU backend with out-of-bounds buffer indices (31, 32)`](https://github.com/google-ai-edge/LiteRT-LM/issues/4886).
- (`12e5b65`) Patched to fix [`C API build fails for Android on macOS due to ml_drift BUILD path resolution failure`](https://github.com/google-ai-edge/LiteRT-LM/issues/4964).
- (`12e5b65`) Patched to fix [`C API build fails on Windows due to ml_drift narrowing conversion errors`](https://github.com/google-ai-edge/LiteRT-LM/issues/4942).

> [Patch file (`e88157c`)](https://github.com/Uralstech/UAI.LiteRTLM/blob/master/Native/Patches/v0.20.1-rev.1.patch)<br/>
> [Patch file (`12e5b65`)](https://github.com/Uralstech/UAI.LiteRTLM/blob/master/Native/Patches/v0.20.1.patch)

This package version does not contain Linux binaries. You can build your own or use these untested ones,
built from [GitHub actions](https://github.com/Uralstech/UAI.LiteRTLM/actions/workflows/build-artifacts.yml):
- [v0.20.1 (`e88157c`), x64+WebGPU](https://github.com/Uralstech/UAI.LiteRTLM/actions/runs/48412977867/artifacts/16340902323)

# [v0.20.0](#tab/litert-lm-notes-v0200)

- Patched to fix [`C API build fails on Windows due to #if directives inside LITERT_LM_C_ASSIGN_OR_RETURN in engine.cc`](https://github.com/google-ai-edge/LiteRT-LM/issues/4891).
- Uses WebGPU instead of Metal on macOS due to [`Gemma 4 E2B fails on Metal GPU backend with out-of-bounds buffer indices (31, 32)`](https://github.com/google-ai-edge/LiteRT-LM/issues/4886).

> [Patch file](https://github.com/Uralstech/UAI.LiteRTLM/blob/master/Native/Patches/v0.20.0.patch)

# [v0.19.1](#tab/litert-lm-notes-v0191)

- GPU sampling disabled for Windows by patch to fix [`New GPU sampler architecture causes all decoding to fail on built C API builds on Windows`](https://github.com/google-ai-edge/LiteRT-LM/issues/4613).
- `libwebgpu_dawn` packaged for Android and macOS due to [`macOS and Android C API builds have hard dependency on libwebgpu_dawn`](https://github.com/google-ai-edge/LiteRT-LM/issues/4611).

> [Patch file](https://github.com/Uralstech/UAI.LiteRTLM/blob/master/Native/Patches/v0.19.1.patch)

---

## Android GPU Acceleration

To improve GPU acceleration on Android, add the following to the `<application>` section of your `AndroidManifest.xml` to enable OpenCL:

```xml
<uses-native-library android:name="libvndksupport.so" android:required="false"/>
<uses-native-library android:name="libOpenCL.so" android:required="false"/>
```

## NuGet Package / .NET 6+

Because the main package includes some Unity-specific workarounds, using the NuGet package requires a small amount of additional setup.
**Before using any other UAI.LiteRTLM API**, call `LiteRTLM.LoadNativeLibraries()` to pre-load the native libraries.
You only need to call this method once; subsequent calls are no-ops.

## Example Script

As previously mentioned, the high-level API is mostly a 1:1 object-oriented wrapper of the LiteRT-LM C API.
You can view the documentation mainly through the reference manual.

The following example demonstrates a streamed single-turn conversation using the high-level API, including benchmark collection.

```csharp
using Uralstech.UAI.LiteRTLM;

private async Awaitable RunConversation()
{
    // For .NET 6+ : Remember to always call this before any other LiteRT-LM API!
    // LiteRTLM.LoadNativeLibraries()

    LiteRTLM.SetMinLogLevel(LogSeverity.Info);
    
    string modelPath = Path.Join(Application.persistentDataPath, "model.litertlm");
    string cacheDir = Path.Join(Application.temporaryCachePath, "modelCache");
    Directory.CreateDirectory(cacheDir);
    
    // Speculative decoding performs badly on WebGPU on Windows.
    bool isWindows = Application.platform is RuntimePlatform.WindowsEditor
                                          or RuntimePlatform.WindowsPlayer
                                          or RuntimePlatform.WindowsServer;
    
    bool supportsSpeculativeDecoding;
    using (ModelInfo modelCapabilities = new(modelPath))
        supportsSpeculativeDecoding = modelCapabilities.HasSpeculativeDecodingSupport();

    using SpeculativeDecodingConfig speculativeDecodingConfig = new();
    speculativeDecodingConfig.SetMode(!isWindows && supportsSpeculativeDecoding 
        ? SpeculativeDecodingMode.On : SpeculativeDecodingMode.Off);
    
    using EngineSettings engineSettings = new(modelPath, BackendNames.GPU);
    engineSettings.SetSpeculativeDecodingConfig(speculativeDecodingConfig);
    engineSettings.SetCacheDir(cacheDir);
    engineSettings.EnableBenchmark();
    
    using Engine engine = new(engineSettings);
    using ThinkingConfig thinkingConfig = new();
    thinkingConfig.SetEnableThinking(false);
    
    using ConversationConfig conversationConfig = new();
    conversationConfig.SetThinkingConfig(thinkingConfig);
    
    using Conversation conversation = new(engine, conversationConfig);
    Debug.Log("Engine and conversation created.");

    const string message = "{\"role\":\"user\",\"content\":\"What is the tallest building in the world?\"}";
    TaskCompletionSource<bool> completionSource = new();

    void OnChunk(StreamChunk chunk)
    {
        Debug.Log("Got chunk:"
                  + $"\n\tText: {chunk.GetText()}"
                  + $"\n\tIsFinal: {chunk.IsFinal()}"
                  + $"\n\tError: {chunk.GetError()}"
        );

        if (chunk.IsFinal())
            completionSource.TrySetResult(true);
    }
    
    conversation.SendMessageStream(OnChunk, message);
    await completionSource.Task;
    
    using BenchmarkInfo? benchmarkInfo = conversation.GetBenchmarkInfo();
    if (benchmarkInfo == null)
    {
        Debug.Log("No benchmark info found.");
        return;
    }

    IReadOnlyList<BenchmarkInfo.Turn> prefillTurns = benchmarkInfo.GetPrefillTurns();
    IReadOnlyList<BenchmarkInfo.Turn> decodeTurns = benchmarkInfo.GetDecodeTurns();
    
    Debug.Log("Benchmark info:"
              + $"\n\tInitialization time: {benchmarkInfo.GetTotalInitTime()}"
              + $"\n\tTime to first token: {benchmarkInfo.GetTimeToFirstToken()}"
              + $"\n\tPrefill tokens per second: {prefillTurns[0].TokensPerSecond}, for total: {prefillTurns[0].TokenCount} tokens"
              + $"\n\tDecode tokens per second: {decodeTurns[0].TokensPerSecond}, for total: {decodeTurns[0].TokenCount} tokens"
    );
}
```