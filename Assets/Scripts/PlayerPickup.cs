using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public Transform holdPoint;

    [Header("ジョイント接続用のキネマティックアンカー")]
    [Tooltip("空のGameObjectにRigidbody(IsKinematic=true, Colliderなし)を付けてここに設定")]
    public Rigidbody holdAnchor;

    [Header("holdAnchorの追従のなめらかさ")]
    [Tooltip("値が大きいほど追従が遅れる(緩やかになる)。小さいほど追従が速い(振り回されやすい)")]
    public float anchorSmoothTime = 0.06f;
    private Vector3 anchorVelocity = Vector3.zero;

    [Header("ジョイントの強さ調整")]
    public float positionSpring = 1000f;
    public float positionDamper = 100f;
    public float maxForce = 1000f;

    private PickUpObject heldObject;
    private ConfigurableJoint joint;
    private Collider playerCollider;

    void Start()
    {
        playerCollider = GetComponent<Collider>();
    }

    void FixedUpdate()
    {
        // holdPointへ瞬間移動するのではなく、SmoothDampで滑らかに追従させる
        // これにより視点を急に振っても、holdAnchorが急加速しすぎないようにする
        Vector3 smoothedPos = Vector3.SmoothDamp(
            holdAnchor.position,
            holdPoint.position,
            ref anchorVelocity,
            anchorSmoothTime,
            Mathf.Infinity,
            Time.fixedDeltaTime
        );

        // holdPointはカメラ回転で毎フレーム動くので、接続先もFixedUpdateで追従させる
        // Updateだと描画フレームずれが起きるため計算が不安定になる可能性がある。どんなマシンでも動くようにFixedUpdate:)
        // smoothPosの中身はholdAnchorの位置
        holdAnchor.MovePosition(smoothedPos);
        holdAnchor.MoveRotation(transform.rotation); // 回転はプレイヤー本体の向きに合わせる(カメラの上下首振りまでは追わない)
    }

    public void Pickup(PickUpObject obj) //オブジェクトを持ち上げる
    {
        if (heldObject != null) return;

        // オブジェクトのRigidbody,Colliderの取得(これがないとジョイントつなげられない)
        Rigidbody objRb = obj.GetComponent<Rigidbody>();
        Collider objCollider = obj.GetComponent<Collider>();
        // ないならここでデバッグ、もしアイテムを追加してこのログが出るならそのアイテムにRigidbodyをつけること！
        // あとColliderも！
        if (objRb == null)
        {
            Debug.LogWarning(obj.name + "にRigidbodyが付いていません");
            return;
        }

        heldObject = obj;
        objRb.isKinematic = false; // Kinematicはfalseじゃないと物理エンジンの効果を受けなくなるため注意！
        objRb.useGravity = false; // 持っている間は重力で垂れ下がらないように無効化 - 重さを表現したい場合はtrueにしてmaximumForceで要調整。

        // プレイヤー自身と当たって押し出されないように衝突を無効化
        if (playerCollider != null && objCollider != null)
        {
            Physics.IgnoreCollision(playerCollider, objCollider, true);
        }

        /**
         * オブジェクトが瞬間移動する形で実装していたため、壁や床に向けてしまうと貫通してしまう。
         * そこで、オブジェクトを直接動かすことなく、物理エンジンで計算させてオブジェクトを動かす。
         * ConfigurableJointを使う。- Unity物理ジョイントの一種2つのRgidbodyをばね・ダンパーでつなぐコンポーネント
         * 
        **/
        // 持っているオブジェクトとプレイヤーをジョイントでつなぐ。
        joint = obj.gameObject.AddComponent<ConfigurableJoint>();
        // 前回はプレイヤー自身につけていたがそれだとジョイントの力をプレイヤー間で伝搬してしまっていた。
        joint.connectedBody = holdAnchor; // そのためプレイヤー本体とは違うアンカーを一枚かませる。

        // Motionの設定(その軸方法にどれだけ動けるかを設定)
        joint.xMotion = ConfigurableJointMotion.Free; //(Free:完全に自由、位置はDriveで制御 - Driveは後述)
        joint.yMotion = ConfigurableJointMotion.Free; //位置xyzをFreeにして持っている間移動は自由
        joint.zMotion = ConfigurableJointMotion.Free;
        joint.angularXMotion = ConfigurableJointMotion.Locked; //(Locked:その軸方向の動きを完全に固定)
        joint.angularYMotion = ConfigurableJointMotion.Locked; //回転angularX,Y,ZをLockedにして持っている間回転固定
        joint.angularZMotion = ConfigurableJointMotion.Locked; //この三つXYZ軸をFreeにすると持っている間もその軸を中心にくるくる回転する（そっちのほうが良ければ変えてください）

        // JointDrive(ばねとダンパー)
        // Freeにした軸を「どれくらいの力で目標位置に引っ張るか」を決める
        JointDrive drive = new JointDrive
        {
            positionSpring = positionSpring, // positionSpring:ばねの強さ。大きいほど引張が強くなる
            positionDamper = positionDamper, // positionDamper:ブレーキの強さ。大きいほど揺れが収まる。（振動）
            maximumForce = maxForce // maximumForce:ばねの最大の力（上限）この値を超える抵抗（壁や床など）
        };                          //があると、それ以上引っ張られずに途中で止まる。これで壁の貫通を制限
        joint.xDrive = drive;
        joint.yDrive = drive;
        joint.zDrive = drive;

        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero; // achorはジョイントがついてる側（オブジェクト自身）のローカル中心
        // ceonnectedAnchorはもう一方のジョイントプレイヤーから見た目標の中心(holdPoint)だが、holdPointはワールド座標で動いてるためこの方法でローカルに変換する。
        // ちなみにholdPointはカメラ制御によって毎フレーム変わるためFixedUpdateで毎フレーム変わるようにする。(上のほうにあるCtrl＋f「FixedUpdate」)
        joint.connectedAnchor = transform.InverseTransformPoint(holdPoint.position);
    }

    public void Drop() // オブジェクトを落とす
    {
        if (heldObject == null) return;

        Rigidbody objRb = heldObject.GetComponent<Rigidbody>();
        Collider objCollider = heldObject.GetComponent<Collider>();

        if (joint != null) // jointの破棄
        {
            Destroy(joint);
            joint = null;
        }

        if (objRb != null) // 重力を戻す
        {
            objRb.useGravity = true;
        }

        if (playerCollider != null && objCollider != null) // Colliderを戻す
        {
            Physics.IgnoreCollision(playerCollider, objCollider, false);
        }

        heldObject = null; // ここで物を落とす。（これは元からあったやつだけど一応）
    }

    public bool IsHolding() // オブジェクトを持ってるか
    {
        return heldObject != null;
    }
}