using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using TicTacToe.Models;

namespace TicTacToe.Networking
{
    public class ApiClient
    {
        /// <summary>
        /// Sends a POST request and deserializes the JSON response.
        /// </summary>
        public async Task<TResponse> PostAsync<TRequest, TResponse>(
            string route,
            TRequest body)
        {
            string url = ApiConfig.BaseUrl + route;

            string json = JsonConvert.SerializeObject(body);

            using UnityWebRequest request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);

            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");

            var operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.error);
                throw GetException(request);
            }

            return JsonConvert.DeserializeObject<TResponse>(request.downloadHandler.text)!;
        }

        /// <summary>
        /// Sends a GET request and deserializes the JSON response.
        /// </summary>
        public async Task<TResponse> GetAsync<TResponse>(string route)
        {
            string url = ApiConfig.BaseUrl + route;

            using UnityWebRequest request = UnityWebRequest.Get(url);

            var operation = request.SendWebRequest();

            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.error);
                throw GetException(request);
            }

            return JsonConvert.DeserializeObject<TResponse>(request.downloadHandler.text)!;
        }

        private System.Exception GetException(UnityWebRequest request)
        {
            string responseText = request.downloadHandler?.text;

            if (!string.IsNullOrWhiteSpace(responseText))
            {
                try
                {
                    var error = JsonConvert.DeserializeObject<ApiErrorResponse>(responseText);
                    if (!string.IsNullOrWhiteSpace(error?.Message))
                    {
                        return new System.Exception(error.Message);
                    }
                }
                catch
                {
                    // Fallback to raw response text if deserialization fails
                }

                return new System.Exception(responseText);
            }

            return new System.Exception(request.error ?? "Unknown error.");
        }
    }
}
