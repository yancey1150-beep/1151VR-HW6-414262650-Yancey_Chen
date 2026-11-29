## Level Design & Difficulty Tuning

To make the gameplay more engaging and create a clear sense of progression, I tuned three core parameters in `ItemGenerator` using a 3-stage dynamic difficulty curve:

1. **Spawn Interval (`interval`)**: Reduced from `1.0s` (early game) to `0.4s` (final 20 seconds).
   * **Why**: Gives players time to learn the 3x3 grid controls at the start, then eliminates downtime in the late game by forcing rapid positioning and anticipation.
2. **Falling Speed (`speed`)**: Increased from `0.05` to `0.12`.
   * **Why**: Shortens reaction windows and raises the tension as the timer counts down.
3. **Bomb Ratio (`bombRate`)**: Increased from `20% (0.2)` to `50% (0.5)` in the final stage.
   * **Why**: Prevents players from blindly clicking every tile for points, introducing risk-reward decision-making where dodging bombs is just as critical as catching apples.


## 關卡難度設計說明

為了提升遊戲的緊張感與可玩性，我調整了 `ItemGenerator` 中的以下三個核心參數，並採用「三階段漸進式難度」設計：

1. **物件產生間隔 (`Interval`)**：從初始的 `1.0 秒` 逐步縮短至後期的 `0.4 秒`。
   * **設計原因**：初期讓玩家熟悉九宮格點擊操作；中後期加快生成頻率，迫使玩家必須預判落點並快速切換位置，減少等待的空窗期。
2. **物件掉落速度 (`Speed`)**：從 `0.05` 提升至 `0.12`。
   * **設計原因**：加快掉落速度能縮短玩家的反應時間，讓原本安全的移動路徑變得更具風險，提升操作刺激感。
3. **炸彈比例 (`BombRate`)**：從 `20% (0.2)` 提高至最後 20 秒的 `50% (0.5)`。
   * **設計原因**：若只有物品變多，玩家只要盲目連點就能拿高分；提高炸彈比例能製造「風險與報酬」的抉擇，玩家必須精準閃避炸彈才能保住高分。


used code to achieve this:

if (gameDuration < 20f) {
    // Final 20 seconds: Fever Mode
    itemGenerator.interval = 0.4f;
    itemGenerator.speed = 0.12f;
    itemGenerator.bombRate = 0.5f;
} else if (gameDuration < 40f) {
    // Mid-game: Faster pace
    itemGenerator.interval = 0.7f;
    itemGenerator.speed = 0.08f;
    itemGenerator.bombRate = 0.35f;
}

