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
    public static class DecisionEngineH
    {
        /// <summary>
        /// Creates a LiteRT LM Decision Engine that scores the options with the LLM
        /// configured in <paramref name="engineSettings"/>.
        /// </summary>
        /// <param name="engineSettings">
        /// The engine settings, e.g. created with <see cref="EngineH.litert_lm_engine_settings_create"/>.
        /// The settings are copied; the caller keeps ownership and may dispose them after this call returns.
        /// </param>
        /// <param name="outEngine">
        /// On success, receives the created engine, owned by the caller; release with
        /// <see cref="DecisionEngineHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on failure.
        /// <see cref="StatusCode.InvalidArgument"/> if <paramref name="engineSettings"/> is invalid;
        /// otherwise the code of the error that prevented the engine from being created (e.g. the
        /// model file could not be opened).
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_engine_create(
            EngineSettingsHandle engineSettings, out DecisionEngineHandle outEngine);

        /// <summary>
        /// Creates a LiteRT LM Decision Engine sharing an existing <see cref="EngineHandle"/>'s
        /// weights, tokenizer, and executor.
        /// <para>
        /// Like sessions and conversations, the created decision engine MUST be destroyed before
        /// <paramref name="engine"/>. <paramref name="engine"/> may still be used for generative
        /// sessions meanwhile. The underlying engine runs the work of all its sessions one at a
        /// time, so decisions and generative sessions on the same engine may wait for each other.
        /// </para>
        /// </summary>
        /// <param name="engine">An initialized <see cref="EngineHandle"/>.</param>
        /// <param name="outEngine">
        /// On success, receives the created decision engine, owned by the caller; release with
        /// <see cref="DecisionEngineHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on failure.
        /// <see cref="StatusCode.InvalidArgument"/> if <paramref name="engine"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_engine_create_from_engine(
            EngineHandle engine, out DecisionEngineHandle outEngine);

        /// <summary>
        /// Destroys a LiteRT LM Decision Engine.
        /// </summary>
        /// <param name="engine">The engine to destroy. <see cref="IntPtr.Zero"/> is a no-op.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_experimental_decision_engine_delete(IntPtr engine);

        /// <summary>
        /// Answers the questions of <paramref name="request"/> about <paramref name="inputs"/>.
        /// </summary>
        /// <remarks>
        /// The request is validated here:
        /// <list type="bullet">
        /// <item><description>It has 1 to 1000 questions with unique IDs of 1 to 64 characters in <c>[A-Za-z0-9_-]</c>, and non-empty instructions.</description></item>
        /// <item><description>A choice question has 2 to 26 options with unique IDs. An option ID is non-empty, at most 128 bytes, with no control characters and no leading or trailing whitespace.</description></item>
        /// <item><description>A score question has 2 to 26 non-empty level descriptions.</description></item>
        /// <item><description>The temperature, if set, is finite and &gt; 0.</description></item>
        /// </list>
        /// </remarks>
        /// <param name="engine">The decision engine.</param>
        /// <param name="inputs">
        /// The shared input, as an array of <paramref name="numInputs"/> input data pointers.
        /// Text inputs are joined with newlines. Image and audio inputs are not supported yet.
        /// </param>
        /// <param name="numInputs">The number of inputs; must be at least 1.</param>
        /// <param name="request">The questions to answer. Not modified; it may be reused.</param>
        /// <param name="outResponse">
        /// On success, receives the answers, owned by the caller; release with
        /// <see cref="DecisionResponseHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or another <see cref="StatusCode"/> on failure:
        /// <see cref="StatusCode.InvalidArgument"/> if <paramref name="engine"/> or <paramref name="request"/>
        /// is invalid, <paramref name="inputs"/> is <see langword="null"/> while <paramref name="numInputs"/>
        /// is non-zero, there is no non-empty text input, or the request breaks one of the rules above;
        /// <see cref="StatusCode.Unimplemented"/> if a question has more than 26 options or levels, or if an
        /// input is an image or audio; <see cref="StatusCode.ResourceExhausted"/> if the prompt of a question
        /// does not fit in the context window of the model; otherwise the code of the runtime error that
        /// prevented the decision.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_engine_decide(
            DecisionEngineHandle engine, IntPtr[] inputs, // GC.KeepAlive the InputDataHandle[]
            UIntPtr numInputs, DecisionRequestHandle request,
            out DecisionResponseHandle outResponse);

        // -----------------------------------------------------------------------------
        // Decision question
        // -----------------------------------------------------------------------------

        /// <summary>
        /// Creates a noul (true or false) question. Optional descriptions for the true
        /// and false outcomes can be configured with
        /// <see cref="litert_lm_experimental_decision_question_set_true_description"/> and
        /// <see cref="litert_lm_experimental_decision_question_set_false_description"/>.
        /// </summary>
        /// <param name="id">The question ID, a NUL-terminated string.</param>
        /// <param name="instructions">The question, guidelines or rubric to evaluate.</param>
        /// <param name="outQuestion">
        /// On success, receives the created question, owned by the caller; release with
        /// <see cref="DecisionQuestionHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="id"/> or <paramref name="instructions"/> is <see langword="null"/>.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_question_create_noul(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string id,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string instructions,
            out DecisionQuestionHandle outQuestion);

        /// <summary>
        /// Creates a choice question over mutually exclusive options. Add options with
        /// <see cref="litert_lm_experimental_decision_question_add_option"/>.
        /// </summary>
        /// <param name="id">The question ID, a NUL-terminated string.</param>
        /// <param name="instructions">The question, guidelines or rubric to evaluate.</param>
        /// <param name="outQuestion">
        /// On success, receives the created question, owned by the caller; release with
        /// <see cref="DecisionQuestionHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="id"/> or <paramref name="instructions"/> is <see langword="null"/>.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_question_create_choice(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string id,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string instructions,
            out DecisionQuestionHandle outQuestion);

        /// <summary>
        /// Creates a score question over ordered levels. Add levels from lowest to
        /// highest with <see cref="litert_lm_experimental_decision_question_add_level"/>.
        /// </summary>
        /// <param name="id">The question ID, a NUL-terminated string.</param>
        /// <param name="instructions">The question, guidelines or rubric to evaluate.</param>
        /// <param name="outQuestion">
        /// On success, receives the created question, owned by the caller; release with
        /// <see cref="DecisionQuestionHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="id"/> or <paramref name="instructions"/> is <see langword="null"/>.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_question_create_score(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string id,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string instructions,
            out DecisionQuestionHandle outQuestion);

        /// <summary>
        /// Destroys a decision question.
        /// </summary>
        /// <param name="question">The question to destroy. <see cref="IntPtr.Zero"/> is a no-op.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_experimental_decision_question_delete(IntPtr question);

        /// <summary>
        /// Sets the optional description of when the answer of a noul question is true,
        /// shown to the model as the true option. Passing <see langword="null"/> or "" clears it.
        /// </summary>
        /// <param name="question">The noul question to modify.</param>
        /// <param name="description">
        /// Optional description of when the answer is true, or <see langword="null"/> to clear.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="question"/> is invalid or is not a noul question (leaving
        /// <paramref name="question"/> unchanged).
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_question_set_true_description(
            DecisionQuestionHandle question, [MarshalAs(UnmanagedType.LPUTF8Str)] string? description);

        /// <summary>
        /// Sets the optional description of when the answer of a noul question is false,
        /// shown to the model as the false option. Passing <see langword="null"/> or "" clears it.
        /// </summary>
        /// <param name="question">The noul question to modify.</param>
        /// <param name="description">
        /// Optional description of when the answer is false, or <see langword="null"/> to clear.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="question"/> is invalid or is not a noul question (leaving
        /// <paramref name="question"/> unchanged).
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_question_set_false_description(
            DecisionQuestionHandle question, [MarshalAs(UnmanagedType.LPUTF8Str)] string? description);

        /// <summary>
        /// Creates an option of a choice question.
        /// </summary>
        /// <param name="id">The option ID, returned in the choice answer; a NUL-terminated string.</param>
        /// <param name="outOption">
        /// On success, receives the created option, owned by the caller; release with
        /// <see cref="DecisionOptionHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="id"/> is <see langword="null"/>.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_option_create(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string id, out DecisionOptionHandle outOption);

        /// <summary>
        /// Destroys an option.
        /// </summary>
        /// <param name="option">The option to destroy. <see cref="IntPtr.Zero"/> is a no-op.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_experimental_decision_option_delete(IntPtr option);

        /// <summary>
        /// Sets the optional description of an option, shown to the model instead of
        /// its ID. Passing <see langword="null"/> or "" clears it.
        /// </summary>
        /// <param name="option">The option to modify.</param>
        /// <param name="description">Optional description, or <see langword="null"/> to clear.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="option"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_option_set_description(
            DecisionOptionHandle option, [MarshalAs(UnmanagedType.LPUTF8Str)] string? description);

        /// <summary>
        /// Appends <paramref name="option"/> to a choice question. <paramref name="option"/> is
        /// copied, so the caller keeps ownership of <paramref name="option"/> and may dispose or
        /// reuse it after this call returns. Options are shown to the model in the order they are
        /// added, labeled A to Z.
        /// </summary>
        /// <param name="question">The choice question to modify.</param>
        /// <param name="option">The option to append.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="question"/> or <paramref name="option"/> is invalid, or if
        /// <paramref name="question"/> is not a choice question (leaving
        /// <paramref name="question"/> unchanged).
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_question_add_option(
            DecisionQuestionHandle question, DecisionOptionHandle option);

        /// <summary>
        /// Appends a level description to a score question, from the lowest level to the
        /// highest. Level <c>k</c> (0-based, in addition order) has the value <c>k</c>.
        /// </summary>
        /// <param name="question">The score question to modify.</param>
        /// <param name="description">The level description.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="question"/> is invalid, <paramref name="description"/> is
        /// <see langword="null"/>, or if <paramref name="question"/> is not a score question
        /// (leaving <paramref name="question"/> unchanged).
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_question_add_level(
            DecisionQuestionHandle question, [MarshalAs(UnmanagedType.LPUTF8Str)] string description);

        // -----------------------------------------------------------------------------
        // Decision request
        // -----------------------------------------------------------------------------

        /// <summary>
        /// Creates an empty decision request.
        /// </summary>
        /// <param name="outRequest">
        /// On success, receives the request, owned by the caller; release with
        /// <see cref="DecisionRequestHandle.Dispose"/>. Set to an invalid handle
        /// (<see cref="LiteRTHandle.IsInvalid"/>) on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> on failure.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_request_create(
            out DecisionRequestHandle outRequest);

        /// <summary>
        /// Destroys a decision request.
        /// </summary>
        /// <param name="request">The request to destroy. <see cref="IntPtr.Zero"/> is a no-op.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_experimental_decision_request_delete(IntPtr request);

        /// <summary>
        /// Sets the softmax temperature of all questions:
        /// <c>p_i = softmax(log_likelihood_i / temperature)</c>. If it is not set, the engine
        /// uses its calibrated temperature for the model.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="temperature">
        /// The temperature; must be finite and &gt; 0 (checked by
        /// <see cref="litert_lm_experimental_decision_engine_decide"/>).
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="request"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_request_set_temperature(
            DecisionRequestHandle request, float temperature);

        /// <summary>
        /// Appends <paramref name="question"/> to <paramref name="request"/>.
        /// <paramref name="question"/> is copied, so the caller keeps ownership of
        /// <paramref name="question"/> and may dispose or reuse it after this call returns.
        /// Answers follow the order in which questions are added.
        /// </summary>
        /// <param name="request">The request to modify.</param>
        /// <param name="question">The question to append.</param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="request"/> or <paramref name="question"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_request_add_question(
            DecisionRequestHandle request, DecisionQuestionHandle question);

        // -----------------------------------------------------------------------------
        // Decision response
        // -----------------------------------------------------------------------------

        /// <summary>
        /// Destroys a decision response.
        /// </summary>
        /// <param name="response">The response to destroy. <see cref="IntPtr.Zero"/> is a no-op.</param>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern void litert_lm_experimental_decision_response_delete(IntPtr response);

        /// <summary>
        /// Returns the number of answers, which is the number of questions.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="outNumAnswers">
        /// On success, receives the number of answers. Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, or <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_num_answers(
            DecisionResponseHandle response, out UIntPtr outNumAnswers);

        /// <summary>
        /// Returns the ID of the question answered at <paramref name="index"/>.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outId">
        /// On success, receives the question ID, owned by <paramref name="response"/>.
        /// Set to <see cref="IntPtr.Zero"/> on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, or <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_answer_id_at(
            DecisionResponseHandle response, UIntPtr index, out IntPtr outId);

        /// <summary>
        /// Returns the type of the answer at <paramref name="index"/>.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outType">
        /// On success, receives the answer type. Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, or <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_answer_type_at(
            DecisionResponseHandle response, UIntPtr index, out DecisionAnswerType outType);

        /// <summary>
        /// Returns the calibrated probability of the answer at <paramref name="index"/>, in <c>[0, 1]</c>:
        /// <c>max(noul, 1 - noul)</c> for a noul answer, and the probability of the most
        /// likely option or level otherwise.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outConfidence">
        /// On success, receives the confidence. Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, or <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_confidence_at(
            DecisionResponseHandle response, UIntPtr index, out float outConfidence);

        /// <summary>
        /// Returns the calibrated probability that the noul answer at <paramref name="index"/> is
        /// true, in <c>[0, 1]</c>.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outNoul">
        /// On success, receives the probability. Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is not a noul answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_noul_at(
            DecisionResponseHandle response, UIntPtr index, out float outNoul);

        /// <summary>
        /// Returns the most likely value of the noul answer at <paramref name="index"/>:
        /// <c>noul &gt;= 0.5</c>.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outValue">
        /// On success, receives the value. Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is not a noul answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_noul_value_at(
            DecisionResponseHandle response, UIntPtr index, [MarshalAs(UnmanagedType.I1)] out bool outValue);

        /// <summary>
        /// Returns the ID of the most likely option of the choice answer at <paramref name="index"/>
        /// (the first one on ties).
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outChoice">
        /// On success, receives the option ID, owned by <paramref name="response"/>.
        /// Set to <see cref="IntPtr.Zero"/> on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is not a choice answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_choice_at(
            DecisionResponseHandle response, UIntPtr index, out IntPtr outChoice);

        /// <summary>
        /// Returns the expected level <c>sum_k k * p_k</c> of the score answer at
        /// <paramref name="index"/>, in <c>[0, K-1]</c>.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outScore">
        /// On success, receives the expected level. Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is not a score answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_score_at(
            DecisionResponseHandle response, UIntPtr index, out float outScore);

        /// <summary>
        /// Returns the most likely level of the score answer at <paramref name="index"/>
        /// (the lowest one on ties).
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outMostLikelyLevel">
        /// On success, receives the 0-based level, an index into the probabilities.
        /// Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is not a score answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_most_likely_level_at(
            DecisionResponseHandle response, UIntPtr index, out UIntPtr outMostLikelyLevel);

        /// <summary>
        /// Returns the number of probabilities of the choice or score answer at
        /// <paramref name="index"/>: the number of options or levels of its question.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outNumProbabilities">
        /// On success, receives the number of probabilities. Left unchanged on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is neither a choice nor a score answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_num_probabilities_at(
            DecisionResponseHandle response, UIntPtr index, out UIntPtr outNumProbabilities);

        /// <summary>
        /// Returns the calibrated probabilities of the choice or score answer at
        /// <paramref name="index"/>, which sum to 1: one per option in the order of the question's
        /// options, or one per level indexed by level.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outProbabilities">
        /// On success, receives a pointer to an array whose length is given by
        /// <see cref="litert_lm_experimental_decision_response_get_num_probabilities_at"/>,
        /// owned by <paramref name="response"/>. Set to <see cref="IntPtr.Zero"/> on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is neither a choice nor a score answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_probabilities_at(
            DecisionResponseHandle response, UIntPtr index, out IntPtr outProbabilities);

        /// <summary>
        /// Returns the option IDs of the choice answer at <paramref name="index"/>, in the order
        /// of the question's options, matching
        /// <see cref="litert_lm_experimental_decision_response_get_probabilities_at"/>.
        /// </summary>
        /// <param name="response">The decision response.</param>
        /// <param name="index">The answer index.</param>
        /// <param name="outOptionIds">
        /// On success, receives a pointer to an array of NUL-terminated strings whose length is
        /// given by <see cref="litert_lm_experimental_decision_response_get_num_probabilities_at"/>,
        /// owned by <paramref name="response"/>. Set to <see cref="IntPtr.Zero"/> on failure.
        /// </param>
        /// <returns>
        /// <see cref="StatusCode.Ok"/> on success, <see cref="StatusCode.InvalidArgument"/> if
        /// <paramref name="response"/> is invalid, <see cref="StatusCode.OutOfRange"/> if
        /// <paramref name="index"/> is out of bounds, or <see cref="StatusCode.NotFound"/> if
        /// the answer is not a choice answer.
        /// </returns>
        [DllImport(Core.Lib, CallingConvention = CallingConvention.Cdecl)]
        public static extern StatusCode litert_lm_experimental_decision_response_get_option_ids_at(
            DecisionResponseHandle response, UIntPtr index, out IntPtr outOptionIds);
    }
}