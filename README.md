Github連結: https://github.com/jacksonchao2007/1151VR-HW7-414262698-DH
Youtube連結: https://youtu.be/qbqiApTvdJk
說明製作流程和相關操作: 採用 Unity 3D 建置接硬幣遊戲。首先建立地板與 Player 角色，掛載 Rigidbody 與移動腳本，透過 Input 讀取鍵盤左右方向鍵控制橫向移動。接著建立金、銀、銅三種硬幣並製作成 Prefab，勾選碰撞器的 Is Trigger 屬性，掛載掉落腳本以實現等速下墜、邊界自動銷毀及碰撞計分功能。隨後建立 CoinFactory 產生器腳本，依據可調式時間間隔、速度與機率權重，於畫面頂端隨機 X 軸位置生成硬幣。最後透過 TextMeshPro 建立金錢與倒數計時介面，並由 GameDirector 導演腳本統一管理分數累加、UI 刷新與時間歸零後的遊戲停止狀態。
