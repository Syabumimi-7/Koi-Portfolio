# スクリプト一覧

[作品概要](./README.md) · [設計資料](./Architecture.md) · [コード全体](./Scripts/)

## 目次

[入力](#入力) / [プレイヤーと移動](#プレイヤーと移動) / [ステージと経路](#ステージと経路) / [カメラ](#カメラ) / [障害物](#障害物) / [チェックポイントと保存](#チェックポイントと保存) / [画面とメニュー](#画面とメニュー) / [プレイ中の表示](#プレイ中の表示) / [フェード](#フェード) / [クリア演出](#クリア演出)

## おすすめの読み方

- **移動**　[ActionController.cs](./Scripts/PlayerMovement/ActionController.cs) の Update から入り、入力は [InputHandler.cs](./Scripts/Input/InputHandler.cs)、遊泳とジャンプは [MovementAction.cs](./Scripts/PlayerMovement/MovementAction.cs)、前進は [AutoMoveAction.cs](./Scripts/PlayerMovement/AutoMoveAction.cs) を確認します。最後に Update に戻り、Move の前後を比較します。
- **再挑戦**　[Hazard.cs](./Scripts/Hazard/Hazard.cs) から [StageController.cs](./Scripts/Stage/StageController.cs) の OnPlayerFailed に進み、復帰先は [CheckpointManager.cs](./Scripts/Checkpoints/CheckpointManager.cs)、初期化は [PlayerRespawn.cs](./Scripts/Checkpoints/PlayerRespawn.cs) を確認します。
- **クリア**　[Goal.cs](./Scripts/Stage/Goal.cs) から [StageController.cs](./Scripts/Stage/StageController.cs) の ClearGame を経て、[ClearSequence.cs](./Scripts/Ending/ClearSequence.cs) で各演出の順序を追います。

関連クラスには呼び出し元と利用先の両方を含め、Unityの型も併記しています。

## 入力

`Scripts/Input/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [InputHandler.cs](./Scripts/Input/InputHandler.cs) | 移動方向と加速の押下を保持し、ポーズ要求は読み取り時に消します。 | ActionController、StageController |

## プレイヤーと移動

`Scripts/PlayerMovement/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [ActionController.cs](./Scripts/PlayerMovement/ActionController.cs) | 行動条件を判定し、移動量の合成と反映、距離補正、着水確認を行います。 | MovementAction、AutoMoveAction、StageController |
| [PlayerState.cs](./Scripts/PlayerMovement/PlayerState.cs) | ジャンプ中かどうかを保持し、復帰時に解除します。 | ActionController、PlayerRespawn |
| [MovementAction.cs](./Scripts/PlayerMovement/MovementAction.cs) | 浮上量を水面までに制限し、空中では放物線と移動先の水面から縦移動量を求めます。 | ActionController、RiverPath |
| [BoostAction.cs](./Scripts/PlayerMovement/BoostAction.cs) | 押下と解放で加速メーターを増減し、追加速度に換算します。 | ActionController、BoostMeterUI |
| [AutoMoveAction.cs](./Scripts/PlayerMovement/AutoMoveAction.cs) | 次の断面での目標位置を求め、前進量と予定累計距離、空中で使う水面高を返します。 | RiverPath、ActionController |
| [PlayerRotation.cs](./Scripts/PlayerMovement/PlayerRotation.cs) | 経路の前と上から表示モデルの回転を決めます。 | StageController、RiverPath |

## ステージと経路

`Scripts/Stage/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [StageController.cs](./Scripts/Stage/StageController.cs) | ゲーム状態と進行距離を持ち、開始、ポーズ、復帰、クリアの順序を制御します。 | CheckpointManager、PlayerRespawn、ClearSequence |
| [RiverPath.cs](./Scripts/Stage/RiverPath.cs) | 距離から位置と方向を求めます。配置座標から経路上の最近点に対応する累計距離も求めます。 | SplineContainer、SplineUtility |
| [Goal.cs](./Scripts/Stage/Goal.cs) | プレイヤーがトリガーに入るとクリアを通知します。 | StageController |

## カメラ

`Scripts/Camera/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [CameraFollow.cs](./Scripts/Camera/CameraFollow.cs) | 移動後の距離から川の中央を求め、後方の視点と前方の注視点を更新します。 | StageController、RiverPath |

## 障害物

`Scripts/Hazard/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [Hazard.cs](./Scripts/Hazard/Hazard.cs) | プレイヤーとの接触を検出し、失敗を通知します。 | StageController |
| [Lightning.cs](./Scripts/Hazard/Lightning.cs) | 経路上の残り距離で予告を始め、時間に応じて予告と落雷を切り替えます。 | StageController、RiverPath |

## チェックポイントと保存

`Scripts/Checkpoints/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [Checkpoint.cs](./Scripts/Checkpoints/Checkpoint.cs) | 配置位置を復帰距離に変換し、プレイヤー通過時に自身を登録します。 | RiverPath、CheckpointManager |
| [CheckpointManager.cs](./Scripts/Checkpoints/CheckpointManager.cs) | 通過とメニュー選択を区別し、復帰先と解放済み一覧を管理します。 | Checkpoint、SaveManager、CheckpointNotificationUI |
| [SaveManager.cs](./Scripts/Checkpoints/SaveManager.cs) | 最大到達IDを整数で保存し、未保存なら0を返します。 | PlayerPrefs、CheckpointManager |
| [PlayerRespawn.cs](./Scripts/Checkpoints/PlayerRespawn.cs) | 長押し、ジャンプ、加速を初期化し、移動用コンポーネントを一時的に無効化して再配置します。 | CharacterController、ActionController、PlayerState |

## 画面とメニュー

`Scripts/UI/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [TitleUI.cs](./Scripts/UI/TitleUI.cs) | タイトルを閉じ、新規開始または地点選択を依頼します。 | StageController |
| [CheckpointSelectUI.cs](./Scripts/UI/CheckpointSelectUI.cs) | 表示時に解放済みの地点ボタンを作り直し、選択結果を開始処理に渡します。 | CheckpointManager、StageController |
| [PauseUI.cs](./Scripts/UI/PauseUI.cs) | ポーズ画面を切り替え、再開とタイトル復帰の操作を渡します。 | StageController |
| [CreditUI.cs](./Scripts/UI/CreditUI.cs) | ページごとに表示時間を割り振り、クレジットと終了メッセージをフェード表示します。 | ClearSequence、Fade |

## プレイ中の表示

`Scripts/UI/HUD/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [GameUI.cs](./Scripts/UI/HUD/GameUI.cs) | プレイ中の表示を親パネル単位で切り替えます。 | StageController |
| [BoostMeterUI.cs](./Scripts/UI/HUD/BoostMeterUI.cs) | 加速の蓄積量を画像の充填率に反映します。 | BoostAction、Image |
| [JumpGaugeUI.cs](./Scripts/UI/HUD/JumpGaugeUI.cs) | 長押しの割合を表示し、鯉の画面座標を親UIの座標に変換して配置します。 | ActionController、Camera |
| [CheckpointNotificationUI.cs](./Scripts/UI/HUD/CheckpointNotificationUI.cs) | 前の通知を中断し、新しい地点番号をフェード付きで表示します。 | CheckpointManager、Fade |

## フェード

`Scripts/Fade/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [Fade.cs](./Scripts/Fade/Fade.cs) | 抽象基底クラスです。開始値から目標値まで補間し、反映を派生クラスに委ねます。 | UIFade、MaterialFade |
| [UIFade.cs](./Scripts/Fade/UIFade.cs) | フェード値をUIの透明度に反映します。 | Fade、CanvasGroup |
| [MaterialFade.cs](./Scripts/Fade/MaterialFade.cs) | 個別のマテリアルの透明度を変え、破棄時にそのマテリアルを解放します。 | Fade、Renderer |

## クリア演出

`Scripts/Ending/`

| ファイル名 | 主な役割 | 主な関連クラス |
|---|---|---|
| [ClearSequence.cs](./Scripts/Ending/ClearSequence.cs) | 進化、クレジット、終了表示の完了を順に待ち、再プレイ用の初期化もまとめます。 | StageController、PlayerEvolution、CreditUI |
| [PlayerEvolution.cs](./Scripts/Ending/PlayerEvolution.cs) | 光で覆って鯉と竜の表示を入れ替え、初期化時には鯉に戻します。 | ClearSequence、Fade |
