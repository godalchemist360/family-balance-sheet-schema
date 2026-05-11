# Schema Validation Web App — Acceptance Criteria

**Date:** 2026-05-11
**Project:** family-balance-sheet-schema
**Goal:** 驗證 V3 schema 設計能否正確支撐 7 種產品的 CRUD + 歷史紀錄 + 跨 entity 關聯

## Context

- Schema source of truth: `V3/master-schema.jsonc`
- Domain models: `V3/Models/*.cs`（已 review 並修正設計缺口）
- Seed lookup data: `V3/seed/countries.json`, `V3/seed/currencies.json`
- 7 product examples: `V3/examples/*.jsonc`

## Tech Stack（constitution，不可更動）

- Backend: .NET 10 + ASP.NET Core Minimal API + EF Core Code-First (Migrations) + SQLite
- Frontend: Next.js App Router
- 前後端分離部署

## Validation Goal

驗證「**前端操作 → 生成 JSON → 後端接收 → 存 DB → 讀回 → 前端渲染**」這條完整管線在 7 種產品 type 上都不失真，且跨 entity 關聯（Ownership / Balance / HistoryEntity）能正確建立與讀回。

**不是** production-ready 產品，**不是** API round-trip 測試而已 —— 必須有實際 UI 操作。

## Bug Priority

A（結構性）> B（關聯性）> C（運算正確性）> D（邊界情境）

- **A 結構性**：schema 欄位定義有錯／缺漏，導致某種真實情境根本「存不進去」或「存了讀不回來」
- **B 關聯性**：單一產品自己沒事，但跨 entity（Account / Balance / HistoryEntity / Ownership）串起來會壞掉
- **C 運算正確性**：資料都存得進去，但用這個 schema 算「家庭總資產」「淨值」「貸款月付」時算出來是錯的
- **D 邊界情境**：軟刪除、跨幣別等

---

## MVP Core（不做就無法證明 schema 沒問題）

### A. 結構性 — Create + Read + Update × 7 products（UI 層必做）

- [ ] 7 種產品（real_estate / insurance / bond / fund / securities / loan / deposit_account）各有前端 Create 表單，欄位完全對齊 `V3/master-schema.jsonc` 與 `V3/Models/*.cs`
- [ ] Create 經由 UI 操作觸發後，後端能將 Account 主表 + class 對應的 metadata（OwnsOne JSON column）+ 關聯 Balance 正確存入 SQLite
- [ ] 每個產品有前端 detail / Read 畫面，能將 DB 資料還原成與輸入語意等價的結構（欄位齊全、enum/lookup FK 解析正確、null vs 缺欄位行為一致）
- [ ] 7 個 `V3/examples/*.jsonc` 全部通過「POST → GET → 語意比對」自動化 round-trip 測試（與 UI 並行的後端契約測試）
- [ ] 7 種產品各有前端 Update 表單；API 對 metadata 做 partial update 時（PATCH 或 PUT 傳部分欄位），後端正確 merge —— 未傳的欄位保留原值，不會用 null 覆蓋未傳欄位

### B. 關聯性 — 跨 entity 串接（UI 層必做）

- [ ] Create / Update 時 from_account / to_account / base_account 三方 FK 透過 UI 能正確選取、儲存並讀回
- [ ] Ownership（`V3/Models/JsonValues/Ownership.cs`，家庭成員 ↔ Account 持有比例）能在 UI 設定並讀回，且 service 層驗證「同 Account 內 share 總和 = 1.0」生效
- [ ] Balance 與 Account 正確關聯，初始 balance 透過 UI 建立、能讀回
- [ ] 前端有「新增交易」入口，可手動建立 HistoryEntity 條目並串起 from/to/base account
- [ ] 跑通情境：透過 UI 操作「買入債券 → 季配息 ×2 → 到期賣出」，三筆 history_entries 在 DB 以正確 FK 與時序存在並能讀回

---

## Should-have（抽掉仍可 ship）

### C. 運算正確性（後端 endpoint，前端最低限度呼叫頁面、無圖表；所有計算限定單一幣別）

- [ ] 後端 endpoint：家庭總資產（同幣別加總）= 手算
- [ ] 後端 endpoint：淨值（總資產 − 總負債）= 手算
- [ ] 後端 endpoint：從 loan 對應的起貸 HistoryEntry 正確推算月付（principal = `HistoryEntity.Amount`、`InterestRate`、`Frequency`、`RepaymentMethod`、`GracePeriodMonths`）
- [ ] 前端有單一頁面 / 區塊能呼叫上述 endpoint 並以純文字 / 表格顯示結果（不做圖表）

### D. 邊界情境

- [ ] 軟刪除欄位 + EF global query filter 存在（後端 + DB 層即可，前端不做 Delete UI）

---

## Out of scope（明確不做）

- 前端 Delete UI（軟刪除只在後端 / schema 層驗證）
- Lookup 表（countries / currencies）的管理 CRUD —— 只用 `V3/seed/*.json` 載入
- AccountMapping（Account 之間 parent/child 關係，如預售屋 → 成屋轉換）的 UI 與情境驗證
- **跨幣別匯總**：目前 schema 不支援（HistoryEntity 無 exchange_rate 欄位，master-schema.jsonc 未設計匯率快照概念）；所有計算端點限定單一幣別（如全部 TWD）。跨幣別匯總是已知 limitation，待 schema v4 補匯率快照欄位後再驗證
- 稽核紀錄、備份快照、存取權限
- 認證 / 多家庭隔離
- UI 美觀優化（資料管理頁面，視覺風格參考 `admin_console.html` 即可，編輯呈現方式不限定側邊 panel）

---

## Definition of Done

MVP Core（A + B）全部勾完 = schema 驗證主要目標達成、可結束本次驗證 sprint。
Should-have（C + D）視時間允許補上；未補的項目記為「下一輪驗證 / schema v4 議題」。
