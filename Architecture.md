# 鯉の設計と処理フロー

[作品概要](./README.md) · [全スクリプト一覧](./Scripts.md)

## 設計方針

操作を調整するときに、入力の割り当て、行動を始める条件、移動量の計算を個別に追えるようにしました。鯉が泳ぐ動きと跳ぶ動きは同時に使わないため、MovementAction の別メソッドにまとめました。どちらでも続く自動前進と、溜まり方を独立して調整したい加速は分けています。

同じ距離を移動、カメラ、雷で使うため、進行距離は StageController が持ちます。川の形を調べる処理は RiverPath にまとめています。以下の図は主要な関係を抜粋しています。

```mermaid
flowchart LR
    InputHandler -->|方向と押下状態| ActionController
    InputHandler -->|ポーズ要求| StageController
    RiverPath -->|水面と向き| ActionController
    ActionController -->|補正後の距離| StageController
    StageController -->|進行距離| CameraFollow
    RiverPath -->|中心と向き| CameraFollow
    Hazard -->|失敗通知| StageController
    Goal -->|成功通知| StageController
    CheckpointManager -->|復帰距離| StageController
    StageController -->|再配置指示| PlayerRespawn
    StageController -->|表示切替| GameUI
    StageController -->|演出開始| ClearSequence
```

矢印は情報や指示の流れです。例えば CameraFollow が距離を読み取るため、StageController からカメラを呼び出す必要はありません。

## 移動の組み立て

```mermaid
classDiagram
    ActionController --> InputHandler : 入力
    ActionController --> PlayerState : 空中判定と更新
    ActionController --> MovementAction : 遊泳と跳躍
    ActionController --> BoostAction : 加速
    ActionController --> AutoMoveAction : 前進
    ActionController --> CharacterController : 移動反映
    ActionController --> StageController : 状態と距離
    ActionController --> RiverPath : 水面と方向
    MovementAction --> RiverPath : 遊泳方向
    AutoMoveAction --> RiverPath : 現在と次の断面
```

矢印はフィールドで参照する向きです。[ActionController.cs](./Scripts/PlayerMovement/ActionController.cs) は同じオブジェクト上の入力や移動用コンポーネントを Awake で取得します。PlayerState の isJumping はゲーム全体の状態と独立しているため、ポーズ中も跳躍の途中かどうかを保持できます。

### 操作可能な1フレーム

[InputHandler.cs](./Scripts/Input/InputHandler.cs) は OnMove で方向を保持し、キャンセル時にゼロへ戻します。OnBoost は performed と canceled で押下状態を更新します。コールバックは入力が変化したときに値を更新し、次の図ではその値を読むところから示します。

```mermaid
sequenceDiagram
    participant A as ActionController
    participant I as InputHandler
    participant R as RiverPath
    participant M as MovementAction
    participant B as BoostAction
    participant F as AutoMoveAction
    participant C as CharacterController
    A->>R: GetProgress / GetHeightFromSurface
    opt ジャンプ中でない
        A->>I: MoveInput.y を参照
        A->>A: CanJump
        opt 開始条件が成立
            A->>R: GethorizontalOffset
            A->>M: StartJump
        end
    end
    opt 判定後もジャンプ中でない
        A->>I: IsBoostPressed を参照
        A->>B: UpdateBoostMeter
        A->>M: CalculateSwimMovement
    end
    A->>B: GetSpeedBonus
    A->>F: CalculateAutoMovement
    F-->>A: 前進量と予定累計距離と水面高
    opt ジャンプ中
        A->>M: CalculateJumpMovement
        M-->>A: 縦移動量と着水予定
    end
    A->>C: Move
    A->>R: GetSplineForwardDirection
    Note over A: 実移動量で進行距離を補正して保存
    opt ジャンプ中かつ着水予定
        A->>R: GetProgress / GetHeightFromSurface
        A->>A: IsAtWaterSurface
    end
```

実線は呼び出しまたは明記した値の参照、破線は戻り値と出力引数です。離水判定が加速更新より先なので、跳び始めたフレームからメーターは固定されます。

1. **開始条件**　Playing または Cleared のときだけ移動処理に入ります。上入力が正で、水面からの相対高さの絶対値が 0.01 未満の間だけ時間を加算します。入力が途切れる、水面を離れる、禁止区間に入る、ジャンプを開始する、のいずれかで溜めを消します。
2. **遊泳と加速**　[MovementAction.cs](./Scripts/PlayerMovement/MovementAction.cs) は入力の各成分に遊泳速度と経過秒数を掛け、川の右・上方向に配分します。上昇量の上限は max(0, −相対高さ) です。[BoostAction.cs](./Scripts/PlayerMovement/BoostAction.cs) は押下時に Δt / chargeDuration を加え、解放時に Δt / decayDuration を引き、0～1の範囲を保ちます。メーターと maxSpeedBonus の積が前進の追加速度です。
3. **空中**　離水時のワールドYと横位置を保存します。[AutoMoveAction.cs](./Scripts/PlayerMovement/AutoMoveAction.cs) は次の中心から離水時の横位置だけずらした水面点を求め、そこへの差のX・Zだけを担当します。縦方向は経過時間を基準時間で割った u を使い、予定Yを「離水時のY ＋ 4 × 高さ × u × (1 − u)」とします。下り坂でも下降できるように u は1を超えて進みます。
4. **反映と着水**　予定Yが次の水面点のY以下なら、目標をその水面までに制限して着水予定とします。遊泳・跳躍のうち使わない量はゼロです。前進分も含めて Move を1回呼び、距離を補正します。着水予定の場合は補正後の距離と移動後の座標で相対高さを測り直し、水面の許容幅に入れば isJumping を解除します。

## 川の形と進行距離

### 同じ横位置と深さで次の断面へ進む

[RiverPath.cs](./Scripts/Stage/RiverPath.cs) は SplineUtility.GetNormalizedInterpolation に PathIndexUnit.Distance を指定し、始点からの距離を進行度に変換します。SplineContainer の EvaluatePosition で中心 C、EvaluateTangent と EvaluateUpVector をそれぞれ正規化して前 F と上 U を得ます。右 R は U と F の外積を正規化したものです。

| 手順 | 計算 |
|---|---|
| 次の距離 | 現在距離 ＋ (基本速度 ＋ 追加速度) × Δt を全長までに制限します。 |
| 現在のずれ | 鯉の実位置 P から中心 C を引き、R との内積を横位置 x、U との内積を高さ h とします。 |
| 次の目標 | 次の地点の値を C′、R′、U′ として、遊泳時の目標を C′ ＋ xR′ ＋ hU′ とします。 |
| 前進分 | 目標から P を引きます。この差に今回の入力による遊泳量を加えます。 |

例えば右に2、深さ1なら、カーブの出口でも新しい右に2、上に−1の位置を目指します。毎回実位置から測るため、岸を押し続けた入力が横位置に蓄積されません。

### 衝突の補正と後方視点

Move 前後の位置の差が実移動量です。保存する travelDistance は次の式で求めます。

**予定累計距離 − Dot(合成した移動量 − 実移動量, 移動前の F)**

直線で10.00から10.10まで進む予定が、前へ0.04しか動けなかった場合、差の前方向成分は0.06で、保存値は10.04です。これは計算例です。補正は符号付きで、予定以上に進むと保存値が増えます。カーブでは中心線と鯉の通る弧の長さが異なるので近似になります。

[CameraFollow.cs](./Scripts/Camera/CameraFollow.cs) は LateUpdate で補正後の距離を読み、C − F × 後方距離 ＋ U × 高さに配置します。注視点は C ＋ F × 先読み距離で、LookAt の上方向にも U を渡します。坂で視点を持ち上げる方向と川の向きがそろい、鯉の横移動やジャンプは視点に直接加わりません。[PlayerRotation.cs](./Scripts/PlayerMovement/PlayerRotation.cs) も同じ F と U から Quaternion.LookRotation で向きを決めます。

### 滝の手前からの制限

IsJumpRestricted は travelDistance が waterfallStartDistance − jumpRestrictionDistance 以上かを調べます。ビルド対象の GameScene3 では 1320 − 10 で、1310から新規ジャンプを禁止します。開始済みのジャンプは着水まで続きます。禁止判定に終了距離はなく、縦入力をゼロにする分岐もありません。Cleared でも非ジャンプ時は通常の遊泳と加速更新が続きます。

## ゲームの状態管理

[StageController.cs](./Scripts/Stage/StageController.cs) の StageState を使い、通常の画面操作とトリガーからたどれる経路を示します。

```mermaid
stateDiagram-v2
    [*] --> Title
    Title --> CheckpointSelect : つづきから
    CheckpointSelect --> Title : 戻る
    Title --> Respawning : 新規開始
    CheckpointSelect --> Respawning : 先頭または地点を選択
    Respawning --> Playing : 再配置と必要な暗転解除が完了
    Playing --> Paused : ポーズ入力
    Paused --> Playing : 再開
    Playing --> Failed : 障害物に接触
    Failed --> Respawning : 待機後もFailed
    Paused --> ReturningToTitle : タイトルへ戻る
    Playing --> Cleared : ゴール通過
    Cleared --> ReturningToTitle : 演出完了
    ReturningToTitle --> Title : 暗転中にOpenTitle
```

失敗とクリアは Playing のときだけ受け付けます。タイトルへ戻るときは暗転中に Title に切り替わり、プレイ開始時は暗転解除後に Playing になる点が異なります。

| 状態 | 主な処理 |
|---|---|
| Title / CheckpointSelect | StartGame が開始を受け付けます。地点選択からは先頭も選べます。 |
| Playing | 移動、ポーズ、失敗、クリア、雷の予告開始を許可します。 |
| Paused | timeScale を0にし、ポーズ画面を重ねます。再開時に1へ戻します。 |
| Failed / Respawning | 通常移動を止め、待機・再配置を進めます。 |
| Cleared | 移動処理を続け、プレイ中のUIを隠します。再失敗とポーズは受け付けません。 |
| ReturningToTitle | 通常移動を止め、暗転と初期化を行います。 |

OnPause は performed で要求を立てます。StageController.Update は ConsumePauseInput で要求を読み取って消し、TogglePause で Playing と Paused だけを切り替えます。移動処理が止まっている間も解除操作を受け取れます。

## チェックポイントと再挑戦

```mermaid
classDiagram
    Checkpoint --> RiverPath : 配置座標を距離に変換
    Checkpoint --> CheckpointManager : 通過登録
    CheckpointManager --> Checkpoint : 一覧と現在地点
    CheckpointManager --> SaveManager : 最大ID
    CheckpointManager --> CheckpointNotificationUI : 通過通知
    CheckpointSelectUI --> CheckpointManager : 解放一覧
    CheckpointSelectUI --> StageController : 開始依頼
    StageController --> CheckpointManager : 復帰先の設定と取得
    StageController --> PlayerRespawn : 再配置
```

矢印は参照する側から参照先へ向けています。通過時と選択時で復帰先を更新する入口を分け、選択だけでは通知や保存が発生しないようにしています。

- **配置と読込**　[Checkpoint.cs](./Scripts/Checkpoints/Checkpoint.cs) は Start で配置座標を経路のローカル座標に変換する GetDistanceFromPosition を呼びます。最近点を GetNearestPoint で求め、ConvertIndexUnit で始点からの距離にします。[CheckpointManager.cs](./Scripts/Checkpoints/CheckpointManager.cs) は Awake で保存値を読み、収集した地点をID昇順に並べます。
- **通過**　Player タグの接触で RegisterCheckpoint を呼びます。現在と同じ地点なら終了し、異なる場合は currentCheckpoint を更新して通知します。過去の最大IDを超えた場合だけ [SaveManager.cs](./Scripts/Checkpoints/SaveManager.cs) が PlayerPrefs の MaxCheckpointId に SetInt し、Save を呼びます。未保存時の値は0です。
- **選択**　[CheckpointSelectUI.cs](./Scripts/UI/CheckpointSelectUI.cs) は表示のたびに生成済みボタンを削除し、最大ID以下の地点ごとにボタンを作ります。StartGame は SetCurrentCheckpoint で今回の復帰先を設定します。先頭なら null です。地点は進行順に一意の正のIDを割り当てる前提です。

### 接触から操作再開まで

```mermaid
flowchart TD
    A[Hazard.OnTriggerEnter] -->|Player| B[StageController.OnPlayerFailed]
    B -->|Playing のときだけ| C[Failed に変更して RespawnAfterDelay]
    C -->|待機後も Failed| D[RespawnSequence で Respawning に変更]
    D --> E[クリックを遮断して暗転]
    E --> F[メニューを隠して GameUI を表示]
    F --> G[Respawn で復帰距離と中心座標を取得]
    G --> H[PlayerRespawn.ResetPlayer]
    H --> I[各 Lightning の ResetLightning]
    I --> J[DistanceRespawn で距離を更新]
    J --> K[暗転を解除してクリックを許可]
    K --> L[Playing に変更]
```

矢印は実行順です。タイトルからの新規開始と地点選択も RespawnSequence に合流します。新規開始だけは暗転とクリック遮断を省きます。失敗時は今回の復帰先を維持します。

復帰距離は未通過なら0です。横位置や深さは引き継がず、経路の中心へ戻します。[PlayerRespawn.cs](./Scripts/Checkpoints/PlayerRespawn.cs) は長押し時間、ジャンプ経過時間、加速メーター、ジャンプ状態を順にリセットし、CharacterController を無効化して座標を変えてから再び有効にします。

試作時には復帰直後に進行距離が以前の値付近へ戻ることがありました。状態の初期化と再配置の手順を見直した後、繰り返し試した範囲では復帰が安定しました。どの内部処理が原因だったかは特定できていません。

## 障害物と雷

岩と木は形状を Collider で表し、Player タグとの接触を [Hazard.cs](./Scripts/Hazard/Hazard.cs) で共通に扱います。岸や底は移動を制限する境界です。雷は接近のタイミングで一度だけ予告し、落雷側のオブジェクトに接触判定を持たせる構成です。

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Warning : Playing かつ残り距離が0以上で設定範囲内
    Warning --> Striking : warningDuration 経過
    Striking --> Finished : strikeDuration 経過
    Warning --> Idle : ResetLightning
    Striking --> Idle : ResetLightning
    Finished --> Idle : ResetLightning
```

[Lightning.cs](./Scripts/Hazard/Lightning.cs) の LightningState の遷移です。直線距離で判定するとカーブの先に近づいただけで予告が始まるため、配置点の経路距離から travelDistance を引きます。予告中は warningObject を表示し、落雷時に strikeObject に切り替えます。終了後は再配置まで再発動しません。

Playing の確認は予告開始時だけです。開始後は Time.deltaTime を加算するため、ポーズ中は止まり、失敗後も初期化までは進み得ます。StageController が Awake で収集した雷を復帰時にまとめて待機状態に戻し、経過時間と両方の表示をリセットします。

## 画面表示と演出

TitleUI と PauseUI はパネルを切り替え、ボタン操作を StageController に渡します。GameUI はプレイ中の親パネルを切り替えます。ポーズ時はこのパネルを残し、クリアとタイトル表示で隠します。

| 表示 | 更新の仕組み |
|---|---|
| [BoostMeterUI.cs](./Scripts/UI/HUD/BoostMeterUI.cs) | LateUpdate で加速の蓄積量を読み、Image.fillAmount に反映します。 |
| [JumpGaugeUI.cs](./Scripts/UI/HUD/JumpGaugeUI.cs) | 長押し時間の割合を表示します。値が正なら鯉の位置を画面座標、親UIのローカル座標の順に変換し、オフセットを足します。 |
| [CheckpointNotificationUI.cs](./Scripts/UI/HUD/CheckpointNotificationUI.cs) | 新しい通過時に前のコルーチンを止め、番号を差し替えて表示、待機、消去を行います。 |

```mermaid
classDiagram
    Fade <|-- UIFade
    Fade <|-- MaterialFade
    StageController --> Fade : 画面暗転
    CheckpointNotificationUI --> Fade : 地点通知
    PlayerEvolution --> Fade : 進化の光
    CreditUI --> Fade : 文字表示
```

白三角は継承で、三角側が抽象基底クラスです。通常の矢印はフィールド参照です。[Fade.cs](./Scripts/Fade/Fade.cs) は開始時の値を保存して目標値まで線形補間し、最後は目標値を直接設定します。ApplyValue で [UIFade.cs](./Scripts/Fade/UIFade.cs) は CanvasGroup.alpha、[MaterialFade.cs](./Scripts/Fade/MaterialFade.cs) は個別マテリアルの色のアルファ値を更新します。

通知の待機やモデル交換のタイミングは呼び出し側が決めます。ポーズから戻る暗転では useUnscaledTime を有効にし、timeScale が0でも進めます。クリックの遮断は透明度とは別に blocksRaycasts で制御します。

### ゴールから次のプレイまで

```mermaid
sequenceDiagram
    participant G as Goal
    participant S as StageController
    participant Q as ClearSequence
    participant E as PlayerEvolution
    participant U as CreditUI
    G->>S: OnPlayerCleared
    Note over S: Playing なら Cleared に変更し GameUI を隠す
    S->>Q: ClearGame から Play
    Q->>E: Evolve
    E-->>Q: モデル交換と光の消去が完了
    Q->>U: ShowCredits
    U-->>Q: 全ページ終了
    Q->>U: ShowThankYou
    U-->>Q: 終了表示が完了
    Q-->>S: Play 完了
    S->>S: ReturnToTitleWithFade
    S->>S: ResetGame
    S->>Q: ResetSequence
    Q->>E: ResetEvolution
    Q->>U: ResetCredit
    S->>S: OpenTitle
```

実線は呼び出し、破線は待っていた処理の完了です。[ClearSequence.cs](./Scripts/Ending/ClearSequence.cs) が各コルーチンを順に待つため、演出の長さを変えても進行側で合計秒数を持つ必要がありません。

[PlayerEvolution.cs](./Scripts/Ending/PlayerEvolution.cs) は光を表示してから鯉を隠し、竜を表示して一定時間後に光を消します。[CreditUI.cs](./Scripts/UI/CreditUI.cs) は総時間をページ数で割り、出入りそれぞれを1ページの半分以下に制限します。0件なら総時間だけ待ち、終了メッセージに進みます。

演出後は ReturningToTitle に入り、ポーズからのタイトル復帰と同じ暗転処理を使います。ResetGame は今回の地点を null にし、Respawn で先頭に戻してからモデルと文字表示を初期化します。OpenTitle で通常の時間に戻してタイトルを開き、暗転を解除します。保存済みの最大IDは残ります。

## 設計上の課題と改善方針

### 制作中に経験したこと

経路の変更では、座標を取得する側と使う側の両方に修正が及びました。例えば離水時に中央に戻る原因は、経路側のオブジェクトの座標を鯉の位置としていたことです。現在は呼び出し側から鯉の座標を渡します。移動の実行と補正は同じ前後座標を使うため一緒に追える形を保ち、演出の順序は進行管理から分けました。

### 改善方針

- 前進の予定距離には全長の上限がありますが、補正後の保存値には上下限がありません。始端と終端で斜めに押し戻されるケースを測り、範囲制限の必要性を判断します。
- Checkpoint は接触時にゲーム状態を確認していません。ゴールと地点の判定が重なる場合を試し、登録を許可する状態を明確にします。
- 通過通知には Hide がありますが、パネルを閉じる際の自動呼び出しはありません。通知中にタイトルへ戻り、再表示時に文字が残るかを確認します。
