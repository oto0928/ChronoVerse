# スクリプトリファレンス

クロノバースで使用されている主要なスクリプトの使用方法とAPI仕様。

## 目次

- [コアシステム](#コアシステム)
- [プレイヤーシステム](#プレイヤーシステム)
- [タイムトラベル](#タイムトラベル)
- [戦闘システム](#戦闘システム)
- [スキルシステム](#スキルシステム)
- [敵AI](#敵ai)
- [UIシステム](#uiシステム)

---

## コアシステム

### GameManager

ゲーム全体の状態を管理するシングルトンクラス。

```csharp
// インスタンスの取得
GameManager.Instance

// ゲーム状態の変更
GameManager.Instance.SetGameState(GameState.Playing);

// 新しいゲームを開始
GameManager.Instance.StartNewGame();

// ゲームを一時停止
GameManager.Instance.PauseGame();

// ゲームを再開
GameManager.Instance.ResumeGame();

// メインメニューに戻る
GameManager.Instance.ReturnToMainMenu();
```

#### ゲーム状態（GameState）
- `MainMenu`: メインメニュー
- `Playing`: プレイ中
- `Paused`: ポーズ中
- `Cutscene`: カットシーン再生中
- `GameOver`: ゲームオーバー

#### イベント
```csharp
GameManager.OnGameStateChanged += (GameState newState) => { };
GameManager.OnGamePaused += () => { };
GameManager.OnGameResumed += () => { };
```

---

### SaveSystem

セーブデータの管理。

```csharp
// インスタンスの取得
SaveSystem.Instance

// プレイヤーデータの取得
PlayerData data = SaveSystem.Instance.GetPlayerData();

// ゲームをセーブ
bool success = SaveSystem.Instance.SaveGame();

// ゲームをロード
bool success = SaveSystem.Instance.LoadGame();

// セーブデータの存在確認
bool hasData = SaveSystem.Instance.HasSaveData();

// オートセーブ
SaveSystem.Instance.AutoSave();
```

#### イベント
```csharp
SaveSystem.OnGameSaved += (PlayerData data) => { };
SaveSystem.OnGameLoaded += (PlayerData data) => { };
```

---

### AudioManager

サウンドとBGMの管理。

```csharp
// インスタンスの取得
AudioManager.Instance

// BGMを再生
AudioManager.Instance.PlayBGM(audioClip, fadeIn: true);

// BGMを停止
AudioManager.Instance.StopBGM(fadeOut: true);

// SEを再生
AudioManager.Instance.PlaySFX(audioClip, volumeScale: 1.0f);

// 3D空間でSEを再生
AudioManager.Instance.PlaySFX3D(audioClip, position, volumeScale: 1.0f);

// ボリューム設定
AudioManager.Instance.SetMasterVolume(0.8f);
AudioManager.Instance.SetBGMVolume(0.7f);
AudioManager.Instance.SetSFXVolume(0.9f);
```

---

## プレイヤーシステム

### PlayerController

プレイヤーの移動制御。

```csharp
PlayerController controller = player.GetComponent<PlayerController>();

// ノックバックを適用
controller.ApplyKnockback(direction, force);

// テレポート
controller.Teleport(newPosition);

// 移動の有効/無効
controller.SetMovementEnabled(false);
```

---

### PlayerStats

プレイヤーのステータス管理。

```csharp
PlayerStats stats = player.GetComponent<PlayerStats>();

// ダメージを受ける
stats.TakeDamage(damage, damageSource);

// 回復
stats.Heal(amount);

// マナを使用
bool success = stats.UseMana(amount);

// マナを回復
stats.RestoreMana(amount);

// 経験値を追加
stats.AddExperience(amount);

// プレイヤーデータを取得
PlayerData data = stats.GetPlayerData();

// 戦闘中かチェック
bool inCombat = stats.IsInCombat();
```

#### イベント
```csharp
PlayerStats.OnHealthChanged += (float current, float max) => { };
PlayerStats.OnManaChanged += (float current, float max) => { };
PlayerStats.OnLevelUp += (int level) => { };
PlayerStats.OnPlayerDeath += () => { };
```

---

### PlayerCombat

プレイヤーの戦闘制御。

```csharp
PlayerCombat combat = player.GetComponent<PlayerCombat>();

// 攻撃を実行
combat.PerformAttack();

// 特殊攻撃
combat.PerformSpecialAttack();

// 武器を装備
combat.EquipWeapon(weaponPrefab, slotIndex);

// 武器を切り替え
combat.SwitchWeapon(slotIndex);

// 現在の武器を取得
WeaponBase weapon = combat.GetCurrentWeapon();

// コンバットモード中か
bool inCombat = combat.IsInCombatMode();
```

---

## タイムトラベル

### TimeTravelManager

タイムトラベルシステムの管理。

```csharp
// インスタンスの取得
TimeTravelManager.Instance

// タイムトラベル可能かチェック
bool canTravel = TimeTravelManager.Instance.CanTimeTravel();

// 時代を切り替え
TimeTravelManager.Instance.SwitchEra();

// 特定の時代に移動
TimeTravelManager.Instance.SwitchToEra(TimeEra.Future);

// 現在の時代を取得
TimeEra era = TimeTravelManager.Instance.GetCurrentEra();

// クールダウン残り時間
float remaining = TimeTravelManager.Instance.GetTimeTravelCooldownRemaining();
```

#### 時代（TimeEra）
- `Past`: 過去（魔法の時代）
- `Future`: 未来（テクノロジーの時代）

#### イベント
```csharp
TimeTravelManager.OnEraChanged += (TimeEra prev, TimeEra current) => { };
TimeTravelManager.OnTimeTravelStart += () => { };
TimeTravelManager.OnTimeTravelComplete += () => { };
```

---

### EraObject

時代によって変化するオブジェクト。

```csharp
EraObject eraObj = GetComponent<EraObject>();

// 時代に応じた状態を設定
eraObj.SetEra(TimeEra.Past, animate: true);
```

#### モード（EraObjectMode）
- `ToggleActive`: オブジェクトのアクティブ/非アクティブ切り替え
- `SwapVersion`: 過去版と未来版のオブジェクト入れ替え
- `ChangeMaterial`: マテリアル変更
- `ChangeAppearance`: 見た目変更（透明度等）

---

## 戦闘システム

### WeaponBase

武器の基底クラス。

```csharp
WeaponBase weapon = GetComponent<WeaponBase>();

// 攻撃可能かチェック
bool canAttack = weapon.CanAttack();

// 攻撃を実行
weapon.Attack();

// 武器データを取得
WeaponData data = weapon.GetWeaponData();
```

---

### MeleeWeapon

近接武器クラス。

```csharp
MeleeWeapon melee = GetComponent<MeleeWeapon>();

// 通常攻撃
melee.Attack();

// チャージアタック
melee.ChargeAttack();
```

---

### RangedWeapon

遠距離武器クラス。

```csharp
RangedWeapon ranged = GetComponent<RangedWeapon>();

// 発射
ranged.Attack();

// リロード
ranged.StartReload();

// 弾薬を追加
ranged.AddAmmo(amount);

// 現在の弾数を取得
int ammo = ranged.GetCurrentAmmo();
```

---

## スキルシステム

### SkillBase

スキルの基底クラス。

```csharp
SkillBase skill = GetComponent<SkillBase>();

// スキル使用可能かチェック
bool canUse = skill.CanUse();

// スキルを使用
skill.Use();

// スキルをレベルアップ
bool success = skill.LevelUp();

// クールダウン残り時間
float remaining = skill.GetCooldownRemaining();

// スキルデータを取得
SkillData data = skill.GetSkillData();
```

---

### SkillSystem

スキル管理システム。

```csharp
SkillSystem skillSystem = player.GetComponent<SkillSystem>();

// スキルを使用
skillSystem.UseSkill(skill);

// スキルを習得
skillSystem.UnlockSkill(skill);

// スキルホットキーを設定
skillSystem.SetSkillHotkey(KeyCode.Q, skill);

// 利用可能なスキル一覧を取得
List<SkillBase> skills = skillSystem.GetAvailableSkills();
```

---

## 敵AI

### EnemyBase

敵キャラクターの基底クラス。

```csharp
EnemyBase enemy = GetComponent<EnemyBase>();

// ダメージを与える
enemy.TakeDamage(damage, damageSource);

// 時間減速を適用
enemy.ApplyTimeSlow(factor);

// 時間減速を解除
enemy.RemoveTimeSlow();
```

#### 敵の状態（EnemyState）
- `Idle`: 待機
- `Chase`: 追跡
- `Attack`: 攻撃
- `Hurt`: 被ダメージ
- `Death`: 死亡

---

## UIシステム

### PlayerHUD

プレイヤーHUDの管理。

```csharp
PlayerHUD hud = GetComponent<PlayerHUD>();

// クロスヘアの表示/非表示
hud.SetCrosshairVisible(true);
```

HUDは自動的にプレイヤーのステータスを監視して更新します。

---

### PauseMenu

ポーズメニューの管理。

```csharp
PauseMenu menu = GetComponent<PauseMenu>();

// ゲームを再開
menu.Resume();

// ゲームをセーブ
menu.SaveGame();

// 設定パネルを開く
menu.OpenSettings();

// メインメニューに戻る
menu.ReturnToMainMenu();
```

---

## ストーリーシステム

### StoryManager

ストーリー進行管理。

```csharp
// インスタンスの取得
StoryManager.Instance

// ストーリーフラグを設定
StoryManager.Instance.SetStoryFlag("flag_name", true);

// ストーリーフラグを取得
bool flag = StoryManager.Instance.GetStoryFlag("flag_name");

// クエストを完了
StoryManager.Instance.CompleteQuest("quest_id");

// クエスト完了チェック
bool completed = StoryManager.Instance.IsQuestCompleted("quest_id");

// チャプターを進める
StoryManager.Instance.AdvanceChapter(2);

// 現在のチャプターを取得
int chapter = StoryManager.Instance.GetCurrentChapter();
```

#### イベント
```csharp
StoryManager.OnChapterChanged += (int chapter) => { };
StoryManager.OnQuestCompleted += (string questId) => { };
StoryManager.OnStoryFlagChanged += (string flag, bool value) => { };
```

---

### DialogueSystem

ダイアログシステム。

```csharp
// インスタンスの取得
DialogueSystem.Instance

// ダイアログを開始
DialogueSystem.Instance.StartDialogue(dialogueData);

// 次のセリフを表示
DialogueSystem.Instance.DisplayNextLine();

// ダイアログが進行中か
bool active = DialogueSystem.Instance.IsDialogueActive();
```

---

## 使用例

### 基本的なゲームフローの実装

```csharp
using UnityEngine;
using ChronoVerse.Core;
using ChronoVerse.Player;
using ChronoVerse.TimeTravel;

public class GameFlow : MonoBehaviour
{
    void Start()
    {
        // 新しいゲームを開始
        GameManager.Instance.StartNewGame();
        
        // イベントをリスニング
        PlayerStats.OnPlayerDeath += OnPlayerDeath;
        TimeTravelManager.OnEraChanged += OnEraChanged;
    }
    
    void OnPlayerDeath()
    {
        Debug.Log("プレイヤーが死亡しました");
        GameManager.Instance.SetGameState(GameState.GameOver);
    }
    
    void OnEraChanged(TimeEra prev, TimeEra current)
    {
        Debug.Log($"時代が変更されました: {prev} → {current}");
    }
}
```

---

このリファレンスは開発の参考として活用してください。

