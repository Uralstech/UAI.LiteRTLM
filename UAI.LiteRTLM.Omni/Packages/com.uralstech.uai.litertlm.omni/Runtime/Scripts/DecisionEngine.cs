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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Uralstech.UAI.LiteRTLM.Omni.Native;

#nullable enable
namespace Uralstech.UAI.LiteRTLM.Omni
{
    /// <summary>
    /// Option of a choice <see cref="DecisionQuestion"/>.
    /// <para>
    /// WARNING: This class is EXPERIMENTAL and subject to change or removal without notice.
    /// API stability and backward compatibility are not guaranteed.
    /// </para>
    /// </summary>
    public sealed class DecisionOption : LiteRTLMWrapper<DecisionOptionHandle>
    {
        /// <summary>Creates an option of a choice question.</summary>
        /// <param name="id">The option ID, returned in the choice answer.</param>
        public DecisionOption(string id)
        {
            LiteRTLMException.Check(
                DecisionEngineH.litert_lm_experimental_decision_option_create(id, out DecisionOptionHandle handle));
            SetHandle(handle);
        }

        /// <summary>
        /// Sets the optional description of this option, shown to the model instead of its ID.
        /// Passing <see langword="null"/> or <c>""</c> clears it.
        /// </summary>
        /// <param name="description">Optional description, or <see langword="null"/> to clear.</param>
        public void SetDescription(string? description) =>
            LockedExecute(handle => DecisionEngineH.litert_lm_experimental_decision_option_set_description(handle, description));
    }

    /// <summary>
    /// Typed decision question added to a <see cref="DecisionRequest"/>.
    /// <para>
    /// WARNING: This class is EXPERIMENTAL and subject to change or removal without notice.
    /// API stability and backward compatibility are not guaranteed.
    /// </para>
    /// </summary>
    public sealed class DecisionQuestion : LiteRTLMWrapper<DecisionQuestionHandle>
    {
        private DecisionQuestion(DecisionQuestionHandle handle)
        {
            SetHandle(handle);
        }

        /// <summary>Creates a noul (true or false) question.</summary>
        /// <param name="id">The question ID.</param>
        /// <param name="instructions">The question, guidelines or rubric to evaluate.</param>
        public static DecisionQuestion CreateNoul(string id, string instructions)
        {
            LiteRTLMException.Check(
                DecisionEngineH.litert_lm_experimental_decision_question_create_noul(id, instructions, out DecisionQuestionHandle handle));
            return new DecisionQuestion(handle);
        }

        /// <summary>Creates a choice question over mutually exclusive options.</summary>
        /// <param name="id">The question ID.</param>
        /// <param name="instructions">The question, guidelines or rubric to evaluate.</param>
        public static DecisionQuestion CreateChoice(string id, string instructions)
        {
            LiteRTLMException.Check(
                DecisionEngineH.litert_lm_experimental_decision_question_create_choice(id, instructions, out DecisionQuestionHandle handle));
            return new DecisionQuestion(handle);
        }

        /// <summary>Creates a score question over ordered levels.</summary>
        /// <param name="id">The question ID.</param>
        /// <param name="instructions">The question, guidelines or rubric to evaluate.</param>
        public static DecisionQuestion CreateScore(string id, string instructions)
        {
            LiteRTLMException.Check(
                DecisionEngineH.litert_lm_experimental_decision_question_create_score(id, instructions, out DecisionQuestionHandle handle));
            return new DecisionQuestion(handle);
        }

        /// <summary>
        /// Sets the optional description of when the answer of a noul question is true,
        /// shown to the model as the true option. Passing <see langword="null"/> or <c>""</c> clears it.
        /// </summary>
        /// <param name="description">Optional description of when the answer is true, or <see langword="null"/> to clear.</param>
        public void SetTrueDescription(string? description) =>
            LockedExecute(handle => DecisionEngineH.litert_lm_experimental_decision_question_set_true_description(handle, description));

        /// <summary>
        /// Sets the optional description of when the answer of a noul question is false,
        /// shown to the model as the false option. Passing <see langword="null"/> or <c>""</c> clears it.
        /// </summary>
        /// <param name="description">Optional description of when the answer is false, or <see langword="null"/> to clear.</param>
        public void SetFalseDescription(string? description) =>
            LockedExecute(handle => DecisionEngineH.litert_lm_experimental_decision_question_set_false_description(handle, description));

        /// <summary>
        /// Appends <paramref name="option"/> to a choice question. The option is copied, so the caller
        /// keeps ownership and may dispose or reuse it after this call returns.
        /// </summary>
        /// <param name="option">The option to append.</param>
        public void AddOption(DecisionOption option)
        {
            if (option is null)
                throw new ArgumentNullException(nameof(option));

            LockedExecute(handle => DecisionEngineH.litert_lm_experimental_decision_question_add_option(
                handle, option.DangerousGetHandle()));
            GC.KeepAlive(option);
        }

        /// <summary>
        /// Appends a level description to a score question, from the lowest level to the highest.
        /// Level <c>k</c> (0-based, in addition order) has the value <c>k</c>.
        /// </summary>
        /// <param name="description">The level description.</param>
        public void AddLevel(string description) =>
            LockedExecute(handle => DecisionEngineH.litert_lm_experimental_decision_question_add_level(handle, description));
    }

    /// <summary>
    /// Decision request containing the questions to answer.
    /// <para>
    /// WARNING: This class is EXPERIMENTAL and subject to change or removal without notice.
    /// API stability and backward compatibility are not guaranteed.
    /// </para>
    /// </summary>
    public sealed class DecisionRequest : LiteRTLMWrapper<DecisionRequestHandle>
    {
        /// <summary>Creates an empty decision request.</summary>
        public DecisionRequest()
        {
            LiteRTLMException.Check(
                DecisionEngineH.litert_lm_experimental_decision_request_create(out DecisionRequestHandle handle));
            SetHandle(handle);
        }

        /// <summary>
        /// Sets the softmax temperature of all questions (<c>p_i = softmax(log_likelihood_i / temperature)</c>).
        /// If unset, the engine uses its calibrated temperature for the model.
        /// </summary>
        /// <param name="temperature">The temperature; must be finite and &gt; 0.</param>
        public void SetTemperature(float temperature) =>
            LockedExecute(handle => DecisionEngineH.litert_lm_experimental_decision_request_set_temperature(handle, temperature));

        /// <summary>
        /// Appends <paramref name="question"/> to this request. The question is copied, so the caller
        /// keeps ownership and may dispose or reuse it after this call returns.
        /// </summary>
        /// <param name="question">The question to append.</param>
        public void AddQuestion(DecisionQuestion question)
        {
            if (question is null)
                throw new ArgumentNullException(nameof(question));

            LockedExecute(handle => DecisionEngineH.litert_lm_experimental_decision_request_add_question(
                handle, question.DangerousGetHandle()));
            GC.KeepAlive(question);
        }
    }

    /// <summary>
    /// Answers returned by <see cref="DecisionEngine.Decide(IReadOnlyList{InputData}, DecisionRequest)"/>.
    /// <para>
    /// WARNING: This class is EXPERIMENTAL and subject to change or removal without notice.
    /// API stability and backward compatibility are not guaranteed.
    /// </para>
    /// </summary>
    public sealed class DecisionResponse : LiteRTLMWrapper<DecisionResponseHandle>
    {
        /// <summary>A single question answer in a <see cref="DecisionResponse"/>.</summary>
        public readonly ref struct Answer
        {
            /// <summary>The ID of the answered question.</summary>
            public string? Id { get; init; }

            /// <summary>The type of this answer.</summary>
            public DecisionAnswerType Type { get; init; }

            /// <summary>The calibrated probability of this answer in <c>[0, 1]</c>.</summary>
            public float Confidence { get; init; }

            /// <summary>Does this answer have valid noul fields (<see cref="Noul"/>, <see cref="NoulValue"/>)?</summary>
            public bool HasNoul { get; init; }

            /// <summary>The calibrated probability that the noul answer is true, in <c>[0, 1]</c>.</summary>
            public float Noul { get; init; }

            /// <summary>The most likely value of the noul answer (<c>Noul &gt;= 0.5</c>).</summary>
            public bool NoulValue { get; init; }

            /// <summary>Does this answer have valid choice fields (<see cref="Choice"/>, <see cref="OptionIds"/>)?</summary>
            public bool HasChoice { get; init; }

            /// <summary>The ID of the most likely option for a choice answer (first on ties).</summary>
            public string? Choice { get; init; }

            /// <summary>The option IDs of a choice answer in question order, matching <see cref="Probabilities"/>.</summary>
            public string[]? OptionIds { get; init; }

            /// <summary>Does this answer have valid score fields (<see cref="Score"/>, <see cref="MostLikelyLevel"/>)?</summary>
            public bool HasScore { get; init; }

            /// <summary>The expected level <c>sum_k k * p_k</c> of a score answer, in <c>[0, K-1]</c>.</summary>
            public float Score { get; init; }

            /// <summary>The most likely 0-based level of a score answer (lowest on ties), indexing into <see cref="Probabilities"/>.</summary>
            public int MostLikelyLevel { get; init; }

            /// <summary>Does this answer have valid <see cref="Probabilities"/>?</summary>
            public bool HasProbabilities { get; init; }

            /// <summary>
            /// The calibrated probabilities of a choice or score answer summing to 1, valid only
            /// for the lifetime of the owning <see cref="DecisionResponse"/>.
            /// </summary>
            public ReadOnlySpan<float> Probabilities { get; init; }
        }

        internal DecisionResponse(DecisionResponseHandle handle)
        {
            SetHandle(handle);
        }

        /// <summary>Returns the number of answers in this response.</summary>
        public int Count => GetNumAnswers();

        /// <summary>Returns the answer at the given question index.</summary>
        /// <param name="index">The 0-based answer index.</param>
        public unsafe Answer At(int index)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            UIntPtr idx = (UIntPtr)index;
            string? id = null;
            DecisionAnswerType type = default;
            float confidence = 0f;
            bool hasNoul = false;
            float noul = 0f;
            bool noulValue = false;
            bool hasChoice = false;
            string? choice = null;
            string[]? optionIds = null;
            bool hasScore = false;
            float score = 0f;
            int mostLikelyLevel = 0;
            bool hasProbabilities = false;
            IntPtr probabilitiesPtr = IntPtr.Zero;
            int numProbabilities = 0;

            LockedExecute(handle =>
            {
                StatusCode status = DecisionEngineH.litert_lm_experimental_decision_response_get_answer_id_at(handle, idx, out IntPtr idPtr);
                if (status is not StatusCode.Ok)
                    return status;

                id = idPtr != IntPtr.Zero ? Marshal.PtrToStringUTF8(idPtr) : null;

                status = DecisionEngineH.litert_lm_experimental_decision_response_get_answer_type_at(handle, idx, out type);
                if (status is not StatusCode.Ok)
                    return status;

                status = DecisionEngineH.litert_lm_experimental_decision_response_get_confidence_at(handle, idx, out confidence);
                if (status is not StatusCode.Ok)
                    return status;

                switch (type)
                {
                    case DecisionAnswerType.Noul:
                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_noul_at(handle, idx, out noul);
                        if (status is not StatusCode.Ok)
                            return status;

                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_noul_value_at(handle, idx, out noulValue);
                        if (status is not StatusCode.Ok)
                            return status;

                        hasNoul = true;
                        break;

                    case DecisionAnswerType.Choice:
                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_choice_at(handle, idx, out IntPtr choicePtr);
                        if (status is not StatusCode.Ok)
                            return status;

                        choice = choicePtr != IntPtr.Zero ? Marshal.PtrToStringUTF8(choicePtr) : null;
                        hasChoice = true;

                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_num_probabilities_at(handle, idx, out UIntPtr numChoiceProbsPtr);
                        if (status is not StatusCode.Ok)
                            return status;

                        numProbabilities = checked((int)(ulong)numChoiceProbsPtr);
                        hasProbabilities = true;

                        if (numProbabilities <= 0)
                        {
                            optionIds = Array.Empty<string>();
                            break;
                        }

                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_probabilities_at(
                            handle, idx, out probabilitiesPtr);
                        if (status is not StatusCode.Ok)
                            return status;

                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_option_ids_at(handle,
                            idx, out IntPtr optionIdsPtr);
                        if (status is not StatusCode.Ok)
                            return status;

                        if (optionIdsPtr != IntPtr.Zero)
                        {
                            IntPtr* optionIdPtrs = (IntPtr*)optionIdsPtr;
                            optionIds = new string[numProbabilities];
                            for (int i = 0; i < numProbabilities; i++)
                            {
                                optionIds[i] = optionIdPtrs[i] != IntPtr.Zero
                                    ? Marshal.PtrToStringUTF8(optionIdPtrs[i]) ?? string.Empty
                                    : string.Empty;
                            }
                        }

                        break;

                    case DecisionAnswerType.Score:
                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_score_at(handle, idx, out score);
                        if (status is not StatusCode.Ok)
                            return status;

                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_most_likely_level_at(handle, idx, out UIntPtr levelPtr);
                        if (status is not StatusCode.Ok)
                            return status;

                        mostLikelyLevel = checked((int)(ulong)levelPtr);
                        hasScore = true;

                        status = DecisionEngineH.litert_lm_experimental_decision_response_get_num_probabilities_at(handle, idx, out UIntPtr numScoreProbsPtr);
                        if (status is not StatusCode.Ok)
                            return status;

                        numProbabilities = checked((int)(ulong)numScoreProbsPtr);
                        hasProbabilities = true;

                        if (numProbabilities > 0)
                        {
                            status = DecisionEngineH.litert_lm_experimental_decision_response_get_probabilities_at(handle, idx, out probabilitiesPtr);
                            if (status is not StatusCode.Ok)
                                return status;
                        }

                        break;
                }

                return StatusCode.Ok;
            });

            return new Answer
            {
                Id = id,
                Type = type,
                Confidence = confidence,
                HasNoul = hasNoul,
                Noul = noul,
                NoulValue = noulValue,
                HasChoice = hasChoice,
                Choice = choice,
                OptionIds = optionIds,
                HasScore = hasScore,
                Score = score,
                MostLikelyLevel = mostLikelyLevel,
                HasProbabilities = hasProbabilities,
                Probabilities = numProbabilities > 0 && probabilitiesPtr != IntPtr.Zero
                    ? new ReadOnlySpan<float>((void*)probabilitiesPtr, numProbabilities)
                    : ReadOnlySpan<float>.Empty,
            };
        }

        private int GetNumAnswers() =>
            LockedExecute(handle => (DecisionEngineH.litert_lm_experimental_decision_response_get_num_answers(handle, out UIntPtr count),
                checked((int)(ulong)count)));
    }

    /// <summary>
    /// Decision engine answering typed questions about a shared input with calibrated probabilities.
    /// If created from an existing <see cref="Engine"/>, it should be disposed before disposing the parent <see cref="Engine"/>.
    /// <para>
    /// WARNING: This class is EXPERIMENTAL and subject to change or removal without notice.
    /// API stability and backward compatibility are not guaranteed.
    /// </para>
    /// </summary>
    public sealed class DecisionEngine : LiteRTLMWrapper<DecisionEngineHandle>
    {
        /// <summary>Creates a LiteRT LM Decision Engine from the given settings.</summary>
        /// <param name="engineSettings">The engine settings (copied internally).</param>
        public DecisionEngine(EngineSettings engineSettings)
        {
            if (engineSettings is null)
                throw new ArgumentNullException(nameof(engineSettings));

            LiteRTLMException.Check(DecisionEngineH.litert_lm_experimental_decision_engine_create(
                engineSettings.DangerousGetHandle(), out DecisionEngineHandle handle));
            GC.KeepAlive(engineSettings);
            SetHandle(handle);
        }

        /// <summary>
        /// Creates a LiteRT LM Decision Engine sharing an existing <see cref="Engine"/>'s
        /// weights, tokenizer, and executor.
        /// </summary>
        /// <param name="engine">The initialized engine to share.</param>
        public DecisionEngine(Engine engine)
        {
            if (engine is null)
                throw new ArgumentNullException(nameof(engine));

            DecisionEngineHandle decisionEngine = engine.LockedExecute(handle =>
            {
                StatusCode result = DecisionEngineH.litert_lm_experimental_decision_engine_create_from_engine(
                    handle, out DecisionEngineHandle outEngine);

                if (result is StatusCode.Ok)
                    DisposeOnCatch(outEngine, engineHandle => engineHandle.DangerousAttachOwner(handle));
                return (result, outEngine);
            });

            SetHandle(decisionEngine);
        }

        /// <summary>Answers the questions of <paramref name="request"/> about <paramref name="inputs"/>.</summary>
        /// <param name="request">The questions to answer (not modified; may be reused).</param>
        /// <param name="inputs">The shared multimodal inputs (currently text-only).</param>
        /// <returns>The decision response containing one answer per question.</returns>
        public DecisionResponse Decide(DecisionRequest request, params InputData[] inputs) =>
            Decide(inputs, request);

        /// <summary>Answers the questions of <paramref name="request"/> about <paramref name="inputs"/>.</summary>
        /// <param name="inputs">The shared multimodal inputs (currently text-only).</param>
        /// <param name="request">The questions to answer (not modified; may be reused).</param>
        /// <returns>The decision response containing one answer per question.</returns>
        public DecisionResponse Decide(IReadOnlyList<InputData> inputs, DecisionRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            DecisionRequestHandle requestHandle = request.DangerousGetHandle();
            DecisionResponseHandle responseHandle = null!;

            ExecuteWithHandles<InputData, InputDataHandle>(inputs, ptrs =>
            {
                responseHandle = LockedExecute(handle => (DecisionEngineH.litert_lm_experimental_decision_engine_decide(
                    handle, ptrs, (UIntPtr)ptrs.Length, requestHandle, out DecisionResponseHandle outResponse), outResponse));
            });

            GC.KeepAlive(request);
            return new DecisionResponse(responseHandle);
        }
    }
}