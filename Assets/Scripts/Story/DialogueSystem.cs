using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

namespace ChronoVerse.Story
{
    /// <summary>
    /// ダイアログシステム
    /// </summary>
    public class DialogueSystem : MonoBehaviour
    {
        private static DialogueSystem _instance;
        public static DialogueSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<DialogueSystem>();
                }
                return _instance;
            }
        }

        [Header("UI参照")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TextMeshProUGUI characterNameText;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private GameObject continueButton;
        [SerializeField] private GameObject choiceButtonPrefab;
        [SerializeField] private Transform choiceContainer;

        [Header("設定")]
        [SerializeField] private float textSpeed = 0.05f;

        private Queue<DialogueLine> dialogueQueue = new Queue<DialogueLine>();
        private Coroutine typingCoroutine;
        private bool isDialogueActive = false;

        private void Awake()
        {
            _instance = this;
            
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }

        /// <summary>
        /// ダイアログを開始
        /// </summary>
        public void StartDialogue(DialogueData dialogueData)
        {
            if (dialogueData == null || dialogueData.lines == null || dialogueData.lines.Length == 0)
            {
                Debug.LogWarning("DialogueSystem: ダイアログデータが無効です");
                return;
            }

            isDialogueActive = true;
            dialogueQueue.Clear();

            // ダイアログをキューに追加
            foreach (var line in dialogueData.lines)
            {
                dialogueQueue.Enqueue(line);
            }

            // パネルを表示
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(true);
            }

            // ゲーム状態をカットシーンに
            if (Core.GameManager.Instance != null)
            {
                Core.GameManager.Instance.SetGameState(Core.GameState.Cutscene);
            }

            DisplayNextLine();
        }

        /// <summary>
        /// 次のセリフを表示
        /// </summary>
        public void DisplayNextLine()
        {
            if (dialogueQueue.Count == 0)
            {
                EndDialogue();
                return;
            }

            DialogueLine line = dialogueQueue.Dequeue();

            // キャラクター名を設定
            if (characterNameText != null)
            {
                characterNameText.text = line.characterName;
            }

            // テキストを表示
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            typingCoroutine = StartCoroutine(TypeText(line.text));

            // 選択肢がある場合
            if (line.choices != null && line.choices.Length > 0)
            {
                if (continueButton != null)
                {
                    continueButton.SetActive(false);
                }
                ShowChoices(line.choices);
            }
            else
            {
                if (continueButton != null)
                {
                    continueButton.SetActive(true);
                }
                ClearChoices();
            }
        }

        /// <summary>
        /// テキストをタイピングエフェクトで表示
        /// </summary>
        private IEnumerator TypeText(string text)
        {
            if (dialogueText != null)
            {
                dialogueText.text = "";
                
                foreach (char c in text)
                {
                    dialogueText.text += c;
                    yield return new WaitForSeconds(textSpeed);
                }
            }
        }

        /// <summary>
        /// 選択肢を表示
        /// </summary>
        private void ShowChoices(DialogueChoice[] choices)
        {
            ClearChoices();

            if (choiceButtonPrefab == null || choiceContainer == null) return;

            for (int i = 0; i < choices.Length; i++)
            {
                DialogueChoice choice = choices[i];
                GameObject buttonObj = Instantiate(choiceButtonPrefab, choiceContainer);
                
                TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = choice.choiceText;
                }

                Button button = buttonObj.GetComponent<Button>();
                if (button != null)
                {
                    int choiceIndex = i;
                    button.onClick.AddListener(() => OnChoiceSelected(choiceIndex, choice));
                }
            }
        }

        /// <summary>
        /// 選択肢をクリア
        /// </summary>
        private void ClearChoices()
        {
            if (choiceContainer != null)
            {
                foreach (Transform child in choiceContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        /// <summary>
        /// 選択肢が選ばれた時
        /// </summary>
        private void OnChoiceSelected(int index, DialogueChoice choice)
        {
            Debug.Log($"選択肢{index}が選ばれました: {choice.choiceText}");

            // ストーリーフラグを設定
            if (StoryManager.Instance != null && !string.IsNullOrEmpty(choice.resultFlag))
            {
                StoryManager.Instance.SetStoryFlag(choice.resultFlag, true);
            }

            // 次のダイアログへ
            if (choice.nextDialogue != null)
            {
                StartDialogue(choice.nextDialogue);
            }
            else
            {
                EndDialogue();
            }
        }

        /// <summary>
        /// ダイアログを終了
        /// </summary>
        private void EndDialogue()
        {
            isDialogueActive = false;
            
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }

            // ゲーム状態を元に戻す
            if (Core.GameManager.Instance != null)
            {
                Core.GameManager.Instance.SetGameState(Core.GameState.Playing);
            }

            Debug.Log("ダイアログ終了");
        }

        /// <summary>
        /// ダイアログが進行中か
        /// </summary>
        public bool IsDialogueActive()
        {
            return isDialogueActive;
        }
    }

    /// <summary>
    /// ダイアログデータ
    /// </summary>
    [System.Serializable]
    public class DialogueData
    {
        public string dialogueId;
        public DialogueLine[] lines;
    }

    [System.Serializable]
    public class DialogueLine
    {
        public string characterName;
        [TextArea(3, 10)]
        public string text;
        public DialogueChoice[] choices;
    }

    [System.Serializable]
    public class DialogueChoice
    {
        public string choiceText;
        public string resultFlag;
        public DialogueData nextDialogue;
    }
}

