using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TicTacToe.Networking;
using TicTacToe.Persistence;

namespace TicTacToe.Controllers
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI Fields")]
        [SerializeField] private TMP_InputField playerNameInput;
        [SerializeField] private TMP_InputField joinCodeInput;
        [SerializeField] private TMP_Text statusText;

        [Header("Buttons")]
        [SerializeField] private Button createButton;
        [SerializeField] private Button joinButton;

        private readonly GameApiService _gameApi = GameApiService.Instance;
        private Coroutine _loadingAnimationCoroutine;

        private void Start()
        {
            if (!string.IsNullOrWhiteSpace(PlayerSession.PlayerName) && playerNameInput != null)
            {
                playerNameInput.text = PlayerSession.PlayerName;
            }
        }

        public async void CreateGame()
        {
            statusText.text = string.Empty;

            string playerName = playerNameInput.text.Trim();

            if (string.IsNullOrWhiteSpace(playerName))
            {
                statusText.text = "Please enter your name.";
                return;
            }

            SetButtonsInteractable(false);
            StartLoadingAnimation("Creating Game");

            try
            {
                var response = await _gameApi.CreateGameAsync(playerName);

                PlayerSession.SetSession(
                    response.Game.JoinCode,
                    response.Player.Token,
                    response.Player.Name,
                    response.Player.Symbol);

                SceneManager.LoadScene("Lobby");
            }
            catch (Exception ex)
            {
                StopLoadingAnimation();
                statusText.text = ex.Message;
            }
            finally
            {
                SetButtonsInteractable(true);
            }
        }

        public async void JoinGame()
        {
            statusText.text = string.Empty;

            string playerName = playerNameInput.text.Trim();
            string joinCode = joinCodeInput.text.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(playerName))
            {
                statusText.text = "Please enter your name.";
                return;
            }

            if (string.IsNullOrWhiteSpace(joinCode))
            {
                statusText.text = "Please enter a join code.";
                return;
            }

            SetButtonsInteractable(false);
            StartLoadingAnimation("Joining Game");

            try
            {
                var response = await _gameApi.JoinGameAsync(joinCode, playerName);

                PlayerSession.SetSession(
                    response.Game.JoinCode,
                    response.Player.Token,
                    response.Player.Name,
                    response.Player.Symbol);

                await Task.Delay(400);

                SceneManager.LoadScene("Game");
            }
            catch (Exception ex)
            {
                StopLoadingAnimation();
                statusText.text = ex.Message;
            }
            finally
            {
                SetButtonsInteractable(true);
            }
        }

        private void SetButtonsInteractable(bool interactable)
        {
            if (createButton != null) createButton.interactable = interactable;
            if (joinButton != null) joinButton.interactable = interactable;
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

        private void OnDestroy()
        {
            StopLoadingAnimation();
        }
    }
}