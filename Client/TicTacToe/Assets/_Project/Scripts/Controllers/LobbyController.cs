using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using TicTacToe.Networking;
using TicTacToe.Persistence;

namespace TicTacToe.Controllers
{
    public class LobbyController : MonoBehaviour
    {
        [SerializeField] private TMP_Text joinCodeText;
        [SerializeField] private TMP_Text statusText;

        private const float PollInterval = 0.75f;
        private Coroutine _pollingCoroutine;
        private Coroutine _loadingAnimationCoroutine;
        private Coroutine _copiedFeedbackCoroutine;

        private void Start()
        {
            if (PlayerSession.PlayerSymbol == "O")
            {
                joinCodeText.gameObject.SetActive(false);
                StartLoadingAnimation("Joining Game");

                StartCoroutine(LoadGameAfterShortDelay());
                return;
            }

            joinCodeText.text = PlayerSession.JoinCode;
            StartLoadingAnimation("Waiting for opponent");

            _pollingCoroutine = StartCoroutine(PollForOpponent());
        }

        private void OnDestroy()
        {
            if (_pollingCoroutine != null)
            {
                StopCoroutine(_pollingCoroutine);
            }
            StopLoadingAnimation();
            if (_copiedFeedbackCoroutine != null)
            {
                StopCoroutine(_copiedFeedbackCoroutine);
            }
        }

        public void CopyJoinCode()
        {
            GUIUtility.systemCopyBuffer = PlayerSession.JoinCode;

            if (_copiedFeedbackCoroutine != null)
            {
                StopCoroutine(_copiedFeedbackCoroutine);
            }

            _copiedFeedbackCoroutine = StartCoroutine(ShowCopiedMessage());
        }

        private IEnumerator ShowCopiedMessage()
        {
            StopLoadingAnimation();
            statusText.text = "Join code copied!";

            yield return new WaitForSeconds(2f);

            StartLoadingAnimation("Waiting for opponent");
        }

        private void StartLoadingAnimation(string message)
        {
            StopLoadingAnimation();
            _loadingAnimationCoroutine = StartCoroutine(AnimateLoading(message));
        }

        private void StopLoadingAnimation()
        {
            if (_loadingAnimationCoroutine != null)
            {
                StopCoroutine(_loadingAnimationCoroutine);
                _loadingAnimationCoroutine = null;
            }
        }

        private IEnumerator AnimateLoading(string message)
        {
            int dots = 0;

            while (true)
            {
                statusText.text = message + new string('.', dots);

                dots++;
                if (dots > 3)
                    dots = 0;

                yield return new WaitForSeconds(0.35f);
            }
        }

        private IEnumerator LoadGameAfterShortDelay()
        {
            yield return new WaitForSeconds(0.5f);

            SceneManager.LoadScene("Game");
        }

        private IEnumerator PollForOpponent()
        {
            while (true)
            {
                var task = GameApiService.Instance.GetGameAsync(PlayerSession.JoinCode);

                yield return new WaitUntil(() => task.IsCompleted);

                if (task.IsCompletedSuccessfully)
                {
                    var game = task.Result;

                    if (game.PlayerO != null)
                    {
                        if (_copiedFeedbackCoroutine != null)
                        {
                            StopCoroutine(_copiedFeedbackCoroutine);
                        }
                        StopLoadingAnimation();
                        statusText.text = "Opponent Joined!";

                        yield return new WaitForSeconds(0.5f);

                        SceneManager.LoadScene("Game");

                        yield break;
                    }
                }
                else
                {
                    StopLoadingAnimation();
                    statusText.text = "Unable to reach the server. Please check your connection.";
                }

                yield return new WaitForSeconds(PollInterval);
            }
        }
    }
}
