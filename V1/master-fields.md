# 家庭資產負債表 — 欄位總表

> YourTime Family Office — 統一 Schema
> 結構:`account[]`(不變屬性) + `histories[]`(變動屬性,透過 `parents_id` 關聯)
> 金額一律用字串(避免浮點誤差),持分比例同。

---

## 0. 通用欄位

### account 通用
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 26 字元 Crockford Base32,時間可排序 |
| `type` | enum | ✅ | 該 account 的類型(見 enums.md) |

### histories 通用
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 該變動紀錄自身的 id |
| `parents_id` | ULID | ✅ | 指向所屬 account.id |
| `type` | enum | ✅ | 變動的類型(隨 account.type 而異,見 enums.md) |

### 共用結構

**Money(金額物件)**
```json
{ "amount": "1000.00", "currency": "TWD" }
```
| 子欄位 | 型別 | 備註 |
|--------|------|------|
| `amount` | string(decimal) | 字串保存,避免浮點誤差 |
| `currency` | enum | 幣別代碼,見 enums.md(目前已知:TWD;待擴充) |

**Ownership(持有人)**
```json
[{ "party_id": "par_ian", "share": "0.50" }]
```
| 子欄位 | 型別 | 備註 |
|--------|------|------|
| `party_id` | string | 持有人識別(party 結構待後續設計,目前自由字串) |
| `share` | string(decimal) | 持分比例,所有 share 加總應為 1.0 |

**Document(文件附件)** — 通用結構,適用於對帳單、合約、所有權狀、確認單等任何上傳檔案
```json
{
  "url": "https://storage.example.com/...pdf",
  "uploaded_at": "2026-04-05",
  "filename": "2026-03 永豐金對帳單.pdf"
}
```
| 子欄位 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `url` | string | ✅ | 檔案 URL(可為公開 URL、簽章 URL、或後端內部路徑) |
| `uploaded_at` | date | ✅ | 上傳日期 |
| `filename` | string | ✅ | 顯示用檔名(例:`"2026-03 永豐金對帳單.pdf"`) |

> 各 type 若有附件需求,在 account 加一個 `documents: Document[]` 欄位即可(例如證券戶對帳單、保單合約、房屋所有權狀、貸款契約)。

---

## 1. 房地產 — 成屋(account.type = `real_estate`,**資產**)

### account(不變屬性)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 通用 |
| `type` | `"real_estate"` | ✅ | 固定值 |
| `country` | enum | ✅ | ISO 3166-1 alpha-2(例:TW、JP、US),見 enums.md |
| `currency` | enum | ✅ | 主要計價幣別 |
| `address` | string | ✅ | 完整地址 |
| `ownership` | Ownership[] | ✅ | 持有人陣列。**過戶/贈與時直接覆寫 account**(無歷史軌跡;此為刻意取捨) |
| `floor_area_sqm` | string(decimal) | ✅ | 樓地板面積(平方公尺)。如要存坪數,顯示層自行換算 |
| `built_year` | integer | ✅ | 建成年(西元)。屋齡 = 當年 − built_year,**不存死值** |
| `acquisition_date` | date(YYYY-MM-DD) | ✅ | 取得日期 |
| `acquisition_price` | Money | ✅ | 成交價(金額 + 幣別) |
| `valuation` | Money | ❌ | **最近一次估值**(覆寫式,不留歷史;為簡化刻意如此) |
| `valuation_date` | date | ❌ | 上次估值日期(若有 valuation 則建議填) |
| `converted_from_account_id` | ULID | ❌ | 若由預售屋轉成屋而來,填入該預售屋 account.id |

### histories(變動屬性)

**type = `lease`(租約)** — 同一個房子可有多筆(前後不同租客)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `start_date` | date | ✅ | 起租日 |
| `end_date` | date | ✅ | 結束日(若為長期未定可放遠未來) |
| `monthly_rent` | Money | ✅ | 每月租金 |

> 註:估值依 Q4 決議「方案二」放在 account 覆寫式儲存,不在 histories。

---

## 2. 房地產 — 預售屋(account.type = `presale_property`,**負債**)

> 設計概念:把**待繳的自備款**視為負債,每次繳款讓負債遞減;繳清後 `is_paid_off = true`,並透過 `converted_to_account_id` 串到新建立的成屋 account。
> ⚠️ Trade-off:預售階段已繳款項不會在資產端反映,淨值會被保守低估。詳見討論紀錄。

### account(不變屬性)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 通用 |
| `type` | `"presale_property"` | ✅ | 固定值 |
| `country` | enum | ✅ | ISO 3166-1 alpha-2,見 enums.md |
| `currency` | enum | ✅ | 主要計價幣別 |
| `address` | string | ✅ | 物件地址 |
| `floor_area_sqm` | string(decimal) | ✅ | 樓地板面積(平方公尺) |
| `total_price` | Money | ✅ | 合約總價(例:1000 萬) |
| `down_payment_total` | Money | ✅ | 頭款總額,即此 account 的初始負債金額(例:200 萬) |
| `acquisition_date` | date | ✅ | 取得日期(與成屋欄位語意一致,即合約簽訂日) |
| `developer` | string | ✅ | 建商名稱 |
| `expected_handover_date` | date | ❌ | 預定交屋日(可能延期,僅供參考) |
| `is_paid_off` | boolean | ✅ | 是否繳清(初始 false;只會變一次) |
| `paid_off_date` | date | ❌ | 繳清日期(`is_paid_off = true` 時填) |
| `converted_to_account_id` | ULID | ❌ | 繳清交屋後,指向新建的成屋 account.id |

> 註:預售屋階段是否要記 ownership(誰簽的約)尚未討論。目前未列入,需要再加上去。

### histories(變動屬性)

**type = `payment`(繳款)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `paid_at` | date | ✅ | 繳款日期 |
| `amount` | Money | ✅ | 該次繳款金額 |
| `note` | string | ❌ | 備註(例:工程款第 3 期) |

> 累積已繳 = `sum(histories.amount)`;剩餘待繳 = `down_payment_total − 累積已繳`。

---

## 3. 保單(account.type = `insurance`,**資產**)

> 範圍:**僅納入有資產價值(可解約取回現金)的保單**。純保障型(醫療、意外、癌症、定期壽險)不入帳。
> 不區分要保人/被保險人/受益人,僅以 `ownership` 記錄持有人(即要保人)。
> 「當前總值」採用「快照 + 預估年報酬率」設計:存某個時點的金額與當時假設,前端依時間差推算現值。

### account(不變屬性)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 通用 |
| `type` | `"insurance"` | ✅ | 固定值 |
| `country` | enum | ✅ | ISO 3166-1 alpha-2(保單發行所在國) |
| `currency` | enum | ✅ | 計價幣別 |
| `insurance_type` | enum | ✅ | 保單類型(participating / investment_linked / whole_life / endowment / annuity),見 enums.md |
| `insurer` | string | ✅ | 保險公司名稱 |
| `ownership` | Ownership[] | ✅ | 要保人(覆寫式,參照通用結構) |
| `policy_start_date` | date | ✅ | 保單起始日 |
| `premium_payment_years` | integer | ✅ | 繳費期間總年數(例:20)。「剩幾年」由前端用 `policy_start_date + premium_payment_years − 今天` 算出 |
| `premium_frequency` | enum | ✅ | 繳費頻率(annual / semi_annual / quarterly / monthly),見 enums.md |
| `premium_amount` | Money | ✅ | 每次繳費金額 |
| `snapshot_value` | Money | ✅ | 「當前總值」快照(輸入當下的保單價值) |
| `snapshot_date` | date | ✅ | 快照日期 |
| `estimated_annual_return_rate` | string(decimal) | ✅ | 預估年投報率(例:`"0.025"` 表 2.5%)。前端據此 + 時間差推算現值 |
| `dividend_frequency` | enum | ❌ | 配息頻率(同 `premium_frequency` 的 enum)。無配息時留空 |
| `dividend_amount` | Money | ❌ | 每次配息金額 |
| `dividend_start_date` | date | ❌ | 配息起始日 |
| `dividend_end_date` | date | ❌ | 配息結束日 |

> 註:`snapshot_value` / `snapshot_date` / `estimated_annual_return_rate` 可隨時更新覆寫(類似成屋估值的方案二),不留歷史。

### histories(變動屬性)

**type = `premium_payment`(繳費紀錄)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `paid_at` | date | ✅ | 繳費日期 |
| `amount` | Money | ✅ | 該次繳費金額(通常等於 account.premium_amount,但保留實際金額以防異動) |
| `note` | string | ❌ | 備註 |

> 累積已繳保費 = `sum(histories.amount)`。
> 預估剩餘繳費期數可由 `premium_payment_years × 每年期數 − 已繳筆數` 算出。

---

## 4. 債券(account.type = `bond`,**資產**)

> 設計概念:**account = 發行單位層級的「一組」**(例如「美國公債」、「Apple 公司債」是各一個 account)。
> 同一個 account 裡可能包含多檔不同到期日/票面利率的具體債券,具體屬性記在每一筆 buy/sell history 上。
> 不記市價、不記應計利息、不記手續費(簡化版)。

### account(不變屬性)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 通用 |
| `type` | `"bond"` | ✅ | 固定值 |
| `name` | string | ✅ | 該組的名稱(例:「美國公債」、「Apple 公司債」) |
| `issuer` | string | ✅ | 發行單位 |
| `country` | enum | ✅ | ISO 3166-1 alpha-2 |
| `currency` | enum | ✅ | 計價幣別 |
| `bond_type` | enum | ✅ | government / corporate / municipal / convertible / agency / other,見 enums.md。⚠️ 同一發行單位若發行多種類型,需分為多個 account |
| `credit_rating_system` | enum | ❌ | sp / moodys / fitch,見 enums.md |
| `credit_rating_score` | string | ❌ | 評等分數(自由字串,因各家格式不同。例:`"AA-"`、`"Aa3"`)。若有 system 則建議填 |

### histories(變動屬性)

> ⚠️ buy 與 sell 都包含「具體債券的識別欄位」(issue_date、maturity_date、coupon_rate、coupon_frequency、unit_face_value),因為同一 account 內可能有多檔不同條件的債券,需以這些欄位識別賣的是哪一檔。

**type = `buy`(買入)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `trade_date` | date | ✅ | 交易日 |
| `quantity` | integer | ✅ | 買入張數 |
| `unit_face_value` | Money | ✅ | 每張面額 |
| `unit_price` | Money | ✅ | 每張買入價(實付,可能溢價或折價) |
| `issue_date` | date | ✅ | 該檔債券發行日 |
| `maturity_date` | date | ✅ | 該檔債券到期日 |
| `coupon_rate` | string(decimal) | ✅ | 票面利率(例:`"0.0425"` 表 4.25%) |
| `coupon_frequency` | enum | ✅ | 配息頻率(annual/semi_annual/quarterly/monthly) |

**type = `sell`(賣出)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `trade_date` | date | ✅ | 交易日 |
| `quantity` | integer | ✅ | 賣出張數 |
| `unit_face_value` | Money | ✅ | 每張面額(應與對應的 buy 一致) |
| `unit_price` | Money | ✅ | 每張賣出價 |
| `issue_date` | date | ✅ | 該檔債券發行日(用以識別賣的是哪一檔) |
| `maturity_date` | date | ✅ | 該檔債券到期日 |
| `coupon_rate` | string(decimal) | ✅ | 票面利率 |
| `coupon_frequency` | enum | ✅ | 配息頻率 |

> 當前持有 = 對每組(issue_date + maturity_date + coupon_rate + coupon_frequency + unit_face_value)做 `sum(buy.quantity) − sum(sell.quantity)`。
> 配息以 buy history 的 `coupon_rate` × `unit_face_value` × 持有張數 / 年配息次數 由前端推算,不記實際配息事件。

---

## 5. 基金(account.type = `fund`,**資產**)

> 範圍:**主動型共同基金、私募基金、貨幣市場基金、REITs**(只要不是在交易所掛牌的就在這)。
> ETF 不在此 type,將與股票/證券放在一起(後續討論)。
> 粒度:**一檔基金 = 一個 account**。
> 不記市值快照,只記申購成本(手續費含在 `unit_price` 裡)。

### account(不變屬性)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 通用 |
| `type` | `"fund"` | ✅ | 固定值 |
| `name` | string | ✅ | 基金名稱 |
| `code` | string | ✅ | 基金代碼(各國格式不同,自由字串) |
| `issuer` | string | ✅ | 基金公司 / 發行機構 |
| `country` | enum | ✅ | ISO 3166-1 alpha-2 |
| `currency` | enum | ✅ | 計價幣別 |
| `distribution_type` | enum | ✅ | `distributing`(配息型)/ `accumulating`(累積型) |
| `risk_level` | enum | ✅ | `RR1` ~ `RR5`(台灣基金風險等級) |
| `management_fee_rate` | string(decimal) | ✅ | 年管理費率(例:`"0.015"` 表 1.5%) |
| `estimated_annual_return_rate` | string(decimal) | ✅ | 預估年投報率,前端據此 + 申購成本 + 時間差推算現值 |
| `dividend_frequency` | enum | ❌ | 配息頻率,累積型(`accumulating`)留空 |
| `dividend_amount` | Money | ❌ | 每次配息金額(每單位)。累積型留空 |
| `dividend_start_date` | date | ❌ | 配息起始日 |
| `dividend_end_date` | date | ❌ | 配息結束日 |

### histories(變動屬性)

> 手續費**已含在 `unit_price` 內**(申購成本概念),不另立 fee 欄位。

**type = `buy`(申購)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `trade_date` | date | ✅ | 申購日 |
| `quantity` | string(decimal) | ✅ | 申購單位數(可能含小數) |
| `unit_price` | Money | ✅ | 每單位申購價(已含手續費) |

**type = `sell`(贖回)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `trade_date` | date | ✅ | 贖回日 |
| `quantity` | string(decimal) | ✅ | 贖回單位數 |
| `unit_price` | Money | ✅ | 每單位贖回價 |

> 當前持有單位數 = `sum(buy.quantity) − sum(sell.quantity)`。
> 申購成本 = `sum(buy.quantity × buy.unit_price)`。
> 預估現值由前端用 `申購成本 × (1 + estimated_annual_return_rate)^年數` 推算。

---

## 6. 證券戶(account.type = `securities`,**資產**)

> 設計概念:**只記券商帳戶層級的總狀態**,不追蹤底下個別股票/ETF 細項(細項太多)。
> 粒度:**一個券商帳戶 = 一個 account**(同一人多券商會有多個 account)。
> 不記配息(細項不存,無從規則推算)。

### account(不變屬性 + 當前狀態快照)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 通用 |
| `type` | `"securities"` | ✅ | 固定值 |
| `broker` | string | ✅ | 券商名稱(自由字串;常見值見 enums.md 供前端做下拉) |
| `country` | enum | ✅ | ISO 3166-1 alpha-2(券商所在國) |
| `currency` | enum | ✅ | 主要計價幣別 |
| `account_open_date` | date | ✅ | 開戶日 |
| `stock_total_value` | Money | ✅ | 股票部位總值(快照,覆寫式更新) |
| `etf_total_value` | Money | ✅ | ETF 部位總值(快照,覆寫式更新) |
| `current_total_value` | Money | ✅ | 當前市值總計。⚠️ 可能 ≠ `stock_total_value + etf_total_value`(差額為現金、申購中、其他商品)。對齊券商 App 顯示的總資產 |
| `cumulative_deposit` | Money | ✅ | 累積投入金額。⚠️ 與 history `deposit` 加總冗餘,作為快取欄位 |
| `cumulative_withdrawal` | Money | ✅ | 累積領出金額。⚠️ 與 history `withdrawal` 加總冗餘,作為快取欄位 |
| `documents` | Document[] | ❌ | 對帳單 / 文件附件陣列(對應通用 `Document` 結構,見第 0 節)。空陣列代表尚未上傳 |

> 註:`stock_total_value` / `etf_total_value` / `current_total_value` 為快照,需手動或透過 API 定期更新。

### histories(變動屬性)

不記 buy/sell 細項,只記**現金轉入/轉出券商**的事件。

**type = `deposit`(轉入券商)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `occurred_at` | date | ✅ | 轉入日 |
| `amount` | Money | ✅ | 該次轉入金額 |
| `note` | string | ❌ | 備註 |

**type = `withdrawal`(從券商提領)**
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `occurred_at` | date | ✅ | 提領日 |
| `amount` | Money | ✅ | 該次提領金額 |
| `note` | string | ❌ | 備註 |

> 累積投入 = `sum(deposit.amount)`、累積領出 = `sum(withdrawal.amount)`。
> 已實現損益(粗估)= `current_total_value − cumulative_deposit + cumulative_withdrawal`。

---

## 7. 貸款(account.type = `loan`,**負債**)

> 範圍:**所有貸款合併為單一 type**,內部以 `loan_type` 區分(房貸、車貸、信貸…)。
> 粒度:**一筆貸款 = 一個 account**。
> 利率僅支援**固定利率**(浮動利率須換算或暫用最近利率代入)。
> **不記還款 history**,剩餘本金由前端用「起貸日 + 利率 + 還款方式 + 寬限期」推算。
> ⚠️ 此設計無法表達**提前還款**(會讓推算失準),未來若需要再加 history type。

### account(全部資訊 + 狀態)
| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `id` | ULID | ✅ | 通用 |
| `type` | `"loan"` | ✅ | 固定值 |
| `loan_type` | enum | ✅ | 貸款類型(mortgage / auto / personal / student / credit_card_revolving / margin / private),見 enums.md |
| `status` | enum | ✅ | `active`(未清償)/ `paid_off`(已清償)/ `refinanced`(已轉貸),見 enums.md |
| `paid_off_date` | date | ❌ | 清償日期(`status = paid_off` 時填) |
| `lender` | string | ✅ | 借款單位(銀行 / 機構 / 個人) |
| `country` | enum | ✅ | ISO 3166-1 alpha-2 |
| `currency` | enum | ✅ | 貸款幣別 |
| `principal_amount` | Money | ✅ | 起貸本金 |
| `loan_start_date` | date | ✅ | 起貸日 |
| `loan_term_months` | integer | ✅ | 貸款期間(月數) |
| `interest_rate` | string(decimal) | ✅ | 年利率(固定。例:`"0.0185"` 表 1.85%) |
| `repayment_method` | enum | ✅ | `equal_payment`(本息均攤)/ `equal_principal`(本金均攤) |
| `monthly_payment` | Money | ✅ | 月付金(本息均攤時為固定值;本金均攤時為首期金額或平均值,實際每月遞減) |
| `grace_period_months` | integer | ❌ | 寬限期月數(該期間只繳息不繳本金)。無寬限期可留空或填 0 |
| `payment_due_day` | integer | ✅ | 每月還款日(1–31) |
| `linked_account_id` | ULID | ❌ | 連結資產的 account.id(例:房貸 → 房子、車貸 → 車、保單貸款 → 保單) |

### histories(變動屬性)

**type = `refinance`(轉貸)** — 每次轉貸記一筆完整的新貸款條件,supersede 之前的條件。

| 欄位名 | 型別 | 必填 | 備註 |
|--------|------|------|------|
| `lender` | string | ✅ | 新借款單位 |
| `principal_amount` | Money | ✅ | 新起貸本金 |
| `loan_start_date` | date | ✅ | 新起貸日(= 轉貸生效日) |
| `loan_term_months` | integer | ✅ | 新貸款期間(月數) |
| `interest_rate` | string(decimal) | ✅ | 新年利率 |
| `repayment_method` | enum | ✅ | 新還款方式(equal_payment / equal_principal) |
| `monthly_payment` | Money | ✅ | 新月付金 |
| `grace_period_months` | integer | ❌ | 新寬限期月數 |
| `payment_due_day` | integer | ✅ | 新還款日(1–31) |

> **「最新有效條件」推算邏輯**:
> - 若 `histories` 有 `refinance` 紀錄 → 取**最後一筆**(以 ULID 排序)的條件作為當前生效條件
> - 若無 → 以 account 原始條件為準
> - 剩餘本金、累計已繳本金 / 利息均由前端依「最新有效條件 + 起貸日 + 寬限期」推算
>
> ⚠️ 此設計仍無法表達**提前還款**(會讓推算失準),未來若需要再加 history type(例 `prepayment`)。

---

## 已討論物件

- [x] 房地產 — 成屋(`real_estate`)
- [x] 房地產 — 預售屋(`presale_property`)
- [x] 保單(`insurance`)
- [x] 債券(`bond`)
- [x] 基金(`fund`)
- [x] 證券戶(`securities`,含股票 + ETF 總值)
- [x] 貸款(`loan`,含房貸/車貸/信貸/學貸/卡循/融資/民間)
- [ ] 銀行存款
- [ ] 證券
- [ ] 加密貨幣
- [ ] 保單
- [ ] 信用卡
- [ ] 其他 _(待補)_

## 待解的小議題(累積中)

- 預售屋是否需要 `ownership` 欄位
- `currency` enum 完整列舉(目前僅 TWD)
- `party_id` 結構正式化(家族成員 entity 設計)
- 估值若未來要追歷史,需把 `valuation` 從 account 搬到 histories
- 貸款若有**提前還款**或**浮動利率**,目前無法表達,需要新增 history type(例 `prepayment`、`rate_change`)
