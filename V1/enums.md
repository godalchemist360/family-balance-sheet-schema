# Enum 列舉值

> 命名約定:英文 snake_case(顯示層用 i18n 對照,待最終拍板)
> 此檔獨立於 `master-fields.md`,理由:enum 跨多物件重用、便於未來產 i18n 對照表與版本管理。

---

## account.type

目前已定義:

| 值 | 中文 | 性質 | 說明 |
|----|------|------|------|
| `real_estate` | 成屋 | 資產 | 已交屋的不動產 |
| `presale_property` | 預售屋 | 負債 | 未交屋,以「待繳自備款」入帳的負債 |
| `insurance` | 保單 | 資產 | 僅納入有資產價值(可解約取回現金)的保單 |
| `bond` | 債券 | 資產 | 同一發行單位的債券歸為一組;具體債券屬性記在 buy/sell history |
| `fund` | 基金 | 資產 | 主動型共同基金、貨幣市場基金、REITs 等;ETF 另歸 `securities` |
| `securities` | 證券戶 | 資產 | 券商帳戶層級總狀態(股票 + ETF),不記個別持股細項 |
| `loan` | 貸款 | 負債 | 所有貸款統一 type,內以 `loan_type` 區分 |

待補:`bank_deposit`、`crypto`、`credit_card`、`tangible`、`receivable`…等。

---

## histories.type

`histories.type` 的合法值依其 `parents_id` 指向的 account.type 而定。

### 當 parent 為 `real_estate`
| 值 | 說明 |
|----|------|
| `lease` | 租約紀錄(起租日、結束日、月租金) |

### 當 parent 為 `presale_property`
| 值 | 說明 |
|----|------|
| `payment` | 繳款紀錄(繳款日、金額) |

### 當 parent 為 `insurance`
| 值 | 說明 |
|----|------|
| `premium_payment` | 繳費紀錄(繳費日、金額) |

### 當 parent 為 `bond`
| 值 | 說明 |
|----|------|
| `buy` | 買入交易 |
| `sell` | 賣出交易 |

### 當 parent 為 `fund`
| 值 | 說明 |
|----|------|
| `buy` | 申購 |
| `sell` | 贖回 |

### 當 parent 為 `securities`
| 值 | 說明 |
|----|------|
| `deposit` | 轉入券商(現金匯入) |
| `withdrawal` | 從券商提領(現金匯出) |

### 當 parent 為 `loan`
| 值 | 說明 |
|----|------|
| `refinance` | 轉貸事件,完整記錄新貸款條件;最新一筆 supersede 之前的條件 |

---

## country(國家)

採用 **ISO 3166-1 alpha-2** 兩字母代碼。常用:

| 值 | 說明 |
|----|------|
| `TW` | 台灣 |
| `JP` | 日本 |
| `US` | 美國 |
| `HK` | 香港 |
| `CN` | 中國 |
| `SG` | 新加坡 |
| `MY` | 馬來西亞 |
| `GB` | 英國 |
| `DE` | 德國 |
| `AU` | 澳洲 |
| `CA` | 加拿大 |

> 完整列表見 ISO 3166-1 標準。實作時建議用權威清單,不要手刻。

---

## insurance_type(保單類型)

僅納入**有資產價值**的類型:

| 值 | 中文 | 說明 |
|----|------|------|
| `participating` | 分紅型 | 有保單分紅機制的保險(分紅儲蓄險、分紅壽險) |
| `investment_linked` | 投資型 | 投資型保單,保費連結投資標的 |
| `whole_life` | 終身壽險 | 累積現金價值,可解約 |
| `endowment` | 養老/儲蓄險 | 滿期返還,期間累積現金價值 |
| `annuity` | 年金險 | 期滿給付定期年金 |

> 排除:純保障型(醫療、意外、癌症、定期壽險),因無資產價值,不入 balance sheet。

---

## bond_type(債券類型)

| 值 | 中文 | 說明 |
|----|------|------|
| `government` | 政府公債 | 中央政府發行 |
| `corporate` | 公司債 | 企業發行 |
| `municipal` | 地方政府債 | 地方政府/市政 |
| `convertible` | 可轉換公司債 | 可轉換為股票 |
| `agency` | 機構債 | 政府機構/半官方機構 |
| `other` | 其他 | 不屬於以上類別 |

---

## credit_rating_system(信用評等系統)

| 值 | 說明 | 評分格式範例 |
|----|------|--------------|
| `sp` | Standard & Poor's | AAA / AA+ / AA / AA- / A+ / BBB / BB / B / CCC / D |
| `moodys` | Moody's | Aaa / Aa1 / Aa2 / Aa3 / A1 / Baa1 / Ba1 / B1 / Caa / C |
| `fitch` | Fitch Ratings | AAA / AA+ / AA / AA- / A+ / BBB / BB / B / CCC / D |

> `credit_rating_score` 為自由字串,內容對應所選 system 的格式。

---

## distribution_type(基金配息類型)

| 值 | 中文 | 說明 |
|----|------|------|
| `distributing` | 配息型 | 定期將收益以現金配發給投資人 |
| `accumulating` | 累積型 | 收益滾入淨值,不配發現金 |

---

## loan_type(貸款類型)

| 值 | 中文 | 說明 |
|----|------|------|
| `mortgage` | 房貸 | 不動產抵押貸款 |
| `auto` | 車貸 | 汽機車貸款 |
| `personal` | 信貸 | 個人信用貸款 |
| `student` | 學貸 | 助學貸款 |
| `credit_card_revolving` | 卡循 | 信用卡循環信用 |
| `margin` | 融資 | 證券融資 / 質押借款 |
| `private` | 民間 | 民間借貸(非金融機構) |

---

## loan_status(貸款狀態)

| 值 | 中文 | 說明 |
|----|------|------|
| `active` | 未清償 | 仍在還款中 |
| `paid_off` | 已清償 | 全數還清,搭配 `paid_off_date` |
| `refinanced` | 已轉貸 | 已轉貸至他行/新條件,當前條件以最新一筆 `refinance` history 為準 |

---

## repayment_method(還款方式)

| 值 | 中文 | 說明 |
|----|------|------|
| `equal_payment` | 本息均攤 | 每月還款金額固定(本金 + 利息合計);本金占比逐期增加,利息占比逐期遞減 |
| `equal_principal` | 本金均攤 | 每月還本金固定,利息按剩餘本金計算;前期月付金較高,逐期遞減 |

---

## broker(券商建議值)

`broker` 欄位本身為自由字串,以下為前端下拉選單建議值。實作時可外加「其他(手動輸入)」。

### 台灣
| 值 | 說明 |
|----|------|
| `sinopac` | 永豐金證券 |
| `yuanta` | 元大證券 |
| `fubon` | 富邦證券 |
| `kgi` | 凱基證券 |
| `esun` | 玉山證券 |
| `firstcap` | 第一金證券 |
| `capital` | 群益證券 |
| `cathay` | 國泰證券 |

### 美國
| 值 | 說明 |
|----|------|
| `firstrade` | Firstrade(第一證券) |
| `schwab` | Charles Schwab(嘉信) |
| `ibkr` | Interactive Brokers(盈透) |
| `fidelity_us` | Fidelity Investments |
| `robinhood` | Robinhood |

### 港 / 新
| 值 | 說明 |
|----|------|
| `futu` | 富途證券 |
| `tiger` | 老虎證券 |

---

## risk_level(基金風險等級,台灣 RR 制)

| 值 | 說明 |
|----|------|
| `RR1` | 最低風險(貨幣型、短債) |
| `RR2` | 較低風險(投資級債券) |
| `RR3` | 中等風險(平衡型、高評等公司債) |
| `RR4` | 中高風險(成熟市場股票) |
| `RR5` | 高風險(新興市場股票、產業型、高收益債) |

---

## premium_frequency / dividend_frequency / coupon_frequency(繳費 / 配息頻率)

| 值 | 說明 |
|----|------|
| `annual` | 年繳/年配 |
| `semi_annual` | 半年 |
| `quarterly` | 季 |
| `monthly` | 月 |

---

## currency(幣別)

目前僅:
| 值 | 說明 |
|----|------|
| `TWD` | 新台幣 |

待擴充:`USD`、`JPY`、`EUR`、`CNY`、`HKD`、`GBP`、`AUD`…(逐物件討論時補)

> 未來若要支援股票代號、加密貨幣作為「單位」,可能需要把 currency 拆成 `unit_type` + `unit_code`(參考 references/beancount-personal-account-reference.md)。目前先以法幣為主。

---

## 未來可能新增的 enum

(隨討論進度填入,目前未討論):
- `valuation_method`(估值方法)
- `liquidity_level`(流動性等級)
- `risk_level`(風險等級)
- `party_relationship`(持有人關係:本人、配偶、父、母、子女、其他)
- `account_status`(帳戶狀態:active、closed、archived)
