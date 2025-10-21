# クロノバース セットアップガイド

このガイドでは、ゲームを実際にプレイ可能な状態にするための詳細な手順を説明します。

## 目次

1. [初期設定](#初期設定)
2. [プレイヤーの作成](#プレイヤーの作成)
3. [UIのセットアップ](#uiのセットアップ)
4. [武器とスキルの設定](#武器とスキルの設定)
5. [敵の配置](#敵の配置)
6. [レベルデザイン](#レベルデザイン)
7. [タイムトラベルの設定](#タイムトラベルの設定)

---

## 初期設定

### 1. プロジェクト設定

1. **Player Settingsの設定**
   - `Edit > Project Settings > Player`
   - Company Name: あなたの名前/会社名
   - Product Name: ChronoVerse

2. **Quality Settingsの設定**
   - `Edit > Project Settings > Quality`
   - 適切な品質レベルを選択

3. **Physics Settingsの設定**
   - `Edit > Project Settings > Physics`
   - レイヤーを追加:
     - Player
     - Enemy
     - Ground
     - Wall
     - Projectile

4. **Tags Settingsの設定**
   - `Edit > Project Settings > Tags and Layers`
   - タグを追加:
     - Player
     - Enemy
     - TimeRift

---

## プレイヤーの作成

### 1. プレイヤーオブジェクトの作成

1. **Hierarchy** で右クリック > `3D Object > Capsule`
2. 名前を「Player」に変更
3. Tagを「Player」に設定
4. Layerを「Player」に設定

### 2. 必須コンポーネントの追加

#### CharacterController
```
Position: (0, 0, 0)
Height: 2
Radius: 0.5
Center: (0, 1, 0)
```

#### PlayerController
- Walk Speed: 5
- Sprint Speed: 8
- Jump Height: 2

#### PlayerStats
自動的にPlayerDataを初期化

#### PlayerCombat
- Weapon Holder: 子オブジェクトとして空のGameObjectを作成

#### SkillSystem
利用可能なスキルを設定

### 3. Ground Check の設定

1. Playerの子オブジェクトとして空のGameObjectを作成
2. 名前を「GroundCheck」に変更
3. Position: (0, 0, 0)
4. PlayerControllerの「Ground Check」フィールドにドラッグ

### 4. プレハブ化

1. Playerオブジェクトを `Assets/Prefabs/Characters/` にドラッグ
2. シーン上のPlayerを削除（後で配置）

---

## カメラのセットアップ

### 1. Main Cameraの設定

1. Main CameraにPlayerCameraControllerをアタッチ
2. 設定:
   - Mouse Sensitivity: 100
   - Smooth Speed: 10
   - Min Vertical Angle: -30
   - Max Vertical Angle: 60

### 2. カメラの位置調整

シーン開始時にPlayerを自動で追跡します。

---

## UIのセットアップ

### 1. Canvas の作成

1. **Hierarchy** で右クリック > `UI > Canvas`
2. Canvas Scaler:
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920x1080

### 2. PlayerHUD の作成

#### 体力バー
```
Hierarchy > Canvas > 右クリック > UI > Slider
名前: HealthBar
Position: 左上 (-800, 450)
Size: (300, 30)
Fill Color: 赤色
```

#### マナバー
```
UI > Slider
名前: ManaBar
Position: 左上 (-800, 410)
Size: (300, 30)
Fill Color: 青色
```

#### レベル表示
```
UI > Text - TextMeshPro
名前: LevelText
Position: 左上 (-950, 480)
Text: "Lv.1"
```

### 3. HUD Manager の設定

1. Canvasに「PlayerHUD」という名前の空のGameObjectを作成
2. PlayerHUD スクリプトをアタッチ
3. 各UIコンポーネントを対応するフィールドにドラッグ

### 4. ポーズメニューの作成

1. Canvas > 右クリック > Create Empty > 名前「PauseMenuPanel」
2. PauseMenuPanel > UI > Panel（背景）
3. 以下のボタンを追加:
   - Resume Button
   - Save Button
   - Settings Button
   - Main Menu Button
   - Quit Button

4. PauseMenuPanelにPauseMenuスクリプトをアタッチ

---

## 武器とスキルの設定

### 1. 近接武器の作成（魔法の剣）

1. `Assets/Prefabs/Weapons/` に空のGameObjectを作成
2. 名前を「MagicSword」に変更
3. 3Dモデル（Cube等）を子オブジェクトとして追加
4. MeleeWeaponスクリプトをアタッチ
5. 設定:
   - Weapon Name: "魔法の剣"
   - Weapon Type: MagicSword
   - Required Era: Past
   - Base Damage: 10
   - Attack Range: 2

6. プレハブとして保存

### 2. 遠距離武器の作成（レーザー銃）

1. 同様に「LaserGun」を作成
2. RangedWeaponスクリプトをアタッチ
3. 設定:
   - Weapon Name: "レーザー銃"
   - Weapon Type: LaserGun
   - Required Era: Future
   - Base Damage: 15
   - Max Range: 50

### 3. スキルの設定

1. Playerオブジェクトに子オブジェクトとして「Skills」を作成
2. Skillsに「Fireball」GameObjectを追加
3. FireballSkillスクリプトをアタッチ
4. 設定:
   - Skill Name: "ファイアボール"
   - Mana Cost: 20
   - Cooldown: 5
   - Required Era: Past

---

## 敵の配置

### 1. 敵プレハブの作成

1. `3D Object > Capsule` を作成
2. 名前を「BasicEnemy」に変更
3. Tag: Enemy, Layer: Enemy
4. NavMeshAgentを追加
5. EnemyBaseスクリプトをアタッチ
6. 設定:
   - Enemy Name: "スライム"
   - Era: Past
   - Max Health: 50
   - Attack Damage: 5
   - Move Speed: 3.5
   - Chase Range: 10

### 2. NavMesh のベイク

1. 地面オブジェクトを「Static」に設定
2. `Window > AI > Navigation`
3. 「Bake」タブで「Bake」ボタンをクリック

### 3. 敵の配置

1. BasicEnemyプレハブをシーンに配置
2. 複数の敵を配置してテスト

---

## レベルデザイン

### 1. 基本的なレベルの作成

#### 地面
```
3D Object > Plane
名前: Ground
Scale: (10, 1, 10)
Layer: Ground
Static: ON
```

#### 壁
```
3D Object > Cube
名前: Wall
Scale: 適宜調整
Layer: Wall
Static: ON
```

### 2. 照明の設定

#### 過去の時代用ライト
```
Directional Light
名前: PastLight
Color: (255, 220, 180) - 暖色
Intensity: 1
```

#### 未来の時代用ライト
```
Directional Light
名前: FutureLight
Color: (180, 200, 255) - 寒色
Intensity: 1
```

---

## タイムトラベルの設定

### 1. TimeTravelManager の配置

1. 空のGameObjectを作成
2. 名前を「_Managers」に変更
3. GameInitializerスクリプトをアタッチ（自動的にマネージャーを生成）

### 2. EraObject の作成

過去にのみ存在するオブジェクト:

1. 適当な3Dオブジェクトを作成
2. EraObjectスクリプトをアタッチ
3. 設定:
   - Active Era: Past
   - Mode: ToggleActive

未来にのみ存在するオブジェクト:

1. 同様に作成
2. Active Era: Future

### 3. TimeRift の配置

1. `3D Object > Sphere` を作成
2. 名前を「TimeRift」に変更
3. Tag: TimeRift
4. TimeRiftスクリプトをアタッチ
5. 設定:
   - Target Era: Future
   - Interaction Distance: 3

6. パーティクルシステムを追加してエフェクトを付ける

---

## テストプレイ

### 1. 初期シーンのセットアップ

1. すべてのマネージャーが配置されているか確認
2. Playerプレハブを配置
3. UIが正しく設定されているか確認
4. 敵が配置されているか確認

### 2. ビルド設定

1. `File > Build Settings`
2. 現在のシーンを「Add Open Scenes」で追加
3. Platform を選択（PC, Mac & Linux Standalone推奨）

### 3. プレイテスト

1. Unityエディタで再生ボタンを押す
2. 以下を確認:
   - プレイヤーが移動できる
   - カメラが正常に動く
   - 武器で攻撃できる
   - タイムトラベルができる（Tキー）
   - 敵が追跡・攻撃する
   - HP/MPバーが正常に更新される

---

## トラブルシューティング

### プレイヤーが地面を貫通する
→ CharacterControllerのCenter/Radiusを調整

### 敵が動かない
→ NavMeshがベイクされているか確認

### タイムトラベル時にエラー
→ TimeTravelManagerが存在するか確認

### UIが表示されない
→ EventSystemが存在するか確認（Canvas作成時に自動生成）

---

## 次のステップ

基本的なゲームが動作するようになったら、以下を追加してください：

1. **3Dモデルの追加**
   - プレイヤーモデル
   - 武器モデル
   - 敵モデル

2. **アニメーションの追加**
   - 移動アニメーション
   - 攻撃アニメーション
   - ジャンプアニメーション

3. **サウンドの追加**
   - BGM
   - 効果音
   - ボイス（オプション）

4. **エフェクトの追加**
   - 攻撃エフェクト
   - スキルエフェクト
   - タイムトラベルエフェクト

5. **ストーリーコンテンツ**
   - ダイアログの作成
   - クエストの実装
   - カットシーンの追加

---

セットアップが完了したら、本格的なゲーム開発を始められます！

