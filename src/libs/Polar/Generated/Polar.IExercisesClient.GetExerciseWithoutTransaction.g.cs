#nullable enable

namespace Polar
{
    public partial interface IExercisesClient
    {
        /// <summary>
        /// Get exercise<br/>
        /// Get users exercise using hashed id. Only Exercises uploaded to Flow in the last 30 days are available. Only exercises that have been uploaded to Flow after the user is registered with your client will be available. Use samples and zones query parameters to return optional samples and zone information of the exercise.
        /// </summary>
        /// <param name="exerciseId"></param>
        /// <param name="samples"></param>
        /// <param name="zones"></param>
        /// <param name="route"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Polar.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Polar.ExerciseHashId> GetExerciseWithoutTransactionAsync(
            string exerciseId,
            bool? samples = default,
            bool? zones = default,
            bool? route = default,
            global::Polar.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get exercise<br/>
        /// Get users exercise using hashed id. Only Exercises uploaded to Flow in the last 30 days are available. Only exercises that have been uploaded to Flow after the user is registered with your client will be available. Use samples and zones query parameters to return optional samples and zone information of the exercise.
        /// </summary>
        /// <param name="exerciseId"></param>
        /// <param name="samples"></param>
        /// <param name="zones"></param>
        /// <param name="route"></param>
        /// <param name="destination">The buffer writer the declared base64 payload is decoded into incrementally, without materializing the response model or a payload array. Array payloads concatenate in document order; a missing or null payload writes nothing. If the call fails after some payload was decoded, the destination may already contain a partial payload.</param>
        /// <returns>The number of payload bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Polar.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> GetExerciseWithoutTransactionWriteToAsync(
            string exerciseId,
            global::System.Buffers.IBufferWriter<byte> destination,
            bool? samples = default,
            bool? zones = default,
            bool? route = default,
            global::Polar.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get exercise<br/>
        /// Get users exercise using hashed id. Only Exercises uploaded to Flow in the last 30 days are available. Only exercises that have been uploaded to Flow after the user is registered with your client will be available. Use samples and zones query parameters to return optional samples and zone information of the exercise.
        /// </summary>
        /// <param name="exerciseId"></param>
        /// <param name="samples"></param>
        /// <param name="zones"></param>
        /// <param name="route"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Polar.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Polar.AutoSDKHttpResponse<global::Polar.ExerciseHashId>> GetExerciseWithoutTransactionAsResponseAsync(
            string exerciseId,
            bool? samples = default,
            bool? zones = default,
            bool? route = default,
            global::Polar.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}