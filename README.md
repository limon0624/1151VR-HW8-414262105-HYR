# 1151VR-HW8-414262105-HYR

- YouTube：（影片上傳後貼上連結）
- GitHub：https://github.com/limon0624/1151VR-HW8-414262105-HYR

以 Unity 2D Physics 製作的小遊戲：操作貓咪踩著雲朵往上跳，碰到終點旗就過關。

## 操作方式

| 操作 | 功能 |
|---|---|
| ← / → | 左右移動 |
| Space | 跳躍（要踩在雲朵上） |
| 在過關畫面按一下滑鼠 | 回到遊戲場景 |

掉出畫面下方時，遊戲會重新開始。

## 專案截圖

遊戲畫面
![遊戲畫面](ReadmeImages/01_play.jpg)

終點旗
![終點旗](ReadmeImages/02_flag.jpg)

過關畫面
![過關畫面](ReadmeImages/03_clear.jpg)

## 製作流程

### 一、建立專案與場景

1. 用 Unity 6000.6.4f1 的 Universal 2D 範本建立專案，匯入角色、旗子、雲朵、背景素材。
2. 建立 GameScene（遊戲場景）和 ClearScene（過關畫面），並加入 Build Profiles 的 Scene List。
3. 在 GameScene 放入背景、9 朵雲、終點旗和貓咪。
4. 場景物件用編輯器腳本 `HW8Builder.cs` 自動擺放與設定（選單 HW8 > Build Game）。

### 二、設定 Physics 元件

| 物件 | 元件與設定 |
|---|---|
| 貓咪 | Rigidbody 2D（Gravity Scale = 3、Freeze Rotation Z）、Circle Collider 2D |
| 雲朵 | Rigidbody 2D（Body Type = Kinematic，不會被重力拉下去）、Box Collider 2D |
| 終點旗 | Box Collider 2D（勾選 Is Trigger） |

貓咪的設定
![貓咪的設定](ReadmeImages/04_cat_inspector.jpg)

終點旗的設定
![終點旗的設定](ReadmeImages/05_flag_inspector.jpg)

### 三、撰寫 PlayerController.cs

1. 跳躍：按下 Space，而且腳下有踩到東西時，用 `AddForce` 給角色向上的力。
2. 左右移動：按住方向鍵時用 `AddForce` 推角色，並限制最高速度。
3. 翻轉：依照移動方向把 `localScale.x` 設成 1 或 -1。
4. 過關：在 `OnTriggerEnter2D` 偵測碰到旗子，用 `SceneManager.LoadScene` 切換到 ClearScene。
5. 掉落：y 座標低於 -10 時重新載入 GameScene。

### 四、製作走路動畫

1. 用 cat_walk1 ~ cat_walk3 製作 Walk Animation Clip，勾選 Loop Time。
2. 建立 Animator Controller，把 Walk 設為預設狀態，掛到貓咪身上。
3. 在 PlayerController 依照移動速度調整 `animator.speed`：移動時播放動畫，停下時動畫停住。

### 五、Camera 跟隨角色

`CameraController.cs` 在 `LateUpdate` 把相機的 y 座標同步成貓咪的 y 座標，x 和 z 不變。

### 六、過關畫面

ClearScene 放入過關背景圖，空物件 ClearDirector 掛上 `ClearDirector.cs`，按一下畫面就切換回 GameScene。
