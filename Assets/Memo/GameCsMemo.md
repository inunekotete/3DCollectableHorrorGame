# Scripts メモ

## player用
### PlayerController.cs
- wasd制御
- 歩き、ダッシュ
- スタミナ
### PlayerInteract.cs
- インタラクトの制御(Eキーを押したらアクション　とか)
- Rayクラス利用 (オブジェクトと接触したかで判定)
- 具体的なインタラクト時の処理はインタフェースにてそれぞれ処理

## camera用
### MouseLock.cs
- マウスの位置固定
- 視点移動
- 上下方向のカメラ制御
- 左右方向はオブジェクトごと回転(カメラは固定)
### HeadBob.cs
- 歩き時の縦揺れ

## object用
### ButtonObject.cs(仮cs)
- 動作確認用
- インタラクト時にコンソール表示
### PickUpObject.cs
- PlayerPickupの対象として指定
- Pickup処理を実行

## その他
### IInteractable.cs
- インタラクティブ管理用のインタフェース

## インタラクトの考え方
- プレイヤーが入力と対象選択を担当し、対象オブジェクトが処理を担当する
- 一つのオブジェクトに同じ役割のIInteractableは一つ（ButtonObjectとPlayerPickupを同時にオブジェクトに与えると片方動かない）
- 別のインタフェースを準備して役割を分けるべき

## 課題
- プレイヤーが視点移動しても物体がついていかない（物体が回転しない）
- ↑　物持って床にたたきつけるとジャンプできる
### インベントリ化
- PlayerPickupでは物を持つ処理を実行していて、プレイヤー管理の主軸であるPlayerInteractによって呼び出される。操作対象のオブジェクトにはPickUpObjectが付与されていてPlayerPickupと互換性がある
- 3つのスクリプトをまたいでようやく物を持つという処理を実現してる
- 問題は、
1. playerPickupを改変してインベントリ化を実現するか
2. 新しくInventory.csを追加してどうにかこれらのスクリプトと互換的に制御するか