using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TicTacToe.Controllers;

namespace TicTacToe.UI
{
    public class BoardCell : MonoBehaviour
    {
        [SerializeField] private TMP_Text markText;
        [SerializeField] private Button button;

        public int CellIndex { get; private set; }

        private GameController _gameController;

        private void Awake()
        {
            button ??= GetComponent<Button>();
            markText ??= GetComponentInChildren<TMP_Text>();
        }

        public void Initialize(GameController controller, int cellIndex)
        {
            _gameController = controller;
            CellIndex = cellIndex;

            button.onClick.RemoveListener(OnClicked);
            button.onClick.AddListener(OnClicked);
        }

        public void SetMark(string mark)
        {
            markText.text = mark == "Empty" ? string.Empty : mark;
        }

        public void SetInteractable(bool interactable)
        {
            button.interactable = interactable;
        }

        private void OnClicked()
        {
            _gameController.OnCellClicked(CellIndex);
        }
    }
}
