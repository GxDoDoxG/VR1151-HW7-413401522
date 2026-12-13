# VR1151-HW7-413401522

•	GitHub：https://github.com/GxDoDoxG/VR1151-HW7-413401522.git 
•	YouTube： https://youtu.be/-f_WTBAkBBk
設計想法:
三種硬幣會從上面隨機掉下來，每種分數不一樣。用 Factory 每隔一段時間在隨機位置產生，Interval、Speed、Rate 都可以在 Inspector 調。Director 負責更新 UI 跟 60 秒倒數，時間到就停止遊戲。
•	金幣：50
•	銀幣：25
•	銅幣：10
遇到困難:
Time.timeScale = 0f;
用這個讓時間到的時候遊戲停下來，學到 Time.timeScale 可以控制 Time.deltaTime 的倍率，設成 0 的時候 deltaTime 也會變 0，東西就都不會動了。
遊戲說明:
用鍵盤左右或AD移動人物，接住掉下來的硬幣，金 50、銀 25、銅 10，時間 60 秒，時間到遊戲結束。人物移動會跳舞，吃到金幣有聲音提示。


