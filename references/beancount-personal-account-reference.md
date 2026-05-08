# Beancount 個人財務帳戶分類參考(for YourTime Family Office Schema)

> **這份檔案的用途**:作為設計家庭資產負債表 JSON Schema 時的 **enum / 分類靈感來源**,不是強制套用的結構。
> Beancount 是雙式記帳(double-entry),你的任務只需要資產與負債兩側,因此 Income / Expenses / Equity 的部分僅作為「未來擴充到收支表」時的參考。

---

## 一、Beancount 的五大根帳戶類型

Beancount 強制所有帳戶必須以下列五個之一作為根節點:

| Root | 中文 | 對應你的 Schema |
|------|------|----------------|
| `Assets` | 資產 | ✅ 直接對應 |
| `Liabilities` | 負債 | ✅ 直接對應 |
| `Equity` | 權益(淨值、開帳調整) | 你可能用不到,但「開帳餘額」與「未實現損益」會用到 |
| `Income` | 收入 | 屬於現金流表,balance sheet 用不到 |
| `Expenses` | 支出 | 屬於現金流表,balance sheet 用不到 |

**命名規則**:`Root:Group:Subgroup:Account`,各層用冒號分隔,每層首字母大寫。例:
```
Assets:TW:Bank:CTBC:Savings
Liabilities:TW:Mortgage:LandBank
```

---

## 二、Assets(資產)分類層級

### Assets:Cash — 現金與約當現金
```
Assets:Cash:TWD                  # 新台幣現金
Assets:Cash:USD                  # 美金現金
Assets:Cash:JPY                  # 日幣現金
Assets:Cash:EWallet:LinePay      # 電子錢包
Assets:Cash:EWallet:JKOPay
Assets:Cash:EWallet:EasyCard     # 悠遊卡
```

### Assets:Bank — 銀行存款
```
Assets:Bank:CTBC:Checking        # 中信活存
Assets:Bank:CTBC:Savings         # 中信儲蓄
Assets:Bank:CTBC:Time            # 中信定存
Assets:Bank:CTBC:Foreign:USD     # 中信外幣帳戶
Assets:Bank:Cathay:Savings
Assets:Bank:E-Sun:Savings
```

### Assets:Investments — 投資
```
# 股票(依市場分)
Assets:Investments:TW:Stock:0050        # 元大台灣50
Assets:Investments:TW:Stock:2330        # 台積電
Assets:Investments:US:Stock:VTI         # 美股
Assets:Investments:US:Stock:VOO

# 基金
Assets:Investments:Fund:JPMorgan-Asia
Assets:Investments:Fund:Fidelity-Global

# 債券
Assets:Investments:Bond:TW-Government
Assets:Investments:Bond:US-Treasury
Assets:Investments:Bond:Corporate

# 結構型商品
Assets:Investments:StructuredNote:CTBC-2026Q1
```

### Assets:Crypto — 加密貨幣
```
Assets:Crypto:Exchange:Binance:BTC
Assets:Crypto:Exchange:Binance:ETH
Assets:Crypto:Exchange:MAX:USDT
Assets:Crypto:Wallet:Ledger:BTC        # 自託管冷錢包
Assets:Crypto:DeFi:Aave:USDC           # DeFi 質押部位
```

### Assets:Insurance — 保單(以保單價值計算的資產面)
```
Assets:Insurance:Endowment:Cathay-2018      # 國泰養老險
Assets:Insurance:InvestmentLinked:Fubon     # 富邦投資型
Assets:Insurance:Annuity:Nan-Shan           # 南山年金
Assets:Insurance:WholeLife:CashValue        # 終身壽險解約金
```

### Assets:RealEstate — 不動產
```
Assets:RealEstate:Residence:Taipei-Daan    # 自住宅
Assets:RealEstate:Investment:Tainan        # 投資房
Assets:RealEstate:Land:Hsinchu             # 土地
Assets:RealEstate:Parking:Daan             # 車位
```

### Assets:Retirement — 退休金/年金
```
Assets:Retirement:LaborPension              # 勞退新制
Assets:Retirement:LaborInsurance            # 勞保
Assets:Retirement:NationalPension           # 國民年金
Assets:Retirement:Private:401k              # 國外私人退休帳戶(若有)
```

### Assets:Tangible — 實物資產
```
Assets:Tangible:Gold:Bullion                # 金條
Assets:Tangible:Gold:Coin                   # 金幣
Assets:Tangible:Jewelry
Assets:Tangible:Vehicle:Toyota-Camry
Assets:Tangible:Art
Assets:Tangible:Collectible:Watch
```

### Assets:Receivable — 應收/借出
```
Assets:Receivable:Loan:Brother              # 借給弟弟
Assets:Receivable:Deposit:Rental            # 押金(租屋)
Assets:Receivable:AccountReceivable:Client  # 應收帳款(自由業)
```

---

## 三、Liabilities(負債)分類層級

### Liabilities:CreditCard — 信用卡
```
Liabilities:CreditCard:CTBC:LineGreen       # 中信 LINE 卡
Liabilities:CreditCard:Cathay:CUBE          # 國泰 CUBE
Liabilities:CreditCard:CTBC:Costco
```

### Liabilities:Loan — 貸款
```
Liabilities:Loan:Mortgage:LandBank          # 房貸
Liabilities:Loan:Mortgage:CTBC
Liabilities:Loan:Auto:Yulon                 # 車貸
Liabilities:Loan:Personal:CTBC              # 信貸
Liabilities:Loan:Student:MOE                # 學貸
Liabilities:Loan:Policy:Cathay              # 保單貸款
Liabilities:Loan:Margin:Yuanta              # 融資/質押借款
```

### Liabilities:Payable — 應付
```
Liabilities:Payable:Rent                    # 應付房租
Liabilities:Payable:Tax:Income              # 應付綜所稅
Liabilities:Payable:Tax:Property            # 應付房屋稅
```

---

## 四、Equity(權益)— 你的 Schema 可能不需要,但提一下

雙式記帳會有的科目,作為「資產 - 負債 = 淨值」的對應記錄:
```
Equity:OpeningBalance                       # 開帳餘額
Equity:UnrealizedGain                       # 未實現損益(投資)
Equity:Earnings:Previous                    # 累積盈餘
Equity:Earnings:Current                     # 本期損益
```

**對你的應用**:你的 schema 算淨值時,只需要做 `sum(assets) - sum(liabilities)`,不必真的建 Equity 分支。但如果未來要追蹤「未實現投資損益」,Equity:UnrealizedGain 是標準做法。

---

## 五、設計建議與注意事項

### ✅ 可以借鏡的部分

1. **冒號分層命名(階層式 enum)**
   你的 `category` 欄位可以考慮設計成兩層:`category` + `subcategory`,或直接用字串階層 `cash.deposit.savings`。Beancount 用冒號的好處是可程式化解析、聚合彈性高(`Assets:Bank:*` 一句搜尋全部銀行)。

2. **「機構名」在路徑中而非屬性中**
   注意 Beancount 把機構名(`CTBC`、`Cathay`)當成路徑一段,不是 metadata。對應到你的 schema,可以選擇:
   - **A 案**:`institution` 作為獨立欄位(更彈性,適合報表分組)
   - **B 案**:把機構編碼進 account 的命名(更扁平,但難擴充)
   建議 **A 案**。

3. **幣別處理**
   Beancount 將幣別與單位視為 commodity(`100 USD`、`50 BTC`、`1000 0050.TW`)。對你的啟示:
   - `currency` 欄位該擴充到不只是法幣 enum,也要能裝股票代號、加密貨幣、單位數
   - 或者拆成兩個欄位:`unit_type`(currency / equity / crypto / commodity)+ `unit_code`(TWD / 0050 / BTC / oz)

### ⚠️ 不要硬抄的部分

1. **雙式記帳的複雜度**:你的目標是個人/家庭資產負債表,不是會計報表。不需要每筆都有借貸兩面。
2. **過度細分的科目**:Beancount 鼓勵長階層,但 enum 太多會讓 UI 操作累。建議 enum 只到 `subcategory` 兩層,再細的用 `tags` 或 `name` 自由欄位。
3. **直接用英文路徑當顯示**:你做的是 zh-TW 介面,enum 用英文 snake_case 沒問題,但顯示層必須有 i18n 對照表。

---

## 六、給 Claude Code 的提示語(可附加在你原本的提示詞後)

```
參考檔:beancount-personal-account-reference.md

請把這份檔案當作個人財務分類的「靈感來源」與「完整性檢查清單」,
但不要強制套用 Beancount 的雙式記帳結構或英文路徑命名。
我的目標是個人/家庭資產負債表,不是完整會計系統。

當我設計 enum 時,請對照這份參考確認我有沒有漏掉常見的個人財務分類
(例如電子錢包、結構型商品、保單貸款、勞退、押金等)。
```

---

## 七、延伸資源

- Beancount 官方文件:https://beancount.github.io/docs/
- Awesome Beancount:https://github.com/wzyboy/awesome-beancount
- Plain Text Accounting 社群:https://plaintextaccounting.org/
- QuidClaw(個人 CFO MCP server,用 Beancount 為底):https://github.com/thorb/quidclaw
