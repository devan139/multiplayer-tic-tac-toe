using System.Collections;
using TMPro;
using UnityEngine;
using TicTacToe.Networking;
using TicTacToe.Persistence;
using TicTacToe.Models;
using TicTacToe.UI;

namespace TicTacToe.Controllers
{
    public class GameController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text playerInfoText;
        [SerializeField] private TMP_Text turnText;
        [SerializeField] private TMP_Text statusText;

        [Header("Board")]
        [SerializeField] private BoardCell[] boardCells;

        private const float PollInterval = 0.75f;

        private int _lastVersion = -1;
        private Coroutine _gameLoopCoroutine;

        private void Start()
        {
            if (boardCells.Length != 9)
            {
                Debug.LogError("Exactly 9 BoardCells must be assigned.");
                enabled = false;
                return;
            }

            playerInfoText.text = $"You are: <B>{PlayerSession.PlayerSymbol}</B>";

            InitializeBoard();

            _gameLoopCoroutine = StartCoroutine(GameLoop());
        }

        private void OnDestroy()
        {
            if (_gameLoopCoroutine != null)
            {
                StopCoroutine(_gameLoopCoroutine);
            }
        }

        private void InitializeBoard()
        {
            for (int i = 0; i < boardCells.Length; i++)
            {
                boardCells[i].Initialize(this, i);
            }
        }

        private IEnumerator GameLoop()
        {
            yield return RefreshGame();

            while (true)
            {
                yield return new WaitForSeconds(PollInterval);

                yield return RefreshGame();
            }
        }

        private IEnumerator RefreshGame()
        {
            var task = GameApiService.Instance.GetGameAsync(PlayerSession.JoinCode);

            yield return new WaitUntil(() => task.IsCompleted);

            if (!task.IsCompletedSuccessfully)
            {
                statusText.text = "Unable to reach the server. Please check your connection.";
                yield break;
            }

            var game = task.Result;

            // Skip rendering if nothing changed
            if (game.Version == _lastVersion)
                yield break;

            _lastVersion = game.Version;

            RenderGame(game);
        }

        private void RenderGame(GameDto game)
        {
            UpdateBoard(game);

            turnText.text = $"Current Turn: {game.CurrentTurn}";

            bool isMyTurn = game.CurrentTurn == PlayerSession.PlayerSymbol;

            if (game.Status == "Finished")
            {
                if (string.IsNullOrEmpty(game.Winner))
                {
                    statusText.text = "Draw!";
                    statusText.color = Color.gray;
                }
                else if (game.Winner == PlayerSession.PlayerSymbol)
                {
                    statusText.text = "You Win!";
                    statusText.color = new Color(0.2f, 0.6f, 1f); // Blue
                }
                else
                {
                    statusText.text = "You Lose!";
                    statusText.color = Color.red; // Red
                }

                SetBoardInteractable(false);
                return;
            }

            if (isMyTurn)
            {
                statusText.text = "Your Turn";
                statusText.color = Color.green; // Green
            }
            else
            {
                statusText.text = "Opponent's Turn";
                statusText.color = new Color(1f, 0.5f, 0f); // Orange
            }

            UpdateBoardInteraction(game, isMyTurn);
        }

        private void UpdateBoard(GameDto game)
        {
            for (int i = 0; i < boardCells.Length; i++)
            {
                boardCells[i].SetMark(game.Board[i]);
            }
        }

        private void UpdateBoardInteraction(GameDto game, bool isMyTurn)
        {
            for (int i = 0; i < boardCells.Length; i++)
            {
                bool empty = game.Board[i] == "Empty";

                boardCells[i].SetInteractable(
                    isMyTurn && empty);
            }
        }

        private void SetBoardInteractable(bool interactable)
        {
            foreach (var cell in boardCells)
            {
                cell.SetInteractable(interactable);
            }
        }

        public async void OnCellClicked(int cellIndex)
        {
            try
            {
                // Prevent double-clicks while request is in flight
                SetBoardInteractable(false);

                await GameApiService.Instance.MakeMoveAsync(
                    PlayerSession.JoinCode,
                    PlayerSession.PlayerToken,
                    cellIndex);

                // Don't update the UI here.
                // The next poll will render the server-authoritative state.
            }
            catch (System.Exception ex)
            {
                statusText.text = ex.Message;
            }
        }
    }
}
